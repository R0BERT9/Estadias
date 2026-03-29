using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EstadiasUTTN.Models;
using EstadiasUTTN.ViewModel;
using System.IO;
using System.IO.Compression;

namespace EstadiasUTTN.Controllers
{
    [CustomAuthorize(Users = "1")] // Ajusta según tu sistema de roles
    public class SeguimientoAdministrativoMasterController : Controller
    {
        DBConnection db = new DBConnection();
        List<SeguimientoAdministrativo> LSegAdmin = new List<SeguimientoAdministrativo>();


        // Listas para dropdowns
        List<Grupo> grupos;
        List<Carrera> carreras;
        List<Area> areas;
        List<Turno> turnos;
        List<Grado> grados;

        public SeguimientoAdministrativoMasterController()
        {
            try
            {
                LSegAdmin = db.GetSeguimientoAdministrativos(0); // 0 para traer todos
                foreach (var alumno in LSegAdmin)
                {
                    System.Diagnostics.Debug.WriteLine($"Alumno: {alumno.NombreAlumno} - {alumno.Matricula}");
                }
                if (LSegAdmin == null || !LSegAdmin.Any())
                {
                    System.Diagnostics.Debug.WriteLine("ADVERTENCIA: No se cargaron datos de seguimiento administrativo");
                    LSegAdmin = new List<SeguimientoAdministrativo>();
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"Cargados {LSegAdmin.Count} registros de seguimiento administrativo");
                }

                grupos = db.GetGrupos();
                carreras = db.GetCarrera();
                areas = db.GetAreas();
                turnos = db.GetTurnos();
                grados = db.GetGrados();
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"ERROR en constructor: {ex.Message}");
                // Inicializar listas vacías para evitar NullReferenceException
                LSegAdmin = new List<SeguimientoAdministrativo>();
                grupos = new List<Grupo>();
                carreras = new List<Carrera>();
                areas = new List<Area>();
                turnos = new List<Turno>();
                grados = new List<Grado>();
            }
        }

        // GET: SeguimientoAdministrativoMaster
        public ActionResult Index()
        {
            ViewBag.Grupos = grupos;
            ViewBag.Carreras = carreras;
            ViewBag.Areas = areas;
            ViewBag.Turnos = turnos;
            ViewBag.Grados = grados;
            ViewBag.UsuarioArea = 0; // 0 = master, no restringe carrera

            return View(LSegAdmin);
        }

        [HttpPost]
        [CustomAuthorize(Users = "1")]
        public ActionResult FiltrarSeguimientoMaster(int? idCarrera = null, int? idArea = null, int? idTurno = null, int? idGrado = null, int? idGrupo = null, string busqueda = "")
        {
            List<SeguimientoAdministrativo> segAdminFiltrados;

            try
            {
                // Mantén selección de la UI
                var selCarrera = idCarrera;
                var selArea = idArea;
                var selTurno = idTurno;
                var selGrado = idGrado;
                var selGrupo = idGrupo;

                // Normaliza: 0 => null
                idCarrera = (idCarrera.HasValue && idCarrera.Value > 0) ? idCarrera : null;
                idArea = (idArea.HasValue && idArea.Value > 0) ? idArea : null;
                idTurno = (idTurno.HasValue && idTurno.Value > 0) ? idTurno : null;
                idGrado = (idGrado.HasValue && idGrado.Value > 0) ? idGrado : null;
                idGrupo = (idGrupo.HasValue && idGrupo.Value > 0) ? idGrupo : null;

                bool hasCarrera = idCarrera.HasValue;
                bool hasArea = idArea.HasValue;
                bool hasTurno = idTurno.HasValue;
                bool hasGrado = idGrado.HasValue;
                bool hasGrupo = idGrupo.HasValue;

                // Trae SIEMPRE el universo y filtra en memoria (evita ambigüedades del 'op')
                var vinc = db.GetVincSegAdmins(1, null, null, null, null, null);

                IEnumerable<VincSegAdmin> q = vinc;
                if (hasCarrera) q = q.Where(v => v.IdCarrera == idCarrera.Value);
                if (hasArea) q = q.Where(v => v.IdArea == idArea.Value);
                if (hasTurno) q = q.Where(v => v.IdTurno == idTurno.Value);
                if (hasGrado) q = q.Where(v => v.IdGrado == idGrado.Value);
                if (hasGrupo) q = q.Where(v => v.IdGrupo == idGrupo.Value);

                var vincFiltrado = q.ToList();
                System.Diagnostics.Debug.WriteLine($"[FiltrarSeguimientoMaster] filtros: carrera={idCarrera ?? 0}, area={idArea ?? 0}, turno={idTurno ?? 0}, grado={idGrado ?? 0}, grupo={idGrupo ?? 0} -> {vincFiltrado.Count} registros");

                // Intersección por Username contra LSegAdmin y búsqueda textual
                var userSet = new HashSet<string>(vincFiltrado.Select(v => v.Username));
                segAdminFiltrados = LSegAdmin
                    .Where(s => userSet.Contains(s.Username))
                    .Where(s => string.IsNullOrWhiteSpace(busqueda) ||
                                s.Username.IndexOf(busqueda, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                s.NombreAlumno.IndexOf(busqueda, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                s.Paterno.IndexOf(busqueda, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                s.Materno.IndexOf(busqueda, StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();

                // ViewBags
                ViewBag.Grupos = grupos;
                ViewBag.Carreras = carreras;
                ViewBag.Areas = areas;
                ViewBag.Turnos = turnos;
                ViewBag.Grados = grados;
                ViewBag.UsuarioArea = 0;

                ViewBag.SelectedCarrera = selCarrera;
                ViewBag.SelectedArea = selArea;
                ViewBag.SelectedTurno = selTurno;
                ViewBag.SelectedGrado = selGrado;
                ViewBag.SelectedGrupo = selGrupo;
                ViewBag.SearchText = busqueda;

                return View("Index", segAdminFiltrados);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en FiltrarSeguimientoMaster: {ex.Message}");
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public ActionResult Index(int IdSeguimientoAdministrativo, string matricula, string campo)
        {
            int res = db.SetSeguimientoAdministrativo(IdSeguimientoAdministrativo, matricula, campo, 1);
            if (res > 0)
                LSegAdmin = db.GetSeguimientoAdministrativos(0);
            return View(LSegAdmin);
        }

        [ActionName("AddDocumentStatus")]
        [HttpPost]
        public string AddDocumentStatus(int IdSeguimientoAdministrativo, string matricula, string campo)
        {
            int res = db.SetSeguimientoAdministrativo(IdSeguimientoAdministrativo, matricula, campo, 1);
            SeguimientoAdministrativo segAdmin = new SeguimientoAdministrativo();
            if (res > 0)
            {
                LSegAdmin = db.GetSeguimientoAdministrativos(0);
                segAdmin = LSegAdmin.FirstOrDefault(x => x.Matricula == matricula);
            }
            var jsonSerializer = new System.Web.Script.Serialization.JavaScriptSerializer();
            string json = jsonSerializer.Serialize(segAdmin);
            return json;
        }

        [ActionName("RemoveDocumentStatus")]
        [HttpPost]
        public string RemoveDocumentStatus(int IdSeguimientoAdministrativo, string matricula, string campo)
        {
            int res = db.SetSeguimientoAdministrativo(IdSeguimientoAdministrativo, matricula, campo, 2);
            SeguimientoAdministrativo segAdmin = new SeguimientoAdministrativo();
            if (res > 0)
            {
                LSegAdmin = db.GetSeguimientoAdministrativos(0);
                segAdmin = LSegAdmin.FirstOrDefault(x => x.Matricula == matricula);
            }
            var jsonSerializer = new System.Web.Script.Serialization.JavaScriptSerializer();
            string json = jsonSerializer.Serialize(segAdmin);
            return json;
        }

        public ActionResult VerDocumento(string matricula, string tipo)
        {
            try
            {
                var segAdmin = LSegAdmin.FirstOrDefault(x => x.Matricula == matricula);
                if (segAdmin == null)
                {
                    LSegAdmin = db.GetSeguimientoAdministrativos(0);
                    segAdmin = LSegAdmin.FirstOrDefault(x => x.Matricula == matricula);
                }

                if (segAdmin == null)
                    return HttpNotFound("No se encontró información del alumno.");

                string nombreArchivo = GetNombreArchivo(segAdmin, tipo);
                if (string.IsNullOrEmpty(nombreArchivo))
                    return HttpNotFound("No se encontró el archivo solicitado.");

                string generacionFolder = string.IsNullOrWhiteSpace(segAdmin.Año) ? "SinGeneracion" : segAdmin.Año.Replace(" ", "_");
                string carreraFolder = string.IsNullOrWhiteSpace(segAdmin.Nombre) ? "SinCarrera" : segAdmin.Nombre.Replace(" ", "_");
                string gradoFolder = string.IsNullOrWhiteSpace(segAdmin.Grado) ? "SinGrado" : segAdmin.Grado.Replace(" ", "_");

                string rutaRelativa = $"~/Media/DocumentosAlumnos/{generacionFolder}/{carreraFolder}/{gradoFolder}/{segAdmin.Matricula}/{nombreArchivo}";
                string rutaFisica = Server.MapPath(rutaRelativa);

                if (!System.IO.File.Exists(rutaFisica))
                    return HttpNotFound("El archivo no existe en el servidor.");

                return File(rutaFisica, "application/pdf");
            }
            catch (Exception)
            {
                return HttpNotFound("Error al cargar el documento.");
            }
        }

        [HttpGet]
        public JsonResult GetEspecialidadesByCarrera(int? idCarrera)
        {
            List<Area> especialidades = new List<Area>();

            if (idCarrera.HasValue)
            {
                var vincSegAdmins = db.GetVincSegAdmins(1, idCarrera, null, null, null, null);
                var especialidadesIds = vincSegAdmins
                    .Where(v => v.IdCarrera == idCarrera)
                    .Select(v => v.IdArea)
                    .Distinct()
                    .ToList();

                especialidades = areas.Where(a => especialidadesIds.Contains(a.IdArea)).ToList();
            }
            else
            {
                especialidades = areas;
            }

            var result = especialidades.Select(e => new {
                Value = e.IdArea,
                Text = e.nombre
            }).OrderBy(e => e.Text).ToList();

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetGruposByCarreraAndEspecialidad(int? idCarrera, int? idEspecialidad, int? idGrado = null, int? idTurno = null)
        {
            List<Grupo> gruposDisponibles = new List<Grupo>();

            if (idCarrera.HasValue || idEspecialidad.HasValue || idGrado.HasValue || idTurno.HasValue)
            {
                var vincSegAdmins = db.GetVincSegAdmins(1, idCarrera, idEspecialidad, idTurno, idGrado, null);

                var gruposIds = vincSegAdmins
                    .Where(v => (!idCarrera.HasValue || v.IdCarrera == idCarrera) &&
                               (!idEspecialidad.HasValue || v.IdArea == idEspecialidad) &&
                               (!idGrado.HasValue || v.IdGrado == idGrado) &&
                               (!idTurno.HasValue || v.IdTurno == idTurno))
                    .Select(v => v.IdGrupo)
                    .Distinct()
                    .ToList();

                gruposDisponibles = grupos.Where(g => gruposIds.Contains(g.IdGrupo)).ToList();
            }
            else
            {
                gruposDisponibles = grupos;
            }

            var result = gruposDisponibles.Select(g => new {
                Value = g.IdGrupo,
                Text = g.grupo
            }).OrderBy(g => g.Text).ToList();

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetGradosByCarreraAndEspecialidad(int? idCarrera, int? idEspecialidad, int? idGrupo = null, int? idTurno = null)
        {
            List<Grado> gradosDisponibles = new List<Grado>();

            if (idCarrera.HasValue || idEspecialidad.HasValue || idGrupo.HasValue || idTurno.HasValue)
            {
                var vincSegAdmins = db.GetVincSegAdmins(1, idCarrera, idEspecialidad, idTurno, null, idGrupo);

                var gradosIds = vincSegAdmins
                    .Where(v => (!idCarrera.HasValue || v.IdCarrera == idCarrera) &&
                               (!idEspecialidad.HasValue || v.IdArea == idEspecialidad) &&
                               (!idGrupo.HasValue || v.IdGrupo == idGrupo) &&
                               (!idTurno.HasValue || v.IdTurno == idTurno))
                    .Select(v => v.IdGrado)
                    .Distinct()
                    .ToList();

                gradosDisponibles = grados.Where(g => gradosIds.Contains(g.IdGrado)).ToList();
            }
            else
            {
                gradosDisponibles = grados;
            }

            var result = gradosDisponibles.Select(g => new {
                Value = g.IdGrado,
                Text = g.grado
            }).OrderBy(g => g.Text).ToList();

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpGet]
        public JsonResult GetTurnosByCarreraAndEspecialidad(int? idCarrera, int? idEspecialidad, int? idGrupo = null, int? idGrado = null)
        {
            List<Turno> turnosDisponibles = new List<Turno>();

            if (idCarrera.HasValue || idEspecialidad.HasValue || idGrupo.HasValue || idGrado.HasValue)
            {
                var vincSegAdmins = db.GetVincSegAdmins(1, idCarrera, idEspecialidad, null, idGrado, idGrupo);

                var turnosIds = vincSegAdmins
                    .Where(v => (!idCarrera.HasValue || v.IdCarrera == idCarrera) &&
                               (!idEspecialidad.HasValue || v.IdArea == idEspecialidad) &&
                               (!idGrupo.HasValue || v.IdGrupo == idGrupo) &&
                               (!idGrado.HasValue || v.IdGrado == idGrado))
                    .Select(v => v.IdTurno)
                    .Distinct()
                    .ToList();

                turnosDisponibles = turnos.Where(t => turnosIds.Contains(t.IdTurno)).ToList();
            }
            else
            {
                turnosDisponibles = turnos;
            }

            var result = turnosDisponibles.Select(t => new {
                Value = t.IdTurno,
                Text = t.turno
            }).OrderBy(t => t.Text).ToList();

            return Json(result, JsonRequestBehavior.AllowGet);
        }

        [HttpPost]
        public ActionResult AceptarDocumento(int idSeguimientoAdministrativo, string matricula, string campo)
        {
            try
            {
                int res = db.SetSeguimientoAdministrativo(idSeguimientoAdministrativo, matricula, campo, 1);

                if (res > 0)
                {
                    LSegAdmin = db.GetSeguimientoAdministrativos(0);
                    var segAdmin = LSegAdmin.FirstOrDefault(x => x.Matricula == matricula);
                    var fecha = GetFechaDocumento(segAdmin, campo);
                    return Json(new
                    {
                        success = true,
                        fecha = fecha != DateTime.MinValue ? fecha.ToString("dd/MM/yyyy HH:mm") : null
                    });
                }
                else
                {
                    return Json(new { success = false, message = "Error al actualizar el estado" });
                }
            }
            catch (Exception)
            {
                return Json(new { success = false, message = "Error interno del servidor" });
            }
        }

        [HttpPost]
        public ActionResult RechazarDocumento(int idSeguimientoAdministrativo, string matricula, string campo)
        {
            try
            {
                var segAdmin = LSegAdmin.FirstOrDefault(x => x.Matricula == matricula);
                if (segAdmin == null)
                {
                    LSegAdmin = db.GetSeguimientoAdministrativos(0);
                    segAdmin = LSegAdmin.FirstOrDefault(x => x.Matricula == matricula);
                }
                if (segAdmin == null)
                    return Json(new { success = false, message = "No se encontró información del alumno" });

                // Actualizar estado en SQL Server primero
                int res = db.SetSeguimientoAdministrativo(idSeguimientoAdministrativo, matricula, campo.ToLower(), 2);
                if (res > 0)
                {
                    JsonResult result = Json(new { success = true });
                    System.Threading.Tasks.Task.Run(() =>
                    {
                        try
                        {
                            string nombreArchivo = GetNombreArchivo(segAdmin, campo);
                            if (!string.IsNullOrEmpty(nombreArchivo))
                            {
                                string generacionFolder = string.IsNullOrWhiteSpace(segAdmin.Año) ? "SinGeneracion" : segAdmin.Año.Replace(" ", "_");
                                string carreraFolder = string.IsNullOrWhiteSpace(segAdmin.Nombre) ? "SinCarrera" : segAdmin.Nombre.Replace(" ", "_");
                                string gradoFolder = string.IsNullOrWhiteSpace(segAdmin.Grado) ? "SinGrado" : segAdmin.Grado.Replace(" ", "_");
                                string rutaRelativa = $"~/Media/DocumentosAlumnos/{generacionFolder}/{carreraFolder}/{gradoFolder}/{segAdmin.Matricula}/{nombreArchivo}";
                                string ruta = Server.MapPath(rutaRelativa);
                                if (System.IO.File.Exists(ruta))
                                {
                                    System.IO.File.Delete(ruta);
                                }
                                db.SetNombreArchivo(segAdmin.Id_SegimientoAdmin, matricula, campo.ToLower(), null);
                            }
                            var mongo = new MongoDBConnection();
                            mongo.EliminarDocumentoAlumno(matricula, campo);
                        }
                        catch (Exception ex)
                        {
                            System.Diagnostics.Debug.WriteLine("Error en tarea de rechazo (archivo/MongoDB): " + ex.Message);
                        }
                    });
                    return result;
                }
                else
                {
                    return Json(new { success = false, message = "Error al actualizar el estado" });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error interno del servidor: " + ex.Message });
            }
        }

        [HttpGet]
        public JsonResult VerificarArchivos(string matricula)
        {
            try
            {
                var segAdmin = LSegAdmin.FirstOrDefault(x => x.Matricula == matricula);
                if (segAdmin == null)
                {
                    LSegAdmin = db.GetSeguimientoAdministrativos(0);
                    segAdmin = LSegAdmin.FirstOrDefault(x => x.Matricula == matricula);
                }

                if (segAdmin == null)
                    return Json(new { hayArchivos = false, mensaje = "No se encontró información del alumno." }, JsonRequestBehavior.AllowGet);

                string generacionFolder = string.IsNullOrWhiteSpace(segAdmin.Año) ? "SinGeneracion" : segAdmin.Año.Replace(" ", "_");
                string carreraFolder = string.IsNullOrWhiteSpace(segAdmin.Nombre) ? "SinCarrera" : segAdmin.Nombre.Replace(" ", "_");
                string gradoFolder = string.IsNullOrWhiteSpace(segAdmin.Grado) ? "SinGrado" : segAdmin.Grado.Replace(" ", "_");

                string rutaCarpetaAlumno = Server.MapPath($"~/Media/DocumentosAlumnos/{generacionFolder}/{carreraFolder}/{gradoFolder}/{segAdmin.Matricula}");

                if (!Directory.Exists(rutaCarpetaAlumno))
                    return Json(new { hayArchivos = false, mensaje = "No se encontraron documentos para este alumno." }, JsonRequestBehavior.AllowGet);

                var archivos = Directory.GetFiles(rutaCarpetaAlumno);

                if (archivos.Length == 0)
                    return Json(new { hayArchivos = false, mensaje = "Este alumno no tiene documentos disponibles para descargar." }, JsonRequestBehavior.AllowGet);

                return Json(new { hayArchivos = true, cantidad = archivos.Length }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { hayArchivos = false, mensaje = "Error al verificar los archivos: " + ex.Message }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult DescargarArchivos(string matricula)
        {
            try
            {
                var segAdmin = LSegAdmin.FirstOrDefault(x => x.Matricula == matricula);
                if (segAdmin == null)
                {
                    LSegAdmin = db.GetSeguimientoAdministrativos(0);
                    segAdmin = LSegAdmin.FirstOrDefault(x => x.Matricula == matricula);
                }

                if (segAdmin == null)
                    return HttpNotFound("No se encontró información del alumno.");

                string generacionFolder = string.IsNullOrWhiteSpace(segAdmin.Año) ? "SinGeneracion" : segAdmin.Año.Replace(" ", "_");
                string carreraFolder = string.IsNullOrWhiteSpace(segAdmin.Nombre) ? "SinCarrera" : segAdmin.Nombre.Replace(" ", "_");
                string gradoFolder = string.IsNullOrWhiteSpace(segAdmin.Grado) ? "SinGrado" : segAdmin.Grado.Replace(" ", "_");

                string rutaCarpetaAlumno = Server.MapPath($"~/Media/DocumentosAlumnos/{generacionFolder}/{carreraFolder}/{gradoFolder}/{segAdmin.Matricula}");

                if (!Directory.Exists(rutaCarpetaAlumno))
                    return HttpNotFound("No se encontraron documentos para este alumno.");

                var archivos = Directory.GetFiles(rutaCarpetaAlumno);

                if (archivos.Length == 0)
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
                    string nombreZip = $"Documentos_{matricula}_{DateTime.Now:yyyyMMdd_HHmmss}.zip";
                    byte[] zipBytes = memoryStream.ToArray();

                    return File(zipBytes, "application/zip", nombreZip);
                }
                catch (Exception)
                {
                    memoryStream?.Dispose();
                    throw;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en DescargarArchivos: {ex.Message}");
                return HttpNotFound("Error al generar el archivo ZIP: " + ex.Message);
            }
        }

        public ActionResult DescargarDocumento(string matricula, string tipo)
        {
            try
            {
                var segAdmin = LSegAdmin.FirstOrDefault(x => x.Matricula == matricula);
                if (segAdmin == null)
                {
                    LSegAdmin = db.GetSeguimientoAdministrativos(0);
                    segAdmin = LSegAdmin.FirstOrDefault(x => x.Matricula == matricula);
                }

                if (segAdmin == null)
                    return HttpNotFound("No se encontró información del alumno.");

                string nombreArchivo = GetNombreArchivo(segAdmin, tipo);
                if (string.IsNullOrEmpty(nombreArchivo))
                    return HttpNotFound("No se encontró el archivo solicitado.");

                string generacionFolder = string.IsNullOrWhiteSpace(segAdmin.Año) ? "SinGeneracion" : segAdmin.Año.Replace(" ", "_");
                string carreraFolder = string.IsNullOrWhiteSpace(segAdmin.Nombre) ? "SinCarrera" : segAdmin.Nombre.Replace(" ", "_");
                string gradoFolder = string.IsNullOrWhiteSpace(segAdmin.Grado) ? "SinGrado" : segAdmin.Grado.Replace(" ", "_");

                string rutaRelativa = $"~/Media/DocumentosAlumnos/{generacionFolder}/{carreraFolder}/{gradoFolder}/{segAdmin.Matricula}/{nombreArchivo}";
                string rutaFisica = Server.MapPath(rutaRelativa);

                if (!System.IO.File.Exists(rutaFisica))
                    return HttpNotFound("El archivo no existe en el servidor.");

                return File(rutaFisica, "application/pdf", nombreArchivo);
            }
            catch (Exception)
            {
                return HttpNotFound("Error al descargar el documento.");
            }
        }

        private string GetNombreArchivo(SeguimientoAdministrativo segAdmin, string tipo)
        {
            switch (tipo.ToLower())
            {
                case "cv": return segAdmin.cv_nombreArchivo;
                case "cvig": return segAdmin.cvIG_nombreArchivo;
                case "sf": return segAdmin.sf_nombreArchivo;
                case "cpa": return segAdmin.cpa_nombreArchivo;
                case "caa": return segAdmin.caa_nombreArchivo;
                case "re": return segAdmin.re_nombreArchivo;
                case "dic": return segAdmin.dic_nombreArchivo;
                case "prot": return segAdmin.prot_nombreArchivo;
                case "rp": return segAdmin.rp_nombreArchivo;
                case "cta": return segAdmin.cta_nombreArchivo;
                default: return null;
            }
        }

        private DateTime GetFechaDocumento(SeguimientoAdministrativo segAdmin, string tipo)
        {
            switch (tipo.ToLower())
            {
                case "cv": return segAdmin.cv_fecha;
                case "cvig": return segAdmin.cvIG_fecha;
                case "sf": return segAdmin.sf_fecha;
                case "cpa": return segAdmin.cpa_fecha;
                case "caa": return segAdmin.caa_fecha;
                case "re": return segAdmin.re_fecha;
                case "dic": return segAdmin.dic_fecha;
                case "prot": return segAdmin.prot_fecha;
                case "rp": return segAdmin.rp_fecha;
                case "cta": return segAdmin.cta_fecha;
                default: return DateTime.MinValue;
            }
        }

        public ActionResult Details(int id)
        {
            return View();
        }

        public ActionResult Create()
        {
            return View();
        }

        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Edit(int id)
        {
            return View();
        }

        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        public ActionResult Delete(int IdSeguimientoAdministrativo, string matricula)
        {
            int res = db.SetSeguimientoAdministrativo(IdSeguimientoAdministrativo, matricula, "", 3);
            if (res > 0)
                LSegAdmin = db.GetSeguimientoAdministrativos(0);
            return View("Index", LSegAdmin);
        }

        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        [HttpPost]
        public JsonResult EliminarSeguimientoYCPA(int idSeguimientoAdministrativo, string matricula)
        {
            try
            {
                // Eliminar Seguimiento Administrativo
                int resSeg = db.SetSeguimientoAdministrativo(idSeguimientoAdministrativo, matricula, "", 3);
                bool eliminadoSeg = resSeg > 0;

                // Eliminar CPA por matrícula
                int idCPA = db.GetIdCPA_Mat(matricula);
                bool eliminadoCPA = false;
                if (idCPA > 0)
                {
                    eliminadoCPA = db.DeleteCPA(idCPA);
                }

                // Actualizar lista local si se eliminó
                if (eliminadoSeg)
                    LSegAdmin = db.GetSeguimientoAdministrativos(0);

                return Json(new
                {
                    success = eliminadoSeg,
                    eliminadoCPA = eliminadoCPA,
                    message = eliminadoSeg ? "El registro y la carta de presentación fueron eliminados correctamente." : "No se pudo eliminar el registro."
                });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error interno: " + ex.Message });
            }
        }
    }
}