using EstadiasUTTNCore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Globalization;

namespace EstadiasUTTNCore.Controllers
{
    // [CustomAuthorize(Users = "1")] // Migrar a políticas de seguridad de .NET Core después
    public class FirmaSelloAreaController : BaseController
    {
        private readonly IWebHostEnvironment _env;

        // Inyectamos la DB (vía BaseController) y el entorno para archivos
        public FirmaSelloAreaController(DBConnection db, IWebHostEnvironment env) : base(db)
        {
            _env = env;
        }

        // Helper para obtener las carreras filtradas (Vinculación no firma CPAs)
        private List<Carrera> GetCarrerasFiltradas()
        {
            return (_db.GetCarrera() ?? new List<Carrera>())
                .Where(c => !string.Equals(c.Area, "Vinculación", StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // ================== INDEX ==================
        public IActionResult Index()
        {
            var configuraciones = _db.GetFirmasSellosArea() ?? new List<FirmaSelloArea>();
            ViewBag.Carreras = GetCarrerasFiltradas();
            return View(configuraciones);
        }

        // ================== OBTENER POR ÁREA (AJAX) ==================
        [HttpGet]
        public JsonResult ObtenerPorArea(int idArea)
        {
            var f = _db.GetFirmaSelloAreaByIdArea(idArea);
            if (f == null) return Json(null);

            var carrera = GetCarrerasFiltradas().FirstOrDefault(c => c.IdArea == f.IdArea);
            string nombreArea = carrera != null ? carrera.Area : f.IdArea.ToString();

            // En .NET 10 las rutas web se manejan relativas al wwwroot
            string tks = f.UltimaModificacion.Ticks.ToString();
            string rutaFirmaWeb = string.IsNullOrEmpty(f.RutaFirma) ? null : Url.Content(f.RutaFirma) + "?v=" + tks;
            string rutaSelloWeb = string.IsNullOrEmpty(f.RutaSello) ? null : Url.Content(f.RutaSello) + "?v=" + tks;

            return Json(new
            {
                f.IdFirmaSello,
                f.IdArea,
                NombreArea = nombreArea,
                f.RutaFirma,
                f.RutaSello,
                RutaFirmaWeb = rutaFirmaWeb,
                RutaSelloWeb = rutaSelloWeb,
                f.FirmaTop,
                f.FirmaLeft,
                f.FirmaHeight,
                f.SelloTop,
                f.SelloLeft,
                f.SelloHeight,
                f.Activo
            });
        }

        // ================== GUARDAR ==================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Guardar(FirmaSelloArea model, IFormFile archivoFirma, IFormFile archivoSello)
        {
            // 1) El checkbox "Activo" se bindea automáticamente si el name en el HTML coincide
            // 2) Obtener configuraciones existentes
            var configuraciones = _db.GetFirmasSellosArea() ?? new List<FirmaSelloArea>();

            // 3) Validar duplicidad
            if (model.IdFirmaSello == 0)
            {
                if (configuraciones.Any(x => x.IdArea == model.IdArea))
                {
                    TempData["Error"] = "Ya existe una configuración para esta carrera. Usa 'Editar'.";
                    return RedirectToAction(nameof(Index));
                }
            }

            FirmaSelloArea existente = (model.IdFirmaSello > 0)
                ? configuraciones.FirstOrDefault(x => x.IdFirmaSello == model.IdFirmaSello)
                : null;

            // 4) Validar formatos PNG (Seguridad UTTN)
            if ((archivoFirma != null && !EsPngValido(archivoFirma)) || (archivoSello != null && !EsPngValido(archivoSello)))
            {
                TempData["ModalError"] = "Las imágenes deben ser archivos PNG.";
                return RedirectToAction(nameof(Index));
            }

            // 5) Manejo de archivos físicos
            string uploadDir = Path.Combine(_env.WebRootPath, "images", "FirmasSellos", model.IdArea.ToString());
            if (!Directory.Exists(uploadDir)) Directory.CreateDirectory(uploadDir);

            // Procesar Firma
            if (archivoFirma != null && archivoFirma.Length > 0)
            {
                string fileName = $"firma_{model.IdArea}.png";
                string filePath = Path.Combine(uploadDir, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    archivoFirma.CopyTo(stream);
                }
                model.RutaFirma = $"~/images/FirmasSellos/{model.IdArea}/{fileName}";
            }
            else if (existente != null)
            {
                model.RutaFirma = existente.RutaFirma;
            }

            // Procesar Sello
            if (archivoSello != null && archivoSello.Length > 0)
            {
                string fileName = $"sello_{model.IdArea}.png";
                string filePath = Path.Combine(uploadDir, fileName);
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    archivoSello.CopyTo(stream);
                }
                model.RutaSello = $"~/images/FirmasSellos/{model.IdArea}/{fileName}";
            }
            else if (existente != null)
            {
                model.RutaSello = existente.RutaSello;
            }

            // 6) Validación final
            if (string.IsNullOrEmpty(model.RutaFirma) || string.IsNullOrEmpty(model.RutaSello))
            {
                TempData["ModalError"] = "Se requiere tanto la firma como el sello.";
                return RedirectToAction(nameof(Index));
            }

            // 7) Auditoría y Guardado
            model.UltimaModificacion = DateTime.Now;
            model.UsuarioModifico = ObtenerUsuarioActual() ?? "MASTER";

            _db.SaveFirmaSelloArea(model);

            TempData["Mensaje"] = "Configuración guardada correctamente.";
            return RedirectToAction(nameof(Index));
        }

        // ================== AUDITORÍA ==================
        private string ObtenerUsuarioActual()
        {
            string userMat = HttpContext.Session.GetString("Mat");
            if (!string.IsNullOrEmpty(userMat)) return userMat;

            // Fallback si es admin
            int? perfil = HttpContext.Session.GetInt32("IdPerfil");
            if (perfil == 1 || perfil == 1014) return "MASTER";

            return "SISTEMA";
        }

        // ================== VALIDACIÓN PNG ==================
        private bool EsPngValido(IFormFile file)
        {
            if (file == null) return false;
            var ext = Path.GetExtension(file.FileName).ToLowerInvariant();
            if (ext != ".png") return false;

            var contentType = file.ContentType.ToLowerInvariant();
            return contentType == "image/png" || contentType == "image/x-png";
        }
    }
}