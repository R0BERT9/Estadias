using EstadiasUTTNCore.Models;
using EstadiasUTTNCore.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;

namespace EstadiasUTTNCore.Controllers
{
    // [CustomAuthorize(Users = "1,4")]
    public class PreEstadiasController : BaseController
    {
        private readonly IWebHostEnvironment _env;

        // Inyectamos la DB y el Environment para manejar archivos físicos
        public PreEstadiasController(DBConnection db, IWebHostEnvironment env) : base(db)
        {
            _env = env;
        }

        private bool IsAdmin()
        {
            int? idPerfil = HttpContext.Session.GetInt32("IdPerfil");
            int[] permitidos = { 1, 2, 3, 4, 1014 };
            return idPerfil.HasValue && permitidos.Contains(idPerfil.Value);
        }

        // ================== INDEX ==================
        public IActionResult Index(int? idCarrera = null, int? idGrado = null, string busqueda = "", int? idEspecialidad = null)
        {
            if (!IsAdmin()) return RedirectToAction("Index", "Home");

            int usuarioPerfil = HttpContext.Session.GetInt32("IdPerfil") ?? 0;
            int usuarioArea = HttpContext.Session.GetInt32("Area") ?? 0;
            bool esCoordinador = (usuarioPerfil == 4);

            if (esCoordinador && usuarioArea > 0) idCarrera = usuarioArea;

            // Datos para UI
            var catGrados = _db.GetGrados() ?? new List<Grado>();
            ViewBag.Carreras = _db.GetCarrera() ?? new List<Carrera>();
            ViewBag.Grados = catGrados;
            ViewBag.UsuarioPerfil = usuarioPerfil;
            ViewBag.UsuarioArea = esCoordinador ? usuarioArea : 0;
            ViewBag.SelectedCarrera = idCarrera;
            ViewBag.SelectedGrado = idGrado;
            ViewBag.SearchText = busqueda;

            var lista = _db.getSolicitudesFilteredWithPhones(null, null, idCarrera, null, null, null) ?? new List<Solicitud>();

            // Filtrar alumnos en Pre-Estadía
            var alumnos = _db.GetAlumnos() ?? new List<EstadiasUTTNCore.Models.GestionUsuarios.Alumno>();
            var idGrado5to = catGrados.FirstOrDefault(g => (g.grado ?? "").Trim().ToLower() == "5to")?.IdGrado ?? 0;
            var idGrado10mo = catGrados.FirstOrDefault(g => (g.grado ?? "").Trim().ToLower() == "10mo")?.IdGrado ?? 0;

            var alumnosPreEstadia = alumnos
                .Where(a => a.Cuatrimestre == 5 || a.Cuatrimestre == 10)
                .ToDictionary(a => a.Matricula, a => a.Cuatrimestre);

            lista = lista.Where(s =>
                !string.IsNullOrEmpty(s.Username)
                && alumnosPreEstadia.TryGetValue(s.Username, out int cuatri)
                && ((cuatri == 5 && s.IdGrado == idGrado5to) || (cuatri == 10 && s.IdGrado == idGrado10mo))
            ).ToList();

            if (idGrado.HasValue && idGrado.Value > 0)
                lista = lista.Where(s => s.IdGrado == idGrado.Value).ToList();

            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                var srch = NormalizeText(busqueda.Trim());
                lista = lista.Where(s =>
                    s.Username.Contains(busqueda, StringComparison.OrdinalIgnoreCase) ||
                    NormalizeText($"{s.Nombre} {s.Paterno} {s.Materno}").Contains(srch)
                ).ToList();
            }

            return View(lista.OrderBy(s => $"{s.Nombre} {s.Paterno} {s.Materno}").ToList());
        }

        // ================== VER / DESCARGAR DOCUMENTO ==================
        [HttpGet]
        public IActionResult VerDocumento(string matricula, string tipo)
        {
            var path = TryResolvePdfPath(matricula, tipo);
            if (string.IsNullOrEmpty(path) || !System.IO.File.Exists(path)) return NotFound();

            return PhysicalFile(path, "application/pdf");
        }

