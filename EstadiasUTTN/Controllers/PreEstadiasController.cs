using EstadiasUTTN.Models;
using EstadiasUTTN.ViewModel;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Web.Mvc;

namespace EstadiasUTTN.Controllers
{
    [CustomAuthorize(Users = "1,4")]
    public class PreEstadiasController : Controller
    {
        private readonly DBConnection db = new DBConnection();

        private bool IsAdmin()
        {
            try
            {
                int idPerfil = 0;
                if (Session["IdPerfil"] != null)
                    int.TryParse(Session["IdPerfil"].ToString(), out idPerfil);

                int[] permitidos = new[] { 1, 2, 3, 4, 1014 };
                return permitidos.Contains(idPerfil);
            }
            catch { return false; }
        }

        private int GetUsuarioPerfil()
        {
            try { return Session["IdPerfil"] != null ? Convert.ToInt32(Session["IdPerfil"]) : 0; }
            catch { return 0; }
        }

        private int GetUsuarioArea()
        {
            try { return Session["Area"] != null ? Convert.ToInt32(Session["Area"]) : 0; }
            catch { return 0; }
        }

        public ActionResult Index(int? idCarrera = null, int? idGrado = null, string busqueda = "", int? idEspecialidad = null)
        {
            if (!IsAdmin())
                return View("~/Views/Home/Index.cshtml");

            int usuarioPerfil = GetUsuarioPerfil();
            int usuarioArea = GetUsuarioArea();
            bool esCoordinador = (usuarioPerfil == 4);

            // Forzar carrera del coordinador
            if (esCoordinador && usuarioArea > 0)
                idCarrera = usuarioArea;

            // Datos para UI
            var catCarreras = db.GetCarrera() ?? new List<Carrera>();
            var catGrados = db.GetGrados() ?? new List<Grado>();
            ViewBag.Carreras = catCarreras;
            ViewBag.Grados = catGrados;
            ViewBag.UsuarioPerfil = usuarioPerfil;
            ViewBag.UsuarioArea = esCoordinador ? usuarioArea : 0;

            ViewBag.SelectedCarrera = idCarrera;
            ViewBag.SelectedGrado = idGrado;
            ViewBag.SearchText = busqueda;
            ViewBag.SelectedEspecialidad = idEspecialidad;

            // Traer por carrera para reducir volumen
            var lista = db.getSolicitudesFilteredWithPhones(null, null, idCarrera, null, null, null) ?? new List<Solicitud>();

            // --- FILTRAR SOLO ALUMNOS EN PRE-ESTADIA (5to o 10mo cuatrimestre Y solicitud correspondiente) ---
            var alumnos = db.GetAlumnos() ?? new List<ProyectoIntegracion.Models.GestionUsuarios.Alumno>();
            // Obtener los IdGrado reales para 5to y 10mo
            var idGrado5to = catGrados.FirstOrDefault(g => (g.grado ?? "").Trim().ToLower() == "5to")?.IdGrado ?? 0;
            var idGrado10mo = catGrados.FirstOrDefault(g => (g.grado ?? "").Trim().ToLower() == "10mo")?.IdGrado ?? 0;
            var alumnosPreEstadia = alumnos
                .Where(a => a.Cuatrimestre == 5 || a.Cuatrimestre == 10)
                .ToDictionary(a => a.Matricula, a => a.Cuatrimestre);
            lista = lista.Where(s =>
                !string.IsNullOrEmpty(s.Username)
                && alumnosPreEstadia.TryGetValue(s.Username, out int cuatri)
                && (
                    (cuatri == 5 && s.IdGrado == idGrado5to) ||
                    (cuatri == 10 && s.IdGrado == idGrado10mo)
                )
            ).ToList();

            // Filtro por cuatrimestre (Id que llega del combo)
            if (idGrado.HasValue && idGrado.Value > 0)
            {
                // Filtrar directamente por IdGrado
                lista = lista.Where(s => s.IdGrado.HasValue && s.IdGrado.Value == idGrado.Value).ToList();
            }

            // Búsqueda por matrícula o nombre
            if (!string.IsNullOrWhiteSpace(busqueda))
            {
                var srch = NormalizeText(busqueda.Trim());
                lista = lista.Where(s =>
                {
                    if (!string.IsNullOrEmpty(s.Username) &&
                        s.Username.IndexOf(busqueda, StringComparison.OrdinalIgnoreCase) >= 0)
                        return true;

                    var nombre = NormalizeText(string.Join(" ", new[] { s.Nombre, s.Paterno, s.Materno }
                        .Where(x => !string.IsNullOrWhiteSpace(x))));
                    return nombre.IndexOf(srch, StringComparison.Ordinal) >= 0;
                }).ToList();
            }

            // Filtro por especialidad (la vista ya no lo usa mantenido por compatibilidad)
            if (idEspecialidad.HasValue && idEspecialidad.Value > 0)
            {
                var vinc = db.GetVincSegAdmins(1, idCarrera, idEspecialidad, null, null, null) ?? new List<VincSegAdmin>();
                var mats = new HashSet<string>(vinc.Select(v => v.Username), StringComparer.OrdinalIgnoreCase);
                lista = lista.Where(s => !string.IsNullOrEmpty(s.Username) && mats.Contains(s.Username)).ToList();
            }

            // Ordenar alfabéticamente por nombre completo
            lista = lista
                .OrderBy(s => (s.Nombre ?? "") + " " + (s.Paterno ?? "") + " " + (s.Materno ?? ""))
                .ToList();

            return View(lista);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Filtrar(int? idCarrera = null, int? idGrado = null, string busqueda = "", int? idEspecialidad = null)
        {
            int usuarioPerfil = GetUsuarioPerfil();
            int usuarioArea = GetUsuarioArea();
            bool esCoordinador = (usuarioPerfil == 4);

            if (esCoordinador && usuarioArea > 0)
                idCarrera = usuarioArea;

            return RedirectToAction("Index", new { idCarrera, idGrado, busqueda, idEspecialidad });
        }

        // (Compatibilidad) Especialidades por carrera
        [HttpGet]
        public JsonResult GetEspecialidadesByCarrera(int? idCarrera)
        {
            try
            {
                var areas = db.GetAreas() ?? new List<Area>();

                if (idCarrera.HasValue && idCarrera.Value > 0)
                {
                    var vinc = db.GetVincSegAdmins(1, idCarrera, null, null, null, null) ?? new List<VincSegAdmin>();
                    var ids = vinc.Select(v => v.IdArea).Distinct().ToList();
                    areas = areas.Where(a => ids.Contains(a.IdArea)).OrderBy(a => a.nombre).ToList();
                }
                else
                {
                    areas = areas.OrderBy(a => a.nombre).ToList();
                }

                var result = areas.Select(a => new { Value = a.IdArea, Text = a.nombre }).ToList();
                return Json(new { success = true, data = result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public ActionResult VerDocumento(string matricula, string tipo)
        {
            try
            {
                var path = TryResolvePdfPath(matricula, tipo);
                if (string.IsNullOrEmpty(path) || !System.IO.File.Exists(path))
                    return HttpNotFound("No se encontró el archivo solicitado.");

                var cd = new System.Net.Mime.ContentDisposition
                {
                    FileName = Path.GetFileName(path),
                    Inline = true
                };
                Response.AppendHeader("Content-Disposition", cd.ToString());

                return File(path, "application/pdf");
            }
            catch
            {
                return HttpNotFound("Error al abrir el documento.");
            }
        }

        [HttpGet]
        public ActionResult DescargarDocumento(string matricula, string tipo)
        {
            try
            {
                var path = TryResolvePdfPath(matricula, tipo);
                if (string.IsNullOrEmpty(path) || !System.IO.File.Exists(path))
                    return HttpNotFound("No se encontró el archivo solicitado.");

                var soli = GetSolicitudByMatricula(matricula);
                var campo = NormalizaCampo(tipo);
                var downloadName = BuildDownloadFileName(soli, campo);
                SetContentDisposition("attachment", downloadName);
                return File(path, "application/pdf");
            }
            catch
            {
                return HttpNotFound("Error al descargar el documento.");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult Eliminar(int idSolicitud)
        {
            if (!IsAdmin())
                return Json(new { success = false, message = "No autorizado." });
            try
            {
                db.setSolicitud(null, 3, idSolicitud, null); // op=3 es eliminar
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }

        public ActionResult AlumnosVinculados(int? idCarrera = null)
        {
            int usuarioPerfil = GetUsuarioPerfil();
            int usuarioArea = GetUsuarioArea();
            bool esCoordinador = (usuarioPerfil == 4);

            // Forzar carrera del coordinador
            if (esCoordinador && usuarioArea > 0)
                idCarrera = usuarioArea;

            var alumnos = db.GetAlumnos() ?? new List<ProyectoIntegracion.Models.GestionUsuarios.Alumno>();

            alumnos = alumnos
                .Where(a => a.Cuatrimestre == 11 && !string.IsNullOrWhiteSpace(a.MicrosoftIdentifier))
                .ToList();

            if (idCarrera.HasValue)
            {
                alumnos = alumnos.Where(a => a.IdCarrera == idCarrera.Value).ToList();
            }

            ViewBag.Carreras = db.GetCarrera() ?? new List<Carrera>();
            ViewBag.SelectedCarrera = idCarrera;
            ViewBag.UsuarioPerfil = usuarioPerfil;
            ViewBag.UsuarioArea = esCoordinador ? usuarioArea : 0;

            return View(alumnos);
        }

        private static string NormalizeText(string input)
        {
            if (string.IsNullOrWhiteSpace(input)) return string.Empty;
            string normalized = input.ToLowerInvariant().Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(normalized.Length);
            foreach (var ch in normalized)
            {
                var uc = CharUnicodeInfo.GetUnicodeCategory(ch);
                if (uc != UnicodeCategory.NonSpacingMark) sb.Append(ch);
            }
            return sb.ToString().Normalize(NormalizationForm.FormC);
        }

        private string DescNombreCompleto(Solicitud s)
        {
            var partes = new[] { s.Nombre, s.Paterno, s.Materno }
                .Where(p => !string.IsNullOrWhiteSpace(p));
            return string.Join(" ", partes);
        }

        private string NormalizaCampo(string tipo)
        {
            if (string.IsNullOrWhiteSpace(tipo)) return null;
            switch (tipo.Trim().ToLower())
            {
                case "cv":
                case "cvespañol":
                case "cv_español":
                case "cv-español":
                    return "cv";
                case "cvig":
                case "cv_ingles":
                case "cv-ingles":
                case "cv inglés":
                case "cv ingles":
                    return "cvIG";
                case "sf":
                case "imss":
                case "constancia_imss":
                case "constancia-imss":
                    return "sf";
                default:
                    return tipo;
            }
        }

        private string GetRutaRelativaDocumento(Solicitud s, string tipo)
        {
            var campo = NormalizaCampo(tipo);
            switch (campo)
            {
                case "cv": return s.CV_español_ruta;
                case "cvIG": return s.CV_ingles_ruta;
                case "sf": return s.Constancia_IMSS_ruta;
                default: return null;
            }
        }

        private Solicitud GetSolicitudByMatricula(string matricula)
        {
            if (string.IsNullOrWhiteSpace(matricula)) return null;
            var lista = db.getSolicitudesFilteredWithPhones();
            return lista.FirstOrDefault(x => string.Equals(x.Username, matricula, StringComparison.OrdinalIgnoreCase));
        }

        private string TryResolvePdfPath(string matricula, string tipo)
        {
            if (string.IsNullOrWhiteSpace(matricula) || string.IsNullOrWhiteSpace(tipo))
                return null;

            string campo = NormalizaCampo(tipo);
            string subCarpeta = "";
            string patronTipo = "";
            switch (campo)
            {
                case "cv":
                    subCarpeta = "Curriculums Español";
                    patronTipo = "Español";
                    break;
                case "cvIG":
                    subCarpeta = "Curriculums Ingles";
                    patronTipo = "Ingles";
                    break;
                case "sf":
                    subCarpeta = "Constancia_IMSS";
                    patronTipo = "Constancia_IMSS";
                    break;
                default:
                    return null;
            }

            string baseVirtual = "~/UploadedFiles/" + subCarpeta;
            string baseFisica;
            try { baseFisica = Server.MapPath(baseVirtual); } catch { return null; }
            if (string.IsNullOrEmpty(baseFisica) || !Directory.Exists(baseFisica))
                return null;

            // Buscar archivos que contengan la matrícula y el tipo en el nombre
            var archivos = Directory.GetFiles(baseFisica, "*" + matricula + "*" + patronTipo + "*.pdf", SearchOption.TopDirectoryOnly);
            if (archivos.Length == 0)
                return null;

            // Seleccionar el archivo más reciente
            var archivoReciente = archivos
                .Select(f => new { Path = f, Fecha = System.IO.File.GetLastWriteTime(f) })
                .OrderByDescending(x => x.Fecha)
                .FirstOrDefault();

            return archivoReciente?.Path;
        }

        private IEnumerable<string> GetSubcarpetasPorTipo(string campo)
        {
            switch (campo)
            {
                case "cv": return new[] { "Curriculums Español", "Curriculums Espanol" };
                case "cvIG": return new[] { "Curriculums Ingles" };
                case "sf": return new[] { "Constancia_IMSS" };
                default: return new string[0];
            }
        }

        private string EligePorTipo(IEnumerable<string> archivos, string campo)
        {
            if (archivos == null) return null;
            foreach (var f in archivos)
            {
                var n = Path.GetFileName(f) ?? "";
                if (CoincidePorTipo(n, campo))
                    return f;
            }
            return archivos.FirstOrDefault();
        }

        private bool CoincidePorTipo(string fileName, string campo)
        {
            var n = fileName ?? "";
            switch (campo)
            {
                case "cv":
                    return n.IndexOf("español", StringComparison.OrdinalIgnoreCase) >= 0
                           || n.IndexOf("espanol", StringComparison.OrdinalIgnoreCase) >= 0;
                case "cvIG":
                    return n.IndexOf("inglés", StringComparison.OrdinalIgnoreCase) >= 0
                           || n.IndexOf("ingles", StringComparison.OrdinalIgnoreCase) >= 0;
                case "sf":
                    return n.IndexOf("constancia_imss", StringComparison.OrdinalIgnoreCase) >= 0
                           || n.IndexOf("imss", StringComparison.OrdinalIgnoreCase) >= 0;
                default:
                    return true;
            }
        }

        private string BuildDownloadFileName(Solicitud soli, string campo)
        {
            string nombre = soli != null ? DescNombreCompleto(soli) : "Documento";
            if (string.IsNullOrWhiteSpace(nombre))
                nombre = "Documento";

            string tipoEtiqueta;
            switch (campo)
            {
                case "cv": tipoEtiqueta = "CV ESPAÑOL"; break;
                case "cvIG": tipoEtiqueta = "CV INGLES"; break;
                case "sf": tipoEtiqueta = "CONSTANCIA_IMSS"; break;
                default: tipoEtiqueta = "DOCUMENTO"; break;
            }

            string final = $"{nombre.Trim()}_{tipoEtiqueta}.pdf";

            var invalid = Path.GetInvalidFileNameChars();
            var chars = final.Where(c => !invalid.Contains(c)).ToArray();
            return new string(chars);
        }

        private void SetContentDisposition(string dispositionType, string fileNameUtf8)
        {
            var ascii = ToAsciiFileName(fileNameUtf8);
            var rfc5987 = Uri.EscapeDataString(fileNameUtf8);
            var header = $"{dispositionType}; filename=\"{ascii}\"; filename*=UTF-8''{rfc5987}";
            Response.AppendHeader("Content-Disposition", header);
        }

        private string ToAsciiFileName(string input)
        {
            if (string.IsNullOrEmpty(input)) return "Archivo.pdf";

            string normalized = input.Normalize(NormalizationForm.FormD);
            var filtered = new List<char>(normalized.Length);
            foreach (var ch in normalized)
            {
                var uc = CharUnicodeInfo.GetUnicodeCategory(ch);
                if (uc != UnicodeCategory.NonSpacingMark)
                    filtered.Add(ch);
            }
            string noDiacritics = new string(filtered.ToArray()).Normalize(NormalizationForm.FormC);
            noDiacritics = noDiacritics.Replace('Ñ', 'N').Replace('ñ', 'n');

            var invalid = Path.GetInvalidFileNameChars();
            var ascii = new string(noDiacritics.Where(c => !invalid.Contains(c)).ToArray());

            if (!ascii.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                ascii += ".pdf";

            return ascii;
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public JsonResult CambiarEstadoDocumento(int idSolicitud, string tipo, bool estado)
        {
            if (!IsAdmin())
                return Json(new { success = false, message = "No autorizado." });

            try
            {
                var campo = NormalizaCampo(tipo);
                if (campo != "cv" && campo != "cvIG" && campo != "sf")
                    return Json(new { success = false, message = "Tipo de documento inválido." });

                db.ActualizarEstadoDocumento(idSolicitud, campo, estado);
                return Json(new { success = true });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = ex.Message });
            }
        }


        [HttpGet]
        public ActionResult DescargarArchivosPorId(int idSolicitud, string matricula, string nombre, string paterno, string materno)
        {
            if (string.IsNullOrWhiteSpace(matricula))
                return HttpNotFound("Matrícula no proporcionada.");

            // Construir nombre del ZIP: Paterno Materno Nombre Matricula.zip (sin guiones bajos)
            string nombreZip = $"{paterno} {materno} {nombre}.zip";
            var invalid = Path.GetInvalidFileNameChars();
            nombreZip = new string(nombreZip.Where(c => !invalid.Contains(c)).ToArray());

            // Buscar documentos en las carpetas conocidas usando TryResolvePdfPath
            var archivos = new List<string>();
            var tipos = new[] { "cv", "cvIG", "sf" };
            foreach (var tipo in tipos)
            {
                var path = TryResolvePdfPath(matricula, tipo);
                if (!string.IsNullOrEmpty(path) && System.IO.File.Exists(path))
                    archivos.Add(path);
            }

            if (archivos.Count == 0)
                return HttpNotFound("No se encontraron documentos para este alumno.");

            var memoryStream = new MemoryStream();
            try
            {
                using (var zip = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                {
                    foreach (var archivo in archivos)
                    {
                        var nombreArchivo = Path.GetFileName(archivo);
                        var entry = zip.CreateEntry(nombreArchivo);
                        using (var entryStream = entry.Open())
                        using (var fileStream = new FileStream(archivo, FileMode.Open, FileAccess.Read))
                        {
                            fileStream.CopyTo(entryStream);
                        }
                    }
                }
                memoryStream.Position = 0;
                byte[] zipBytes = memoryStream.ToArray();
                return File(zipBytes, "application/zip", nombreZip);
            }
            catch (Exception ex)
            {
                memoryStream?.Dispose();
                System.Diagnostics.Debug.WriteLine($"Error en DescargarArchivosPorId: {ex.Message}");
                return HttpNotFound("Error al generar el archivo ZIP: " + ex.Message);
            }
        }
    }
}