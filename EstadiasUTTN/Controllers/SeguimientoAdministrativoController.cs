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
    [CustomAuthorize(Users = "4")]
    public class SeguimientoAdministrativoController : Controller
    {
        DBConnection db = new DBConnection();
        List<SeguimientoAdministrativo> LSegAdmin = new List<SeguimientoAdministrativo>();
        int idarea = (int)System.Web.HttpContext.Current.Session["Area"];

        // Listas para dropdowns
        List<Grupo> grupos;
        List<Carrera> carreras;
        List<Area> areas;
        List<Turno> turnos;
        List<Grado> grados;

        public SeguimientoAdministrativoController()
        {
            LSegAdmin = db.GetSeguimientoAdministrativos(idarea);

            // Inicializar listas para filtros
            grupos = db.GetGrupos();
            carreras = db.GetCarrera();
            areas = db.GetAreas();
            turnos = db.GetTurnos();
            grados = db.GetGrados();
        }

        // GET: SeguimientoAdministrativo
        public ActionResult Index()
        {
            // Pasar datos para los filtros
            ViewBag.Grupos = grupos;
            ViewBag.Carreras = carreras;
            ViewBag.Areas = areas;
            ViewBag.Turnos = turnos;
            ViewBag.Grados = grados;
            ViewBag.UsuarioArea = idarea; // Para determinar si bloquear el filtro de carrera

            return View(LSegAdmin);
        }

        // Método para aplicar filtros CORREGIDO FINAL
        [HttpPost]
        public ActionResult FiltrarSeguimiento(int? idCarrera = null, int? idArea = null, int? idTurno = null, int? idGrado = null, int? idGrupo = null, string busqueda = "")
        {
            // 🔥 AGREGAR DEBUG PARA DEPURACIÓN
            System.Diagnostics.Debug.WriteLine($"=== FILTRAR SEGUIMIENTO ===");
            System.Diagnostics.Debug.WriteLine($"idCarrera: {idCarrera}");
            System.Diagnostics.Debug.WriteLine($"idArea: {idArea}");
            System.Diagnostics.Debug.WriteLine($"idGrupo: {idGrupo}");
            System.Diagnostics.Debug.WriteLine($"busqueda: {busqueda}");
            System.Diagnostics.Debug.WriteLine($"idarea usuario: {idarea}");

            // 🔥 CORRECCIÓN CRÍTICA: Solo forzar carrera si NO se especificó otra carrera
            if (idarea > 0 && (!idCarrera.HasValue || idCarrera.Value == 0))
            {
                idCarrera = idarea;
                System.Diagnostics.Debug.WriteLine($"Forzando carrera del usuario: {idCarrera}");
            }

            // 🔥 SOLUCIÓN DEFINITIVA: Usar el stored procedure directamente con los parámetros correctos
            List<VincSegAdmin> vincSegAdminsFiltrados = db.GetVincSegAdmins(1, idCarrera, idArea, idTurno, idGrado, idGrupo);

            System.Diagnostics.Debug.WriteLine($"Registros después del filtro SQL: {vincSegAdminsFiltrados.Count}");

            // 🔥 APLICAR FILTRO ADICIONAL POR GRUPO SI ES NECESARIO (verificación extra)
            if (idGrupo.HasValue && idGrupo.Value > 0)
            {
                System.Diagnostics.Debug.WriteLine($"Aplicando filtro adicional por grupo: {idGrupo.Value}");
                vincSegAdminsFiltrados = vincSegAdminsFiltrados.Where(v => v.IdGrupo == idGrupo.Value).ToList();
                System.Diagnostics.Debug.WriteLine($"Registros después del filtro adicional por grupo: {vincSegAdminsFiltrados.Count}");

                // 🔥 DEBUG: Mostrar qué grupos están en los datos
                var gruposEncontrados = vincSegAdminsFiltrados.Select(v => $"IdGrupo: {v.IdGrupo}, Grupo: {v.Grupo}").Distinct().ToList();
                System.Diagnostics.Debug.WriteLine($"Grupos encontrados en los datos filtrados: [{string.Join(", ", gruposEncontrados)}]");
            }

            // 🔥 APLICAR FILTRO ADICIONAL POR ESPECIALIDAD SI ES NECESARIO (verificación extra)
            if (idArea.HasValue && idArea.Value > 0)
            {
                System.Diagnostics.Debug.WriteLine($"Aplicando filtro adicional por especialidad: {idArea.Value}");
                vincSegAdminsFiltrados = vincSegAdminsFiltrados.Where(v => v.IdArea == idArea.Value).ToList();
                System.Diagnostics.Debug.WriteLine($"Registros después del filtro adicional por especialidad: {vincSegAdminsFiltrados.Count}");

                // 🔥 DEBUG: Mostrar qué especialidades están en los datos
                var especialidadesEncontradas = vincSegAdminsFiltrados.Select(v => $"IdArea: {v.IdArea}, Area: {v.Area}").Distinct().ToList();
                System.Diagnostics.Debug.WriteLine($"Especialidades encontradas en los datos filtrados: [{string.Join(", ", especialidadesEncontradas)}]");
            }

            // 🔥 OBTENER MATRÍCULAS ÚNICAS
            var matriculasUnicas = vincSegAdminsFiltrados
                .Select(v => v.Username)
                .Distinct()
                .ToList();

            System.Diagnostics.Debug.WriteLine($"Matrículas únicas: {matriculasUnicas.Count}");
            System.Diagnostics.Debug.WriteLine($"Matrículas: [{string.Join(", ", matriculasUnicas)}]");

            // Convertir a SeguimientoAdministrativo y aplicar filtro de búsqueda si existe
            List<SeguimientoAdministrativo> segAdminFiltrados = new List<SeguimientoAdministrativo>();

            foreach (var matricula in matriculasUnicas)
            {
                // Buscar en la lista original por matrícula
                var segAdmin = LSegAdmin.FirstOrDefault(s => s.Username == matricula);
                if (segAdmin != null)
                {
                    // Aplicar filtro de búsqueda si existe (con comparación insensible a mayúsculas/minúsculas)
                    if (string.IsNullOrEmpty(busqueda) ||
                        segAdmin.Username.ToLower().Contains(busqueda.ToLower()) ||
                        segAdmin.NombreAlumno.ToLower().Contains(busqueda.ToLower()) ||
                        segAdmin.Paterno.ToLower().Contains(busqueda.ToLower()) ||
                        segAdmin.Materno.ToLower().Contains(busqueda.ToLower()))
                    {
                        segAdminFiltrados.Add(segAdmin);
                    }
                }
            }

            System.Diagnostics.Debug.WriteLine($"Resultado final: {segAdminFiltrados.Count} alumnos");

            // Pasar datos para los filtros
            ViewBag.Grupos = grupos;
            ViewBag.Carreras = carreras;
            ViewBag.Areas = areas;
            ViewBag.Turnos = turnos;
            ViewBag.Grados = grados;
            ViewBag.UsuarioArea = idarea;

            // Mantener valores seleccionados
            ViewBag.SelectedCarrera = idCarrera;
            ViewBag.SelectedArea = idArea;
            ViewBag.SelectedTurno = idTurno;
            ViewBag.SelectedGrado = idGrado;
            ViewBag.SelectedGrupo = idGrupo;
            ViewBag.SearchText = busqueda;

            return View("Index", segAdminFiltrados);
        }


        [HttpPost]
        public ActionResult Index(int IdSeguimientoAdministrativo, string matricula, string campo)
        {
            int res = db.SetSeguimientoAdministrativo(IdSeguimientoAdministrativo, matricula, campo, 1);
            if (res > 0)
                LSegAdmin = db.GetSeguimientoAdministrativos(idarea);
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
                LSegAdmin = db.GetSeguimientoAdministrativos(idarea);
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
                LSegAdmin = db.GetSeguimientoAdministrativos(idarea);
                segAdmin = LSegAdmin.FirstOrDefault(x => x.Matricula == matricula);
            }
            var jsonSerializer = new System.Web.Script.Serialization.JavaScriptSerializer();
            string json = jsonSerializer.Serialize(segAdmin);
            return json;
        }

        // NUEVOS MÉTODOS PARA MANEJAR PDFs Y ACEPTAR/RECHAZAR
        public ActionResult VerDocumento(string matricula, string tipo)
        {
            try
            {
                var segAdmin = LSegAdmin.FirstOrDefault(x => x.Matricula == matricula);
                if (segAdmin == null)
                {
                    // Recargar lista si no se encuentra
                    LSegAdmin = db.GetSeguimientoAdministrativos(idarea);
                    segAdmin = LSegAdmin.FirstOrDefault(x => x.Matricula == matricula);
                }

                if (segAdmin == null)
                    return HttpNotFound("No se encontró información del alumno.");

                string nombreArchivo = GetNombreArchivo(segAdmin, tipo);
                if (string.IsNullOrEmpty(nombreArchivo))
                    return HttpNotFound("No se encontró el archivo solicitado.");

                // Reconstruir la ruta relativa igual que en el controlador de alumno
                string generacionFolder = string.IsNullOrWhiteSpace(segAdmin.Año) ? "SinGeneracion" : segAdmin.Año.Replace(" ", "_");
                string carreraFolder = string.IsNullOrWhiteSpace(segAdmin.Nombre) ? "SinCarrera" : segAdmin.Nombre.Replace(" ", "_");
                string gradoFolder = string.IsNullOrWhiteSpace(segAdmin.Grado) ? "SinGrado" : segAdmin.Grado.Replace(" ", "_");

                string rutaRelativa = $"~/Media/DocumentosAlumnos/{generacionFolder}/{carreraFolder}/{gradoFolder}/{segAdmin.Matricula}/{nombreArchivo}";
                string rutaFisica = Server.MapPath(rutaRelativa);

                if (!System.IO.File.Exists(rutaFisica))
                    return HttpNotFound("El archivo no existe en el servidor.");

                return File(rutaFisica, "application/pdf");
            }
            catch (Exception ex)
            {
                return HttpNotFound("Error al cargar el documento.");
            }
        }

        // 🔥 MÉTODO CORREGIDO PARA ESPECIALIDADES
        [HttpGet]
        public JsonResult GetEspecialidadesByCarrera(int? idCarrera)
        {
            List<Area> especialidades = new List<Area>();

            if (idCarrera.HasValue)
            {
                // Obtener registros filtrados por carrera
                var vincSegAdmins = db.GetVincSegAdmins(1, idCarrera, null, null, null, null);

                System.Diagnostics.Debug.WriteLine($"=== DEBUG ESPECIALIDADES ===");
                System.Diagnostics.Debug.WriteLine($"Carrera solicitada: {idCarrera}");
                System.Diagnostics.Debug.WriteLine($"Registros retornados: {vincSegAdmins.Count}");

                // Filtrar y obtener especialidades únicas para esa carrera específica
                var especialidadesIds = vincSegAdmins
                    .Where(v => v.IdCarrera == idCarrera) // Asegurar que sean de la carrera correcta
                    .Select(v => v.IdArea) // IdArea es la especialidad
                    .Distinct()
                    .ToList();

                System.Diagnostics.Debug.WriteLine($"Especialidades encontradas: [{string.Join(", ", especialidadesIds)}]");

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

            System.Diagnostics.Debug.WriteLine($"Resultado final: {result.Count} especialidades");
            return Json(result, JsonRequestBehavior.AllowGet);
        }

        // 🔥 MÉTODO CORREGIDO PARA GRUPOS
        [HttpGet]
        public JsonResult GetGruposByCarreraAndEspecialidad(int? idCarrera, int? idEspecialidad, int? idGrado = null, int? idTurno = null)
        {
            List<Grupo> gruposDisponibles = new List<Grupo>();

            if (idCarrera.HasValue || idEspecialidad.HasValue || idGrado.HasValue || idTurno.HasValue)
            {
                // Obtener datos filtrados
                var vincSegAdmins = db.GetVincSegAdmins(1, idCarrera, idEspecialidad, idTurno, idGrado, null);

                // Filtrar grupos que coincidan con los criterios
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

        // 🔥 MÉTODO CORREGIDO PARA GRADOS
        [HttpGet]
        public JsonResult GetGradosByCarreraAndEspecialidad(int? idCarrera, int? idEspecialidad, int? idGrupo = null, int? idTurno = null)
        {
            List<Grado> gradosDisponibles = new List<Grado>();

            if (idCarrera.HasValue || idEspecialidad.HasValue || idGrupo.HasValue || idTurno.HasValue)
            {
                // Obtener datos filtrados
                var vincSegAdmins = db.GetVincSegAdmins(1, idCarrera, idEspecialidad, idTurno, null, idGrupo);

                // Filtrar grados que coincidan con los criterios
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

        // 🔥 MÉTODO CORREGIDO PARA TURNOS
        [HttpGet]
        public JsonResult GetTurnosByCarreraAndEspecialidad(int? idCarrera, int? idEspecialidad, int? idGrupo = null, int? idGrado = null)
        {
            List<Turno> turnosDisponibles = new List<Turno>();

            if (idCarrera.HasValue || idEspecialidad.HasValue || idGrupo.HasValue || idGrado.HasValue)
            {
                // Obtener datos filtrados
                var vincSegAdmins = db.GetVincSegAdmins(1, idCarrera, idEspecialidad, null, idGrado, idGrupo);

                // Filtrar turnos que coincidan con los criterios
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
                // Cambiar estado a ACEPTADO (op = 1)
                int res = db.SetSeguimientoAdministrativo(idSeguimientoAdministrativo, matricula, campo, 1);

                if (res > 0)
                {
                    // Actualizar lista y obtener fecha actualizada
                    LSegAdmin = db.GetSeguimientoAdministrativos(idarea);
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
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error interno del servidor" });
            }
        }

        [HttpPost]
        public ActionResult RechazarDocumento(int idSeguimientoAdministrativo, string matricula, string campo)
        {
            try
            {
                if (System.Web.HttpContext.Current.Session["Area"] == null)
                {
                    return Json(new { success = false, message = "La sesión ha expirado." });
                }
                int idarea = (int)System.Web.HttpContext.Current.Session["Area"];
                var segAdmin = LSegAdmin.FirstOrDefault(x => x.Matricula == matricula);
                if (segAdmin == null)
                {
                    LSegAdmin = db.GetSeguimientoAdministrativos(idarea);
                    segAdmin = LSegAdmin.FirstOrDefault(x => x.Matricula == matricula);
                }
                if (segAdmin == null)
                    return Json(new { success = false, message = "No se encontró información del alumno" });

                // Actualizar estado en SQL Server primero
                int res = db.SetSeguimientoAdministrativo(idSeguimientoAdministrativo, matricula, campo.ToLower(), 2);
                if (res > 0)
                {
                    // Responder inmediatamente al usuario
                    JsonResult result = Json(new { success = true });

                    // Ejecutar operaciones lentas en segundo plano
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
                    // Recargar lista si no se encuentra
                    LSegAdmin = db.GetSeguimientoAdministrativos(idarea);
                    segAdmin = LSegAdmin.FirstOrDefault(x => x.Matricula == matricula);
                }

                if (segAdmin == null)
                    return Json(new { hayArchivos = false, mensaje = "No se encontró información del alumno." }, JsonRequestBehavior.AllowGet);

                // Construir ruta de la carpeta del alumno
                string generacionFolder = string.IsNullOrWhiteSpace(segAdmin.Año) ? "SinGeneracion" : segAdmin.Año.Replace(" ", "_");
                string carreraFolder = string.IsNullOrWhiteSpace(segAdmin.Nombre) ? "SinCarrera" : segAdmin.Nombre.Replace(" ", "_");
                string gradoFolder = string.IsNullOrWhiteSpace(segAdmin.Grado) ? "SinGrado" : segAdmin.Grado.Replace(" ", "_");

                string rutaCarpetaAlumno = Server.MapPath($"~/Media/DocumentosAlumnos/{generacionFolder}/{carreraFolder}/{gradoFolder}/{segAdmin.Matricula}");

                if (!Directory.Exists(rutaCarpetaAlumno))
                    return Json(new { hayArchivos = false, mensaje = "No se encontraron documentos para este alumno." }, JsonRequestBehavior.AllowGet);

                // Obtener todos los archivos de la carpeta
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
                    // Recargar lista si no se encuentra
                    LSegAdmin = db.GetSeguimientoAdministrativos(idarea);
                    segAdmin = LSegAdmin.FirstOrDefault(x => x.Matricula == matricula);
                }

                if (segAdmin == null)
                    return HttpNotFound("No se encontró información del alumno.");

                // Construir ruta de la carpeta del alumno
                string generacionFolder = string.IsNullOrWhiteSpace(segAdmin.Año) ? "SinGeneracion" : segAdmin.Año.Replace(" ", "_");
                string carreraFolder = string.IsNullOrWhiteSpace(segAdmin.Nombre) ? "SinCarrera" : segAdmin.Nombre.Replace(" ", "_");
                string gradoFolder = string.IsNullOrWhiteSpace(segAdmin.Grado) ? "SinGrado" : segAdmin.Grado.Replace(" ", "_");

                string rutaCarpetaAlumno = Server.MapPath($"~/Media/DocumentosAlumnos/{generacionFolder}/{carreraFolder}/{gradoFolder}/{segAdmin.Matricula}");

                if (!Directory.Exists(rutaCarpetaAlumno))
                    return HttpNotFound("No se encontraron documentos para este alumno.");

                // Obtener todos los archivos de la carpeta
                var archivos = Directory.GetFiles(rutaCarpetaAlumno);

                if (archivos.Length == 0)
                    return HttpNotFound("No se encontraron documentos para este alumno.");

                // Crear archivo ZIP en memoria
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

                    // Crear una copia del array antes de que se disponga el MemoryStream
                    byte[] zipBytes = memoryStream.ToArray();

                    return File(zipBytes, "application/zip", nombreZip);
                }
                catch (Exception ex)
                {
                    // Limpiar recursos en caso de error
                    memoryStream?.Dispose();
                    throw;
                }
            }
            catch (Exception ex)
            {
                // Log del error para debugging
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
                    // Recargar lista si no se encuentra
                    LSegAdmin = db.GetSeguimientoAdministrativos(idarea);
                    segAdmin = LSegAdmin.FirstOrDefault(x => x.Matricula == matricula);
                }

                if (segAdmin == null)
                    return HttpNotFound("No se encontró información del alumno.");

                string nombreArchivo = GetNombreArchivo(segAdmin, tipo);
                if (string.IsNullOrEmpty(nombreArchivo))
                    return HttpNotFound("No se encontró el archivo solicitado.");

                // Reconstruir la ruta relativa igual que en el controlador de alumno
                string generacionFolder = string.IsNullOrWhiteSpace(segAdmin.Año) ? "SinGeneracion" : segAdmin.Año.Replace(" ", "_");
                string carreraFolder = string.IsNullOrWhiteSpace(segAdmin.Nombre) ? "SinCarrera" : segAdmin.Nombre.Replace(" ", "_");
                string gradoFolder = string.IsNullOrWhiteSpace(segAdmin.Grado) ? "SinGrado" : segAdmin.Grado.Replace(" ", "_");

                string rutaRelativa = $"~/Media/DocumentosAlumnos/{generacionFolder}/{carreraFolder}/{gradoFolder}/{segAdmin.Matricula}/{nombreArchivo}";
                string rutaFisica = Server.MapPath(rutaRelativa);

                if (!System.IO.File.Exists(rutaFisica))
                    return HttpNotFound("El archivo no existe en el servidor.");

                // Retornar el archivo con el nombre original para descarga
                return File(rutaFisica, "application/pdf", nombreArchivo);
            }
            catch (Exception ex)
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

        // GET: SeguimientoAdministrativo/Details/5
        public ActionResult Details(int id)
        {
            return View();
        }

        // GET: SeguimientoAdministrativo/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: SeguimientoAdministrativo/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: SeguimientoAdministrativo/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: SeguimientoAdministrativo/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: SeguimientoAdministrativo/Delete/5
        public ActionResult Delete(int IdSeguimientoAdministrativo, string matricula)
        {
            int res = db.SetSeguimientoAdministrativo(IdSeguimientoAdministrativo, matricula, "", 3);
            if (res > 0)
                LSegAdmin = db.GetSeguimientoAdministrativos(idarea);
            return View("Index", LSegAdmin);
        }

        // POST: SeguimientoAdministrativo/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here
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
                    LSegAdmin = db.GetSeguimientoAdministrativos(idarea);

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