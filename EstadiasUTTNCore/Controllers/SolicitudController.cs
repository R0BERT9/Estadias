using ClosedXML.Excel;
using EstadiasUTTNCore.Models;
using EstadiasUTTNCore.ViewModel;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using EstadiasUTTNCore.Models.GestionUsuarios;
using Rotativa.AspNetCore;
using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Compression;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EstadiasUTTNCore.Controllers
{
    // [CustomAuthorize(Users = "1,2,4,1014")]
    public class SolicitudController : Controller
    {
        private readonly DBConnection db;
        private readonly IWebHostEnvironment _env;

        public SolicitudController(DBConnection _db, IWebHostEnvironment env)
        {
            db = _db;
            _env = env;
        }

        // GET: Solicitud
        public IActionResult CrearSolicitud(Solicitud objsolicitud)
        {
            var objLista = db.getSolicitudesFiltered(null, null, null, null, null, 2);
            int idUsuarioSession = HttpContext.Session.GetInt32("IdUsuario") ?? 0;

            bool SolicitudExists = objLista.Any(s => s.IdUsuario == idUsuarioSession);
            if (SolicitudExists)
            {
                objsolicitud = objLista.Where(s => s.IdUsuario == idUsuarioSession).FirstOrDefault();
                return View("EditCurrentSolicitud", objsolicitud);
            }

            string matricula = HttpContext.Session.GetString("Mat");
            var solicitud = db.getSolicitudesFilteredWithPhones()?.FirstOrDefault(s => s.Username == matricula);
            var alumno = db.GetAlumnos()?.FirstOrDefault(a => a.Matricula == matricula);

            int? idGradoActual = null;
            if (alumno != null)
            {
                var gradosValidos = db.GetGrados();
                if (alumno.Cuatrimestre == 5)
                {
                    var grado5to = gradosValidos.FirstOrDefault(g => g.grado.Trim().ToLower().Contains("5to"));
                    if (grado5to != null) idGradoActual = grado5to.IdGrado;
                }
                else if (alumno.Cuatrimestre == 10)
                {
                    var grado10mo = gradosValidos.FirstOrDefault(g => g.grado.Trim().ToLower().Contains("10mo"));
                    if (grado10mo != null) idGradoActual = grado10mo.IdGrado;
                }
            }
            int? idGradoSolicitud = solicitud?.IdGrado;

            bool mostrarEstados = false;
            if (alumno != null && solicitud != null && idGradoActual.HasValue && idGradoSolicitud.HasValue)
            {
                mostrarEstados = (idGradoActual.Value == idGradoSolicitud.Value);
            }
            ViewBag.MostrarEstadosDocumentos = mostrarEstados;

            ViewBag.EstadoCVEspañol = mostrarEstados ? solicitud?.EstadoCVEspañol : null;
            ViewBag.EstadoCVIngles = mostrarEstados ? solicitud?.EstadoCVIngles : null;
            ViewBag.EstadoSeguroFacultativo = mostrarEstados ? solicitud?.EstadoSeguroFacultativo : null;

            ViewBag.ParquesIndustriales = db.GetParquesIndustriales();
            ViewBag.Grados = db.GetGrados();
            ViewBag.Grupos = db.GetGrupos();
            return View();
        }

        [HttpGet]
        public JsonResult GetParquesIndustriales()
        {
            try
            {
                var parques = db.GetParquesIndustriales();
                var parquesData = parques.Select(p => new
                {
                    IdParque = p.IdParque,
                    NombreParque = p.NombreParque,
                    UbicacionCompleta = p.UbicacionCompleta,
                    ParqueConUbicacion = p.ParqueConUbicacion
                }).ToList();

                return Json(parquesData);
            }
            catch (Exception ex)
            {
                return Json(new { error = ex.Message, stackTrace = ex.StackTrace });
            }
        }

        [HttpGet]
        public JsonResult TestParquesConnection()
        {
            try
            {
                var result = db.TestParquesTable();
                return Json(new { success = true, message = "Tabla existe", data = result });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, error = ex.Message });
            }
        }

        public IActionResult getAllSolicitudes()
        {
            var objLista = FiltrarSolicitudesPreEstadia(db.getSolicitudesFilteredWithPhones());
            HttpContext.Session.SetString("TableTitle", "Alumnos en Preestadías (5to y 10mo)");
            return View("getSolicitudes", objLista);
        }

        public IActionResult AssignValueIde1()
        {
            HttpContext.Session.SetInt32("ide", 1);
            HttpContext.Session.SetString("TableTitle", "Alumnos colocados");
            return RedirectToAction("getSolicitudes");
        }
        public IActionResult AssignValueIde2()
        {
            HttpContext.Session.SetInt32("ide", 2);
            HttpContext.Session.SetString("TableTitle", "Alumnos en proceso (sin empresa y con ayuda)");
            return RedirectToAction("getSolicitudes");
        }
        public IActionResult AssignValueIde3()
        {
            HttpContext.Session.SetInt32("ide", 3);
            HttpContext.Session.SetString("TableTitle", "Alumnos en proceso (sin empresa y por su cuenta)");
            return RedirectToAction("getSolicitudes");
        }

        public IActionResult getSolicitudes()
        {
            int? idn = HttpContext.Session.GetInt32("idn");
            int? ide = HttpContext.Session.GetInt32("ide");

            var objLista = db.getSolicitudesFilteredWithPhones(idn, ide);
            TempData["IdNivel"] = idn;
            TempData["IdEstado"] = ide;
            return View(objLista);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> CrearSolicitud(Solicitud objsolicitud, IFormFile cvEspañol, IFormFile cvIngles, IFormFile contancia_imss, string parquesSeleccionados)
        {
            string año = DateTime.Now.Year.ToString();
            string matricula = HttpContext.Session.GetString("Mat");
            if (string.IsNullOrEmpty(matricula))
            {
                return View("~/Views/Home/Index.cshtml");
            }

            var alumno = db.GetAlumnos()?.FirstOrDefault(a => a.Matricula == matricula);
            if (alumno != null)
            {
                var gradosValidos = db.GetGrados();
                int? idGrado = null;
                if (alumno.Cuatrimestre == 5) idGrado = gradosValidos.FirstOrDefault(g => g.grado.Contains("5to"))?.IdGrado;
                else if (alumno.Cuatrimestre == 6) idGrado = gradosValidos.FirstOrDefault(g => g.grado.Contains("6to"))?.IdGrado;
                else if (alumno.Cuatrimestre == 10) idGrado = gradosValidos.FirstOrDefault(g => g.grado.Contains("10mo"))?.IdGrado;
                else if (alumno.Cuatrimestre == 11) idGrado = gradosValidos.FirstOrDefault(g => g.grado.Contains("11vo"))?.IdGrado;
                objsolicitud.IdGrado = idGrado;
            }

            if (objsolicitud != null)
            {
                objsolicitud.IdEstado = (objsolicitud.RequiereAyuda == 1) ? 2 : 3;
            }

            string filePrefix = string.Join("_", año, matricula);
            objsolicitud.CV_español_ruta = await saveFile(cvEspañol, "cv", filePrefix + "_Español.pdf");
            objsolicitud.CV_ingles_ruta = await saveFile(cvIngles, "cvig", filePrefix + "_Ingles.pdf");
            objsolicitud.Constancia_IMSS_ruta = await saveFile(contancia_imss, "sf", filePrefix + "_Constancia_IMSS.pdf");

            if (cvEspañol != null && cvEspañol.Length > 0) objsolicitud.EstadoCVEspañol = null;
            if (cvIngles != null && cvIngles.Length > 0) objsolicitud.EstadoCVIngles = null;
            if (contancia_imss != null && contancia_imss.Length > 0) objsolicitud.EstadoSeguroFacultativo = null;

            objsolicitud.Username = string.IsNullOrEmpty(objsolicitud.Username) ? matricula : objsolicitud.Username;
            var solicitudExistente = db.getSolicitudesFilteredWithPhones().FirstOrDefault(s => s.Username == matricula);

            int op = (solicitudExistente != null) ? 2 : 1;
            int idSolicitudExistente = solicitudExistente?.IdSolicitud ?? 0;
            int idUsuarioSession = HttpContext.Session.GetInt32("IdUsuario") ?? 0;

            int idSolicitudActual = db.setSolicitud(objsolicitud, op, idSolicitudExistente, idUsuarioSession);

            if (objsolicitud.RequiereAyuda == 1 && !string.IsNullOrWhiteSpace(parquesSeleccionados))
            {
                try
                {
                    List<int> parquesIds = parquesSeleccionados.Split(',').Where(x => !string.IsNullOrWhiteSpace(x)).Select(int.Parse).ToList();
                    if (parquesIds.Count > 0) db.GuardarSolicitudParques(idSolicitudActual, parquesIds, matricula);
                }
                catch { }
            }

            try
            {
                if (!string.IsNullOrEmpty(objsolicitud.CV_español_ruta) && cvEspañol != null) db.SetNombreArchivo(0, matricula, "cv", objsolicitud.CV_español_ruta);
                if (!string.IsNullOrEmpty(objsolicitud.CV_ingles_ruta) && cvIngles != null) db.SetNombreArchivo(0, matricula, "cvIG", objsolicitud.CV_ingles_ruta);
                if (!string.IsNullOrEmpty(objsolicitud.Constancia_IMSS_ruta) && contancia_imss != null) db.SetNombreArchivo(0, matricula, "sf", objsolicitud.Constancia_IMSS_ruta);
            }
            catch { }

            return View("~/Views/Home/Index.cshtml");
        }

        public bool isFileValid(IFormFile file)
        {
            if (file == null) return false;
            int maxFileSize = 10 * 1024 * 1024;
            return Path.GetExtension(file.FileName).ToLower() == ".pdf" && file.Length <= maxFileSize;
        }

        public async Task<string> saveFile(IFormFile archivo, string tipoDocumento, string nombreArchivo)
        {
            try
            {
                if (archivo == null || archivo.Length == 0) return null;
                const int maxFileSize = 50 * 1024 * 1024;
                if (Path.GetExtension(archivo.FileName).ToLower() != ".pdf" || archivo.Length > maxFileSize) return null;

                string subfolder = tipoDocumento.ToLower() switch
                {
                    "cv" => "Curriculums Español",
                    "cvig" => "Curriculums Ingles",
                    "sf" => "Constancia_IMSS",
                    _ => "otros"
                };

                string carpetaBase = Path.Combine(_env.WebRootPath, "uploadedfiles", subfolder);
                if (!Directory.Exists(carpetaBase)) Directory.CreateDirectory(carpetaBase);

                string finalName = !string.IsNullOrWhiteSpace(nombreArchivo) ? Path.GetFileName(nombreArchivo) : Path.GetFileName(archivo.FileName);
                if (!finalName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase)) finalName += ".pdf";

                string uniqueName = $"{Path.GetFileNameWithoutExtension(finalName)}_{DateTime.Now:yyyyMMdd_HHmmssfff}_{Guid.NewGuid():N}".Substring(0, 50) + ".pdf";
                string rutaCompleta = Path.Combine(carpetaBase, uniqueName);

                using (var stream = new FileStream(rutaCompleta, FileMode.Create))
                {
                    await archivo.CopyToAsync(stream);
                }
                return $"uploadedfiles/{subfolder}/{uniqueName}";
            }
            catch { return null; }
        }

        public IActionResult openFile(string filePath)
        {
            if (string.IsNullOrEmpty(filePath)) return NotFound();
            string rutaFisica = Path.Combine(_env.WebRootPath, filePath.Replace("\\", "/"));
            if (!System.IO.File.Exists(rutaFisica)) return NotFound();
            return PhysicalFile(rutaFisica, "application/pdf");
        }

        public void deleteFile(string filePath)
        {
            if (string.IsNullOrEmpty(filePath)) return;
            try
            {
                string rutaFisica = Path.Combine(_env.WebRootPath, filePath.Replace("\\", "/"));
                if (System.IO.File.Exists(rutaFisica)) System.IO.File.Delete(rutaFisica);
            }
            catch { }
        }

        [HttpPost]
        public IActionResult FiltrarDesdeVista(Solicitud objsolicitud, int? currentOp = 0)
        {
            HttpContext.Session.SetString("TableTitle", "Alumnos en estadias");
            TempData["IdNivel"] = objsolicitud.IdNivel;
            TempData["IdEstado"] = objsolicitud.IdEstado;
            TempData["IdCarrera"] = objsolicitud.IdCarrera;
            TempData["IdGrado"] = objsolicitud.IdGrado;
            TempData["IdGrupo"] = objsolicitud.IdGrupo;
            TempData["currentOp"] = currentOp;

            var lista = db.getSolicitudesFilteredWithPhones(objsolicitud.IdNivel, objsolicitud.IdEstado, objsolicitud.IdCarrera, objsolicitud.IdGrado, objsolicitud.IdGrupo, currentOp);
            return View("getSolicitudes", lista);
        }

        [HttpPost]
        public IActionResult ActualizarSolicitud(int id)
        {
            var objLista = db.getSolicitudesFiltered();
            Solicitud objsolicitud = objLista.Where(s => s.IdSolicitud == id).FirstOrDefault();
            return View(objsolicitud);
        }

        [HttpPost]
        public IActionResult DetallesAlumno(int id)
        {
            var objLista = db.getSolicitudesFiltered();
            Solicitud objsolicitud = objLista.Where(s => s.IdSolicitud == id).FirstOrDefault();
            return View(objsolicitud);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SolicitudActions(Solicitud objsolicitud, int op, IFormFile CV_español_ruta, IFormFile CV_ingles_ruta, IFormFile Constancia_IMSS_ruta, int? ids = null)
        {
            var fullLista = db.getSolicitudesFiltered();
            int idUsuarioSession = HttpContext.Session.GetInt32("IdUsuario") ?? 0;
            Solicitud UserFiles = fullLista.Where(s => s.IdUsuario == idUsuarioSession)?.FirstOrDefault();

            switch (op)
            {
                case 2:
                    if (UserFiles != null) objsolicitud.Observaciones = UserFiles.Observaciones;
                    string matricula = HttpContext.Session.GetString("Mat");
                    string prefix = $"{DateTime.Now.Year}_{matricula}";

                    if (CV_español_ruta != null)
                    {
                        objsolicitud.CV_español_ruta = await saveFile(CV_español_ruta, "cv", prefix + "_Español.pdf");
                        objsolicitud.EstadoCVEspañol = null;
                        if (objsolicitud.CV_español_ruta != null) db.SetNombreArchivo(0, matricula, "cv", objsolicitud.CV_español_ruta);
                    }
                    else
                    {
                        objsolicitud.CV_español_ruta = UserFiles?.CV_español_ruta;
                        objsolicitud.EstadoCVEspañol = UserFiles?.EstadoCVEspañol;
                    }

                    if (CV_ingles_ruta != null)
                    {
                        objsolicitud.CV_ingles_ruta = await saveFile(CV_ingles_ruta, "cvig", prefix + "_Ingles.pdf");
                        objsolicitud.EstadoCVIngles = null;
                        if (objsolicitud.CV_ingles_ruta != null) db.SetNombreArchivo(0, matricula, "cvIG", objsolicitud.CV_ingles_ruta);
                    }
                    else
                    {
                        objsolicitud.CV_ingles_ruta = UserFiles?.CV_ingles_ruta;
                        objsolicitud.EstadoCVIngles = UserFiles?.EstadoCVIngles;
                    }

                    if (Constancia_IMSS_ruta != null)
                    {
                        objsolicitud.Constancia_IMSS_ruta = await saveFile(Constancia_IMSS_ruta, "sf", prefix + "_Constancia_IMSS.pdf");
                        objsolicitud.EstadoSeguroFacultativo = null;
                        if (objsolicitud.Constancia_IMSS_ruta != null) db.SetNombreArchivo(0, matricula, "sf", objsolicitud.Constancia_IMSS_ruta);
                    }
                    else
                    {
                        objsolicitud.Constancia_IMSS_ruta = UserFiles?.Constancia_IMSS_ruta;
                        objsolicitud.EstadoSeguroFacultativo = UserFiles?.EstadoSeguroFacultativo;
                    }
                    TempData["EditSuccess"] = "La solicitud ha sido editada exitosamente.";
                    break;

                case 3:
                    var original = fullLista.FirstOrDefault(s => s.IdSolicitud == objsolicitud.IdSolicitud);
                    if (original != null)
                    {
                        original.IdEstado = objsolicitud.IdEstado;
                        original.Preferencias = objsolicitud.Preferencias;
                        original.Observaciones = objsolicitud.Observaciones;
                        objsolicitud = original;
                    }
                    op = 2;
                    break;

                case 4:
                    objsolicitud = fullLista.Where(s => s.IdSolicitud == ids).FirstOrDefault();
                    deleteFile(objsolicitud?.CV_español_ruta);
                    deleteFile(objsolicitud?.CV_ingles_ruta);
                    deleteFile(objsolicitud?.Constancia_IMSS_ruta);
                    op = 3;
                    break;
            }

            db.setSolicitud(objsolicitud, op, objsolicitud.IdSolicitud);
            return RedirectToAction("getAllSolicitudes");
        }

        // --- REPORTES PDF Y EXCEL ---

        private ReporteDetallado MapearReporteDetallado(List<Solicitud> lista, bool incluirFecha, bool esImprimir)
        {
            var model = new ReporteDetallado { IncluirFecha = incluirFecha, EsParaImprimir = esImprimir, FechaGeneracion = DateTime.Now };
            Func<Solicitud, bool> esColocado = s => (s.NombreEstado ?? "").Trim().ToLower().Contains("colocado");

            model.DatosPorCarrera = lista.GroupBy(s => string.IsNullOrWhiteSpace(s.Carrera) ? "Sin carrera" : s.Carrera)
                .Select(g => new CarreraReporte
                {
                    NombreCarrera = g.Key,
                    TotalAlumnos = g.Count(),
                    Colocados = g.Count(esColocado),
                    Faltan = g.Count() - g.Count(esColocado),
                    GradosYGrupos = g.GroupBy(x => new { Grado = x.NombreGrado ?? "N/A", Grupo = x.NombreGrupo ?? "N/A" })
                    .Select(gg => new GrupoReporte { Grado = gg.Key.Grado, Grupo = gg.Key.Grupo, TotalAlumnos = gg.Count(), Colocados = gg.Count(esColocado), Faltan = gg.Count(x => !esColocado(x)), Alumnos = gg.ToList() })
                    .OrderBy(o => o.Grado).ThenBy(o => o.Grupo).ToList()
                }).OrderBy(o => o.NombreCarrera).ToList();

            model.TotalesGenerales = new TotalesGenerales { TotalAlumnos = lista.Count, TotalColocados = lista.Count(esColocado), TotalFaltan = lista.Count(x => !esColocado(x)) };
            return model;
        }

        [HttpPost]
        public IActionResult GenerarPDF(bool incluirFiltros, bool incluirFecha, int? IdNivel, int? IdEstado, int? IdGrado, int? IdGrupo, string Nombre, string Paterno, string Materno, string Username, int? IdCarrera)
        {
            var lista = incluirFiltros ? db.getSolicitudesFilteredWithPhones(IdNivel, IdEstado, IdCarrera, IdGrado, IdGrupo, null) : db.getSolicitudesFilteredWithPhones();
            if (incluirFiltros) lista = lista.Where(s => (string.IsNullOrEmpty(Nombre) || s.Nombre.Contains(Nombre, StringComparison.OrdinalIgnoreCase))).ToList();

            lista = FiltrarSolicitudesPreEstadia(lista);
            var vm = MapearReporteDetallado(lista, incluirFecha, true);

            return new ViewAsPdf("ReportePDFDetallado", vm)
            {
                FileName = $"Reporte_{DateTime.Now:yyyyMMdd}.pdf",
                PageSize = Rotativa.AspNetCore.Options.Size.Letter,
                PageMargins = new Rotativa.AspNetCore.Options.Margins(10, 10, 25, 10)
            };
        }

        [HttpPost]
        public IActionResult GenerarExcel(bool incluirFiltros, int? IdNivel, int? IdEstado, int? IdGrado, int? IdGrupo, int? IdCarrera)
        {
            var lista = incluirFiltros ? db.getSolicitudesFilteredWithPhones(IdNivel, IdEstado, IdCarrera, IdGrado, IdGrupo, null) : db.getSolicitudesFilteredWithPhones();
            lista = FiltrarSolicitudesPreEstadia(lista);

            using (var wb = new XLWorkbook())
            {
                var ws = wb.Worksheets.Add("Solicitudes");
                ws.Cell(1, 1).Value = "Usuario"; ws.Cell(1, 2).Value = "Nombre"; // ... (Resto de headers)
                int row = 2;
                foreach (var s in lista)
                {
                    ws.Cell(row, 1).Value = s.Username; ws.Cell(row, 2).Value = s.Nombre; // ... (Resto de datos)
                    row++;
                }
                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Reporte.xlsx");
                }
            }
        }

        [HttpPost]
        public JsonResult ActualizarSolicitudCompleta(int idSolicitud, int idEstado, string preferencias, string observaciones)
        {
            bool ok = db.ActualizarSolicitudCompleta(idSolicitud, idEstado, preferencias, observaciones);
            return Json(new { success = ok });
        }

        private List<Solicitud> FiltrarSolicitudesPreEstadia(List<Solicitud> solicitudes)
        {
            var alumnos = db.GetAlumnos() ?? new List<Alumno>();
            var preEstadiaDict = alumnos.Where(a => a.Cuatrimestre == 5 || a.Cuatrimestre == 10).ToDictionary(a => a.Matricula, a => a.Cuatrimestre);
            return solicitudes.Where(s => !string.IsNullOrEmpty(s.Username) && preEstadiaDict.ContainsKey(s.Username)).ToList();
        }

        public IActionResult SolicitudesCoordinador()
        {
            int perfil = HttpContext.Session.GetInt32("IdPerfil") ?? 0;
            int area = HttpContext.Session.GetInt32("Area") ?? 0;
            if (perfil != 4 || area == 0) return RedirectToAction("getSolicitudes");

            var solicitudes = db.getSolicitudesFilteredWithPhones(null, null, area, null, null, null) ?? new List<Solicitud>();
            return View("SolicitudesCoordinador", FiltrarSolicitudesPreEstadia(solicitudes));
        }
    }
}