using EstadiasUTTNCore.Models;
using EstadiasUTTNCore.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;

namespace EstadiasUTTNCore.Controllers
{
    // [CustomAuthorize(Users = "2")] // Comentado para habilitar tras configurar middleware de seguridad
    public class CPAAlumnoController : BaseController
    {
        private readonly IWebHostEnvironment _env;

        public CPAAlumnoController(DBConnection db, IWebHostEnvironment env) : base(db)
        {
            _env = env;
        }

        // Helper para cargar todos los ViewBags necesarios en las vistas de Create y Edit
        private void CargarCatalogosFormulario()
        {
            ViewBag.Grado = _db.GetGrados();
            ViewBag.Grupo = _db.GetGrupos();
            ViewBag.Turno = _db.GetTurnos();
            ViewBag.Año = _db.GetAño();
            ViewBag.Periodo = _db.GetPeriodo();
            ViewBag.Area = _db.GetAreas();

            string matricula = HttpContext.Session.GetString("Mat") ?? "";
            var usuarios = _db.GetUsuarios2(matricula);

            if (usuarios != null && usuarios.Count > 0)
            {
                ViewBag.Usuario = usuarios[0].Username;
                ViewBag.Usuario2 = usuarios[0].CorreoElectronico;
                ViewBag.NombreCom = $"{usuarios[0].Paterno} {usuarios[0].Materno} {usuarios[0].Nombre}";
            }
        }

        // GET: CPA
        public IActionResult Index()
        {
            return View();
        }

        public IActionResult IndexMenu()
        {
            return View();
        }

