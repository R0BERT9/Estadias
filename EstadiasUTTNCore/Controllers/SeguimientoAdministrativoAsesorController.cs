using EstadiasUTTNCore.Models;
using EstadiasUTTNCore.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using System.IO.Compression;

namespace EstadiasUTTNCore.Controllers
{
    [CustomAuthorize(Users = "0")]
    public class SeguimientoAdministrativoAsesorController : Controller
    {
        private readonly DBConnection db;
        List<SeguimientoAdministrativo> LSeguimientoAsesor = new List<SeguimientoAdministrativo>();
        private readonly IHttpContextAccessor _httpContextAccessor;
        private int idarea => _httpContextAccessor.HttpContext.Session.GetInt32("Area") ?? 0;
        // Listas para dropdowns
        List<Grupo> grupos;
        List<Carrera> carreras;
        List<Area> areas;
        List<Turno> turnos;
        List<Grado> grados;

        private readonly MongoDBConnection _mongo;
        private readonly IWebHostEnvironment _env;

        public SeguimientoAdministrativoAsesorController(
            IHttpContextAccessor httpContextAccessor,
            MongoDBConnection mongo,
            IWebHostEnvironment env)
        {
            _httpContextAccessor = httpContextAccessor;
            _mongo = mongo;
            _env = env;

            var usuario = _httpContextAccessor.HttpContext.Session.GetString("Usuario");
        }

        // Método para obtener seguimiento administrativo solo para los alumnos del asesor
        private List<SeguimientoAdministrativo> GetSeguimientoAdministrativoAsesor()
        {
            var usuarioJson = _httpContextAccessor.HttpContext.Session.GetString("Usuario");
            var usuario = string.IsNullOrEmpty(usuarioJson) ? null :
                System.Text.Json.JsonSerializer.Deserialize<Usuario>(usuarioJson);
            if (usuario == null) return new List<SeguimientoAdministrativo>();

            // Obtener alumnos del asesor
            var alumnosAsesor = db.GetCPAAsesor(usuario.IdArea, usuario.Username, usuario.Username, usuario.IdPerfil);
            var matriculasAsesor = alumnosAsesor.Select(a => a.IdUsuario).ToList();

            // Obtener seguimiento administrativo completo y filtrar por matrículas del asesor
            var seguimientoCompleto = db.GetSeguimientoAdministrativos(idarea);
            return seguimientoCompleto.Where(s => matriculasAsesor.Contains(s.Username)).ToList();
        }

        // GET: SeguimientoAdministrativoAsesor
        public ActionResult Index()
        {
            // Pasar datos para los filtros
            ViewBag.Grupos = grupos;
            ViewBag.Carreras = carreras;
            ViewBag.Areas = areas;
            ViewBag.Turnos = turnos;
            ViewBag.Grados = grados;
            ViewBag.UsuarioArea = idarea; // Para bloquear el filtro de carrera por la carrera del asesor

            return View(LSeguimientoAsesor);
        }