        [HttpGet]
        public IActionResult DescargarDocumento(string matricula, string tipo)
        {
            var path = TryResolvePdfPath(matricula, tipo);
            if (string.IsNullOrEmpty(path) || !System.IO.File.Exists(path)) return NotFound();

            var soli = GetSolicitudByMatricula(matricula);
            var downloadName = BuildDownloadFileName(soli, NormalizaCampo(tipo));

            return PhysicalFile(path, "application/pdf", downloadName);
        }

        // ================== DESCARGAR ZIP ==================
        [HttpGet]
        public IActionResult DescargarArchivosPorId(int idSolicitud, string matricula, string nombre, string paterno, string materno)
        {
            string nombreZip = $"{paterno} {materno} {nombre}.zip".Replace(" ", "_");
            var archivos = new List<string>();
            var tipos = new[] { "cv", "cvIG", "sf" };

            foreach (var t in tipos)
            {
                var p = TryResolvePdfPath(matricula, t);
                if (!string.IsNullOrEmpty(p) && System.IO.File.Exists(p)) archivos.Add(p);
            }

            if (!archivos.Any()) return NotFound("No hay documentos.");

            using (var ms = new MemoryStream())
            {
                using (var zip = new ZipArchive(ms, ZipArchiveMode.Create, true))
                {
                    foreach (var arc in archivos)
                    {
                        zip.CreateEntryFromFile(arc, Path.GetFileName(arc));
                    }
                }
                return File(ms.ToArray(), "application/zip", nombreZip);
            }
        }

        // ================== HELPERS DE RUTAS ==================
        private string TryResolvePdfPath(string matricula, string tipo)
        {
            string campo = NormalizaCampo(tipo);
            string subCarpeta = campo switch
            {
                "cv" => "Curriculums Español",
                "cvIG" => "Curriculums Ingles",
                "sf" => "Constancia_IMSS",
                _ => ""
            };

            if (string.IsNullOrEmpty(subCarpeta)) return null;

            // Ruta física en wwwroot
            string baseFisica = Path.Combine(_env.WebRootPath, "UploadedFiles", subCarpeta);
            if (!Directory.Exists(baseFisica)) return null;

            string patron = campo switch
            {
                "cv" => "Español",
                "cvIG" => "Ingles",
                _ => "Constancia_IMSS"
            };

            var archivo = Directory.GetFiles(baseFisica, $"*{matricula}*{patron}*.pdf")
                .OrderByDescending(f => System.IO.File.GetLastWriteTime(f))
                .FirstOrDefault();

            return archivo;
        }

        // Los métodos de normalización de texto y campos se mantienen igual, 
        // solo asegúrate de que usen _db en lugar de db.

        private static string NormalizeText(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;
            return input.ToLowerInvariant().Normalize(NormalizationForm.FormD)
                .Where(ch => CharUnicodeInfo.GetUnicodeCategory(ch) != UnicodeCategory.NonSpacingMark)
                .Aggregate(new StringBuilder(), (sb, ch) => sb.Append(ch))
                .ToString().Normalize(NormalizationForm.FormC);
        }

        private string NormalizaCampo(string tipo)
        {
            return tipo?.ToLower().Trim() switch
            {
                "cv" or "cvespañol" or "cv_español" => "cv",
                "cvig" or "cv_ingles" or "cv ingles" => "cvIG",
                "sf" or "imss" or "constancia_imss" => "sf",
                _ => tipo
            };
        }

        private Solicitud GetSolicitudByMatricula(string matricula)
        {
            return _db.getSolicitudesFilteredWithPhones()
                .FirstOrDefault(x => string.Equals(x.Username, matricula, StringComparison.OrdinalIgnoreCase));
        }

        private string BuildDownloadFileName(Solicitud soli, string campo)
        {
            string nombre = soli != null ? $"{soli.Nombre} {soli.Paterno} {soli.Materno}".Trim() : "Alumno";
            string etiqueta = campo == "cv" ? "CV_ESPANOL" : campo == "cvIG" ? "CV_INGLES" : "IMSS";
            return $"{nombre}_{etiqueta}.pdf";
        }
    }
}