        // GET: CPA/Create
        public IActionResult Create()
        {
            CargarCatalogosFormulario();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(CPA cpa)
        {
            if (ModelState.IsValid)
            {
                _db.SetCPA2(cpa, 1);
                TempData["Success"] = "Tu carta ha sido solicitada, favor de acudir con tu coordinador de estadías para el seguimiento y entrega, gracias.";

                // Actualizar IdCPA en sesión
                var progreso = _db.GetProgresoUsuarioPlataforma(cpa.IdUsuario);
                HttpContext.Session.SetInt32("IdCPA", progreso.IdCPA);

                // Lógica de sincronización de archivos (CV, IMSS)
                SincronizarDocumentosExistentes(cpa.IdUsuario);

                return RedirectToAction("Index", "CPAAlumno");
            }
            CargarCatalogosFormulario();
            return View(cpa);
        }

        public IActionResult CreateSinCPA()
        {
            CargarCatalogosFormulario();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult CreateSinCPA(CPA cpa)
        {
            cpa.NombreEmpresa = "NA";
            cpa.NombreEmpresario = "NA";
            cpa.PuestoEmpresario = "NA";
            cpa.NSS = "NA000000001";
            cpa.CURP = "NA0000000000000001";

            ModelState.Clear();
            if (TryValidateModel(cpa, nameof(cpa)))
            {
                _db.SetCPA2(cpa, 1);
                var progreso = _db.GetProgresoUsuarioPlataforma(cpa.IdUsuario);
                HttpContext.Session.SetInt32("IdCPA", progreso.IdCPA);
                TempData["Success"] = "Tu información ha sido guardada.";
                return RedirectToAction("Index", "CPAAlumno");
            }
            CargarCatalogosFormulario();
            return View(cpa);
        }

        public IActionResult Edit()
        {
            CargarCatalogosFormulario();
            string matricula = HttpContext.Session.GetString("Mat") ?? "";
            CPA carta = _db.GetCPA().FirstOrDefault(x => x.IdUsuario == matricula);
            return View(carta);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(CPA cpa)
        {
            var original = _db.GetCPA().FirstOrDefault(x => x.IdCPA == cpa.IdCPA);
            string matriculaActual = HttpContext.Session.GetString("Mat") ?? "";

            if (original == null || !string.Equals(original.IdUsuario, matriculaActual, StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError("", "No tienes permiso para editar este registro.");
                CargarCatalogosFormulario();
                return View(cpa);
            }

            if (ModelState.IsValid)
            {
                cpa.IdUsuario = original.IdUsuario;
                cpa.IdPeriodo = original.IdPeriodo;
                cpa.IdAño = original.IdAño;

                _db.SetCPA2(cpa, 2);
                TempData["Success"] = "Tu carta ha sido editada";
                return RedirectToAction("Index", "Home");
            }

            CargarCatalogosFormulario();
            return View(cpa);
        }

        public IActionResult EditSinCPA()
        {
            CargarCatalogosFormulario();
            string matricula = HttpContext.Session.GetString("Mat") ?? "";
            CPA carta = _db.GetCPA().FirstOrDefault(x => x.IdUsuario == matricula);
            return View(carta);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditSinCPA(CPA cpa)
        {
            cpa.NombreEmpresa = "NA";
            cpa.NombreEmpresario = "NA";
            cpa.PuestoEmpresario = "NA";
            cpa.NSS = "NA000000001";
            cpa.CURP = "NA0000000000000001";

            ModelState.Clear();
            if (TryValidateModel(cpa, nameof(cpa)))
            {
                _db.SetCPA2(cpa, 2);
                TempData["Success"] = "Tu Información general ha sido editada.";
                return RedirectToAction("Index", "Home");
            }

            CargarCatalogosFormulario();
            return View(cpa);
        }

        // Lógica de Sincronización de Archivos
        private void SincronizarDocumentosExistentes(string matricula)
        {
            var solicitudes = _db.getSolicitudesFiltered();
            var solicitud = solicitudes.FirstOrDefault(s => s.Username == matricula);

            if (solicitud != null)
            {
                var segAdmins = _db.GetSeguimientoAdministrativos(0);
                var segAdmin = segAdmins.FirstOrDefault(x => x.Matricula == matricula);

                if (segAdmin != null)
                {
                    // Procesar documentos (CV, CV Inglés, Seguro Facultativo)
                    MoverYRegistrarDocumento(solicitud.CV_español_ruta, segAdmin, "cv", matricula);
                    MoverYRegistrarDocumento(solicitud.CV_ingles_ruta, segAdmin, "cvIG", matricula);
                    MoverYRegistrarDocumento(solicitud.Constancia_IMSS_ruta, segAdmin, "sf", matricula);
                }
            }
        }

        private void MoverYRegistrarDocumento(string rutaRelativa, SeguimientoAdministrativo segAdmin, string tipo, string matricula)
        {
            if (!string.IsNullOrEmpty(rutaRelativa))
            {
                var newPath = CopySolicitudFileToSegAdmin(rutaRelativa, segAdmin, tipo);
                if (!string.IsNullOrEmpty(newPath))
                {
                    _db.SetNombreArchivo(segAdmin.Id_SegimientoAdmin, matricula, tipo, newPath);
                    _db.SetSeguimientoAdministrativo(segAdmin.Id_SegimientoAdmin, matricula, tipo, 0);
                }
            }
        }

        private string CopySolicitudFileToSegAdmin(string sourceRelativePath, SeguimientoAdministrativo segAdmin, string tipo)
        {
            if (string.IsNullOrEmpty(sourceRelativePath)) return null;

            // En .NET 10 combinamos rutas físicas usando el WebRootPath
            string sourcePath = Path.Combine(_env.WebRootPath, sourceRelativePath.TrimStart('~', '/').Replace("\\", "/"));

            if (!System.IO.File.Exists(sourcePath)) return null;

            // Estructura de carpetas UTTN: Generacion/Carrera/Grado/Matricula
            string genDir = (segAdmin.Año ?? "SinGeneracion").Replace(" ", "_");
            string carDir = (segAdmin.Nombre ?? "SinCarrera").Replace(" ", "_");
            string graDir = (segAdmin.Grado ?? "SinGrado").Replace(" ", "_");

            string destFolder = Path.Combine(_env.WebRootPath, "Media", "DocumentosAlumnos", genDir, carDir, graDir, segAdmin.Matricula);

            if (!Directory.Exists(destFolder)) Directory.CreateDirectory(destFolder);

            string fileName = $"{tipo.ToUpper()}_{DateTime.Now:yyyyMMdd_HHmmss}{Path.GetExtension(sourcePath)}";
            string destPath = Path.Combine(destFolder, fileName);

            try
            {
                System.IO.File.Copy(sourcePath, destPath, true);
                return fileName;
            }
            catch
            {
                return null;
            }
        }
    }
}