        // Método para aplicar filtros (similar al controlador principal pero filtrado por asesor)
        [HttpPost]
        public ActionResult FiltrarSeguimiento(int? idCarrera = null, int? idArea = null, int? idTurno = null, int? idGrado = null, int? idGrupo = null, string busqueda = "")
        {
            var usuarioJson = _httpContextAccessor.HttpContext.Session.GetString("Usuario");
            var usuario = string.IsNullOrEmpty(usuarioJson) ? null :
                System.Text.Json.JsonSerializer.Deserialize<Usuario>(usuarioJson);

            // 🔒 FORZAR LA CARRERA DEL ASESOR
            idCarrera = usuario.IdArea;

            // Obtener alumnos del asesor usando VincSegAdmins con filtros
            List<VincSegAdmin> vincSegAdminsFiltrados = db.GetVincSegAdmins(1, idCarrera, idArea, idTurno, idGrado, idGrupo);

            // Aplicar filtros adicionales
            if (idGrupo.HasValue && idGrupo.Value > 0)
            {
                vincSegAdminsFiltrados = vincSegAdminsFiltrados.Where(v => v.IdGrupo == idGrupo.Value).ToList();
            }

            if (idArea.HasValue && idArea.Value > 0)
            {
                vincSegAdminsFiltrados = vincSegAdminsFiltrados.Where(v => v.IdArea == idArea.Value).ToList();
            }

            // Obtener matrículas del asesor
            var alumnosAsesor = db.GetCPAAsesor(usuario.IdArea, usuario.Username, usuario.Username, usuario.IdPerfil);
            var matriculasAsesor = alumnosAsesor.Select(a => a.IdUsuario).ToList();

            // Filtrar por matrículas del asesor
            var matriculasFiltradasAsesor = vincSegAdminsFiltrados
                .Select(v => v.Username)
                .Distinct()
                .Where(m => matriculasAsesor.Contains(m))
                .ToList();

            // Convertir a SeguimientoAdministrativo y aplicar filtro de búsqueda
            List<SeguimientoAdministrativo> segAdminFiltrados = new List<SeguimientoAdministrativo>();

            foreach (var matricula in matriculasFiltradasAsesor)
            {
                var segAdmin = LSeguimientoAsesor.FirstOrDefault(s => s.Username == matricula);
                if (segAdmin != null)
                {
                    // Aplicar filtro de búsqueda si existe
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

        // Ver documento
        public ActionResult VerDocumento(string matricula, string tipo)
        {
            try
            {
                // Verificar que el alumno pertenece al asesor
                var usuarioJson = _httpContextAccessor.HttpContext.Session.GetString("Usuario");
                var usuario = string.IsNullOrEmpty(usuarioJson) ? null :
                    System.Text.Json.JsonSerializer.Deserialize<Usuario>(usuarioJson);
                var alumnosAsesor = db.GetCPAAsesor(usuario.IdArea, usuario.Username, usuario.Username, usuario.IdPerfil);
                if (!alumnosAsesor.Any(a => a.IdUsuario == matricula))
                    return NotFound("No tienes permisos para ver este documento.");

                var segAdmin = LSeguimientoAsesor.FirstOrDefault(x => x.Matricula == matricula);
                if (segAdmin == null)
                {
                    LSeguimientoAsesor = GetSeguimientoAdministrativoAsesor();
                    segAdmin = LSeguimientoAsesor.FirstOrDefault(x => x.Matricula == matricula);
                }

                if (segAdmin == null)
                    return NotFound("No se encontró información del alumno.");

                string nombreArchivo = GetNombreArchivo(segAdmin, tipo);
                if (string.IsNullOrEmpty(nombreArchivo))
                    return NotFound("No se encontró el archivo solicitado.");

                // Construir ruta del archivo
                string generacionFolder = string.IsNullOrWhiteSpace(segAdmin.Año) ? "SinGeneracion" : segAdmin.Año.Replace(" ", "_");
                string carreraFolder = string.IsNullOrWhiteSpace(segAdmin.Nombre) ? "SinCarrera" : segAdmin.Nombre.Replace(" ", "_");
                string gradoFolder = string.IsNullOrWhiteSpace(segAdmin.Grado) ? "SinGrado" : segAdmin.Grado.Replace(" ", "_");

                string rutaRelativa = $"~/Media/DocumentosAlumnos/{generacionFolder}/{carreraFolder}/{gradoFolder}/{segAdmin.Matricula}/{nombreArchivo}";
                string rutaFisica = Path.Combine(
    _env.WebRootPath,
    "Media",
    "DocumentosAlumnos",
    generacionFolder,
    carreraFolder,
    gradoFolder,
    segAdmin.Matricula,
    nombreArchivo
);

                if (!System.IO.File.Exists(rutaFisica))
                    return NotFound("El archivo no existe en el servidor.");

                return File(rutaFisica, "application/pdf", nombreArchivo);
            }
            catch (Exception ex)
            {
                return NotFound("Error al cargar el documento.");
            }
        }

        // 🔥 MÉTODO PARA ESPECIALIDADES (FILTRADO POR CARRERA DEL ASESOR)
        [HttpGet]
        public JsonResult GetEspecialidadesByCarrera(int? idCarrera)
        {
            var usuarioJson = _httpContextAccessor.HttpContext.Session.GetString("Usuario");
            var usuario = string.IsNullOrEmpty(usuarioJson) ? null :
                System.Text.Json.JsonSerializer.Deserialize<Usuario>(usuarioJson);

            // 🔒 FORZAR LA CARRERA DEL ASESOR
            idCarrera = usuario.IdArea;

            List<Area> especialidades = new List<Area>();

            if (idCarrera.HasValue)
            {
                var vincSegAdmins = db.GetVincSegAdmins(1, idCarrera, null, null, null, null);

                // Obtener alumnos del asesor para filtrar aún más
                var alumnosAsesor = db.GetCPAAsesor(usuario.IdArea, usuario.Username, usuario.Username, usuario.IdPerfil);
                var matriculasAsesor = alumnosAsesor.Select(a => a.IdUsuario).ToList();

                var especialidadesIds = vincSegAdmins
                    .Where(v => v.IdCarrera == idCarrera && matriculasAsesor.Contains(v.Username))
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

            return Json(result);
        }

        // 🔥 MÉTODO PARA GRUPOS (FILTRADO POR ASESOR)
        [HttpGet]
        public JsonResult GetGruposByCarreraAndEspecialidad(int? idCarrera, int? idEspecialidad, int? idGrado = null, int? idTurno = null)
        {
            var usuarioJson = _httpContextAccessor.HttpContext.Session.GetString("Usuario");
            var usuario = string.IsNullOrEmpty(usuarioJson) ? null :
                System.Text.Json.JsonSerializer.Deserialize<Usuario>(usuarioJson);

            // 🔒 FORZAR LA CARRERA DEL ASESOR
            idCarrera = usuario.IdArea;

            List<Grupo> gruposDisponibles = new List<Grupo>();

            if (idCarrera.HasValue || idEspecialidad.HasValue || idGrado.HasValue || idTurno.HasValue)
            {
                var vincSegAdmins = db.GetVincSegAdmins(1, idCarrera, idEspecialidad, idTurno, idGrado, null);

                // Filtrar por alumnos del asesor
                var alumnosAsesor = db.GetCPAAsesor(usuario.IdArea, usuario.Username, usuario.Username, usuario.IdPerfil);
                var matriculasAsesor = alumnosAsesor.Select(a => a.IdUsuario).ToList();

                var gruposIds = vincSegAdmins
                    .Where(v => (!idCarrera.HasValue || v.IdCarrera == idCarrera) &&
                               (!idEspecialidad.HasValue || v.IdArea == idEspecialidad) &&
                               (!idGrado.HasValue || v.IdGrado == idGrado) &&
                               (!idTurno.HasValue || v.IdTurno == idTurno) &&
                               matriculasAsesor.Contains(v.Username))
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

            return Json(result);
        }

        // 🔥 ACEPTAR DOCUMENTO (NUEVO PARA ASESOR)
        [HttpPost]
        public ActionResult AceptarDocumento(int idSeguimientoAdministrativo, string matricula, string campo)
        {
            try
            {
                // Verificar que el alumno pertenece al asesor
                var usuarioJson = _httpContextAccessor.HttpContext.Session.GetString("Usuario");
                var usuario = string.IsNullOrEmpty(usuarioJson) ? null :
                    System.Text.Json.JsonSerializer.Deserialize<Usuario>(usuarioJson);
                var alumnosAsesor = db.GetCPAAsesor(usuario.IdArea, usuario.Username, usuario.Username, usuario.IdPerfil);
                if (!alumnosAsesor.Any(a => a.IdUsuario == matricula))
                    return Json(new { success = false, message = "No tienes permisos para modificar este documento." });

                // Cambiar estado a ACEPTADO (op = 1)
                int res = db.SetSeguimientoAdministrativo(idSeguimientoAdministrativo, matricula, campo, 1);

                if (res > 0)
                {
                    // Actualizar lista y obtener fecha actualizada
                    LSeguimientoAsesor = GetSeguimientoAdministrativoAsesor();
                    var segAdmin = LSeguimientoAsesor.FirstOrDefault(x => x.Matricula == matricula);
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

        // 🔥 RECHAZAR DOCUMENTO (NUEVO PARA ASESOR)
        [HttpPost]
        public ActionResult RechazarDocumento(int idSeguimientoAdministrativo, string matricula, string campo)
        {
            try
            {
                // Verificar que el alumno pertenece al asesor
                var usuarioJson = _httpContextAccessor.HttpContext.Session.GetString("Usuario");
                var usuario = string.IsNullOrEmpty(usuarioJson) ? null :
                    System.Text.Json.JsonSerializer.Deserialize<Usuario>(usuarioJson);
                var alumnosAsesor = db.GetCPAAsesor(usuario.IdArea, usuario.Username, usuario.Username, usuario.IdPerfil);
                if (!alumnosAsesor.Any(a => a.IdUsuario == matricula))
                    return Json(new { success = false, message = "No tienes permisos para modificar este documento." });

                var segAdmin = LSeguimientoAsesor.FirstOrDefault(x => x.Matricula == matricula);
                if (segAdmin == null)
                {
                    LSeguimientoAsesor = GetSeguimientoAdministrativoAsesor();
                    segAdmin = LSeguimientoAsesor.FirstOrDefault(x => x.Matricula == matricula);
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
                                string ruta = Path.Combine(_env.WebRootPath, rutaRelativa.Replace("~/", ""));
                                if (System.IO.File.Exists(ruta))
                                {
                                    System.IO.File.Delete(ruta);
                                }
                                db.SetNombreArchivo(segAdmin.Id_SegimientoAdmin, matricula, campo.ToLower(), null);
                            }
                            _mongo.EliminarDocumentoAlumno(matricula, campo);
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

        // Verificar archivos
        [HttpGet]
        public JsonResult VerificarArchivos(string matricula)
        {
            try
            {
                // Verificar permisos
                var usuarioJson = _httpContextAccessor.HttpContext.Session.GetString("Usuario");
                var usuario = string.IsNullOrEmpty(usuarioJson) ? null :
                    System.Text.Json.JsonSerializer.Deserialize<Usuario>(usuarioJson);
                var alumnosAsesor = db.GetCPAAsesor(usuario.IdArea, usuario.Username, usuario.Username, usuario.IdPerfil);
                if (!alumnosAsesor.Any(a => a.IdUsuario == matricula))
                    return Json(new { hayArchivos = false, mensaje = "No tienes permisos para ver estos archivos." });
                var segAdmin = LSeguimientoAsesor.FirstOrDefault(x => x.Matricula == matricula);
                if (segAdmin == null)
                {
                    LSeguimientoAsesor = GetSeguimientoAdministrativoAsesor();
                    segAdmin = LSeguimientoAsesor.FirstOrDefault(x => x.Matricula == matricula);
                }

                if (segAdmin == null)
                    return Json(new { hayArchivos = false, mensaje = "No se encontró información del alumno." });

                string generacionFolder = string.IsNullOrWhiteSpace(segAdmin.Año) ? "SinGeneracion" : segAdmin.Año.Replace(" ", "_");
                string carreraFolder = string.IsNullOrWhiteSpace(segAdmin.Nombre) ? "SinCarrera" : segAdmin.Nombre.Replace(" ", "_");
                string gradoFolder = string.IsNullOrWhiteSpace(segAdmin.Grado) ? "SinGrado" : segAdmin.Grado.Replace(" ", "_");

                string rutaCarpetaAlumno = Path.Combine(
                    _env.WebRootPath,
                    "Media",
                    "DocumentosAlumnos",
                    generacionFolder,
                    carreraFolder,
                    gradoFolder,
                    segAdmin.Matricula
                );
                if (!Directory.Exists(rutaCarpetaAlumno))
                    return Json(new { hayArchivos = false, mensaje = "No se encontraron documentos para este alumno." });

                var archivos = Directory.GetFiles(rutaCarpetaAlumno);

                if (archivos.Length == 0)
                    return Json(new { hayArchivos = false, mensaje = "Este alumno no tiene documentos disponibles para descargar." });

                return Json(new { hayArchivos = true, cantidad = archivos.Length });
            }
            catch (Exception ex)
            {
                return Json(new { hayArchivos = false, mensaje = "Error al verificar los archivos: " + ex.Message });
            }
        }

        // Descargar archivos
        public ActionResult DescargarArchivos(string matricula)
        {
            try
            {
                // Verificar permisos
                var usuarioJson = _httpContextAccessor.HttpContext.Session.GetString("Usuario");
                var usuario = string.IsNullOrEmpty(usuarioJson) ? null :
                    System.Text.Json.JsonSerializer.Deserialize<Usuario>(usuarioJson); var alumnosAsesor = db.GetCPAAsesor(usuario.IdArea, usuario.Username, usuario.Username, usuario.IdPerfil);
                if (!alumnosAsesor.Any(a => a.IdUsuario == matricula))
                    return NotFound("No tienes permisos para descargar estos archivos.");

                var segAdmin = LSeguimientoAsesor.FirstOrDefault(x => x.Matricula == matricula);
                if (segAdmin == null)
                {
                    LSeguimientoAsesor = GetSeguimientoAdministrativoAsesor();
                    segAdmin = LSeguimientoAsesor.FirstOrDefault(x => x.Matricula == matricula);
                }

                if (segAdmin == null)
                    return NotFound("No se encontró información del alumno.");

                string generacionFolder = string.IsNullOrWhiteSpace(segAdmin.Año) ? "SinGeneracion" : segAdmin.Año.Replace(" ", "_");
                string carreraFolder = string.IsNullOrWhiteSpace(segAdmin.Nombre) ? "SinCarrera" : segAdmin.Nombre.Replace(" ", "_");
                string gradoFolder = string.IsNullOrWhiteSpace(segAdmin.Grado) ? "SinGrado" : segAdmin.Grado.Replace(" ", "_");

                string rutaCarpetaAlumno = Path.Combine(
                    _env.WebRootPath,
                    "Media",
                    "DocumentosAlumnos",
                    generacionFolder,
                    carreraFolder,
                    gradoFolder,
                    segAdmin.Matricula
                );
                if (!Directory.Exists(rutaCarpetaAlumno))
                    return NotFound("No se encontraron documentos para este alumno.");

                var archivos = Directory.GetFiles(rutaCarpetaAlumno)
                    .Where(f => !f.EndsWith(".zip", StringComparison.OrdinalIgnoreCase))
                    .ToArray();

                if (archivos.Length == 0)
                    return NotFound("No se encontraron documentos para este alumno.");

                var memoryStream = new MemoryStream();

                try
                {
                    using (var zip = new ZipArchive(memoryStream, ZipArchiveMode.Create, true))
                    {
                        string nombreAlumno = segAdmin.NombreAlumno?.Trim().Replace(" ", "_") ?? segAdmin.Username;
                        foreach (var archivo in archivos)
                        {
                            var nombreArchivoOriginal = Path.GetFileName(archivo);
                            var nombreArchivoZip = $"{nombreAlumno}_{nombreArchivoOriginal}";
                            var entry = zip.CreateEntry(nombreArchivoZip);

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
                catch (Exception ex)
                {
                    memoryStream?.Dispose();
                    throw;
                }
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Error en DescargarArchivos: {ex.Message}");
                return NotFound("Error al generar el archivo ZIP: " + ex.Message);
            }
        }

        // Descargar documento individual
        public ActionResult DescargarDocumento(string matricula, string tipo)
        {
            try
            {
                // Verificar permisos
                var usuarioJson = _httpContextAccessor.HttpContext.Session.GetString("Usuario");
                var usuario = string.IsNullOrEmpty(usuarioJson) ? null :
                    System.Text.Json.JsonSerializer.Deserialize<Usuario>(usuarioJson); var alumnosAsesor = db.GetCPAAsesor(usuario.IdArea, usuario.Username, usuario.Username, usuario.IdPerfil);
                if (!alumnosAsesor.Any(a => a.IdUsuario == matricula))
                    return NotFound("No tienes permisos para descargar este documento.");

                var segAdmin = LSeguimientoAsesor.FirstOrDefault(x => x.Matricula == matricula);
                if (segAdmin == null)
                {
                    LSeguimientoAsesor = GetSeguimientoAdministrativoAsesor();
                    segAdmin = LSeguimientoAsesor.FirstOrDefault(x => x.Matricula == matricula);
                }

                if (segAdmin == null)
                    return NotFound("No se encontró información del alumno.");

                string nombreArchivo = GetNombreArchivo(segAdmin, tipo);
                if (string.IsNullOrEmpty(nombreArchivo))
                    return NotFound("No se encontró el archivo solicitado.");

                string generacionFolder = string.IsNullOrWhiteSpace(segAdmin.Año) ? "SinGeneracion" : segAdmin.Año.Replace(" ", "_");
                string carreraFolder = string.IsNullOrWhiteSpace(segAdmin.Nombre) ? "SinCarrera" : segAdmin.Nombre.Replace(" ", "_");
                string gradoFolder = string.IsNullOrWhiteSpace(segAdmin.Grado) ? "SinGrado" : segAdmin.Grado.Replace(" ", "_");

                string rutaFisica = Path.Combine(
                    _env.WebRootPath,
                    "Media",
                    "DocumentosAlumnos",
                    generacionFolder,
                    carreraFolder,
                    gradoFolder,
                    segAdmin.Matricula,
                    nombreArchivo
                );

                if (!System.IO.File.Exists(rutaFisica))
                    return NotFound("El archivo no existe en el servidor.");

                return File(rutaFisica, "application/pdf", nombreArchivo);
            }
            catch (Exception ex)
            {
                return NotFound("Error al descargar el documento.");
            }
        }

        // Métodos auxiliares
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
    }
}