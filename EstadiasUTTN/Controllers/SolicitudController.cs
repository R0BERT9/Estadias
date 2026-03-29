using EstadiasUTTN.Models;
using Rotativa;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Text;
using ClosedXML.Excel;

namespace EstadiasUTTN.Controllers
{
    [CustomAuthorize(Users = "1,2,4,1014")]
    public class SolicitudController : Controller
    {
        DBConnection db = new DBConnection();
        List<Solicitud> objLista = new List<Solicitud>();

        // GET: Solicitud
        public ActionResult CrearSolicitud(Solicitud objsolicitud)
        {
            objLista = db.getSolicitudesFiltered(null, null, null, null, null, 2);
            bool SolicitudExists = objLista.Any(s => s.IdUsuario == Convert.ToInt32(Session["IdUsuario"]));
            if (SolicitudExists == true)
            {
                objsolicitud = objLista.Where(s => s.IdUsuario == Convert.ToInt32(Session["IdUsuario"])).FirstOrDefault();
                return View("EditCurrentSolicitud", objsolicitud);
            }

            string matricula = Session["Mat"]?.ToString();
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

            // Pasar los estados a la vista solo si corresponde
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

                return Json(parquesData, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    error = ex.Message,
                    stackTrace = ex.StackTrace,
                    innerException = ex.InnerException?.Message
                }, JsonRequestBehavior.AllowGet);
            }
        }

        [HttpGet]
        public JsonResult TestParquesConnection()
        {
            try
            {
                var result = db.TestParquesTable();
                return Json(new { success = true, message = "Tabla existe", data = result }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new
                {
                    success = false,
                    error = ex.Message,
                    stackTrace = ex.StackTrace
                }, JsonRequestBehavior.AllowGet);
            }
        }

        public ActionResult getAllSolicitudes()
        {
            objLista = FiltrarSolicitudesPreEstadia(db.getSolicitudesFilteredWithPhones());
            Session["TableTitle"] = "Alumnos en Preestadías (5to y 10mo)";
            return View("getSolicitudes", objLista);
        }

        public ActionResult AssignValueIde1()
        {
            Session["ide"] = 1;
            Session["TableTitle"] = "Alumnos colocados";
            return RedirectToAction("getSolicitudes");
        }
        public ActionResult AssignValueIde2()
        {
            Session["ide"] = 2;
            Session["TableTitle"] = "Alumnos en proceso (sin empresa y con ayuda)";
            return RedirectToAction("getSolicitudes");
        }
        public ActionResult AssignValueIde3()
        {
            Session["ide"] = 3;
            Session["TableTitle"] = "Alumnos en proceso (sin empresa y por su cuenta)";
            return RedirectToAction("getSolicitudes");
        }

        public ActionResult getSolicitudes()
        {
            int? idn = Session["idn"] != null ? Convert.ToInt32(Session["idn"]) : (int?)null;
            int? ide = Session["ide"] != null ? Convert.ToInt32(Session["ide"]) : (int?)null;

            objLista = db.getSolicitudesFilteredWithPhones(idn, ide);
            TempData["IdNivel"] = idn;
            TempData["IdEstado"] = ide;
            return View(objLista);
        }

        [HttpPost]
        public ActionResult CrearSolicitud(Solicitud objsolicitud, HttpPostedFileBase cvEspañol, HttpPostedFileBase cvIngles, HttpPostedFileBase contancia_imss, string parquesSeleccionados)
        {

            string año = DateTime.Now.Year.ToString();
            string matricula = Session["Mat"]?.ToString();
            if (string.IsNullOrEmpty(matricula))
            {
                return View("~/Views/Home/Index.cshtml");
            }

            var alumno = db.GetAlumnos()?.FirstOrDefault(a => a.Matricula == matricula);
            if (alumno != null)
            {
                var gradosValidos = db.GetGrados();
                int? idGrado = null;
                // Mapeo explícito: cuatrimestre 5 -> 5to, 6 -> 6to, 10 -> 10mo, 11 -> 11vo
                if (alumno.Cuatrimestre == 5)
                {
                    var grado5to = gradosValidos.FirstOrDefault(g => g.grado.Trim().ToLower().Contains("5to"));
                    if (grado5to != null) idGrado = grado5to.IdGrado;
                }
                else if (alumno.Cuatrimestre == 6)
                {
                    var grado6to = gradosValidos.FirstOrDefault(g => g.grado.Trim().ToLower().Contains("6to"));
                    if (grado6to != null) idGrado = grado6to.IdGrado;
                }
                else if (alumno.Cuatrimestre == 10)
                {
                    var grado10mo = gradosValidos.FirstOrDefault(g => g.grado.Trim().ToLower().Contains("10mo"));
                    if (grado10mo != null) idGrado = grado10mo.IdGrado;
                }
                else if (alumno.Cuatrimestre == 11)
                {
                    var grado11vo = gradosValidos.FirstOrDefault(g => g.grado.Trim().ToLower().Contains("11vo"));
                    if (grado11vo != null) idGrado = grado11vo.IdGrado;
                }
                objsolicitud.IdGrado = idGrado;
            }


            if (objsolicitud != null)
            {
                if (objsolicitud.RequiereAyuda == 1)
                    objsolicitud.IdEstado = 2;
                else if (objsolicitud.RequiereAyuda == 2)
                    objsolicitud.IdEstado = 3;
            }

            string filePrefix = string.Join("_", año, matricula);

            objsolicitud.CV_español_ruta = saveFile(cvEspañol, "cv", filePrefix + "_Español.pdf");
            objsolicitud.CV_ingles_ruta = saveFile(cvIngles, "cvig", filePrefix + "_Ingles.pdf");
            objsolicitud.Constancia_IMSS_ruta = saveFile(contancia_imss, "sf", filePrefix + "_Constancia_IMSS.pdf");

            if (cvEspañol != null && cvEspañol.ContentLength > 0)
                objsolicitud.EstadoCVEspañol = null;
            if (cvIngles != null && cvIngles.ContentLength > 0)
                objsolicitud.EstadoCVIngles = null;
            if (contancia_imss != null && contancia_imss.ContentLength > 0)
                objsolicitud.EstadoSeguroFacultativo = null;

            objsolicitud.Username = string.IsNullOrEmpty(objsolicitud.Username) ? matricula : objsolicitud.Username;

            var solicitudesExistentes = db.getSolicitudesFilteredWithPhones();
            var solicitudExistente = solicitudesExistentes.FirstOrDefault(s => s.Username == matricula);

            int idSolicitud;
            int op;
            if (solicitudExistente != null)
            {
                objsolicitud.IdSolicitud = solicitudExistente.IdSolicitud;
                op = 2;
                idSolicitud = db.setSolicitud(objsolicitud, op, objsolicitud.IdSolicitud, Convert.ToInt32(Session["IdUsuario"]));
            }
            else
            {
                op = 1;
                idSolicitud = db.setSolicitud(objsolicitud, op, 0, Convert.ToInt32(Session["IdUsuario"]));
            }

            if (objsolicitud.RequiereAyuda == 1 && !string.IsNullOrWhiteSpace(parquesSeleccionados))
            {
                try
                {
                    List<int> parquesIds = parquesSeleccionados.Split(',')
                                                                .Where(x => !string.IsNullOrWhiteSpace(x))
                                                                .Select(int.Parse)
                                                                .ToList();

                    if (parquesIds.Count > 0)
                    {
                        db.GuardarSolicitudParques(idSolicitud, parquesIds, matricula);
                    }
                }
                catch (Exception)
                {
                    // Silenciar error de parques
                }
            }

            try
            {
                if (!string.IsNullOrEmpty(objsolicitud.CV_español_ruta) && cvEspañol != null)
                    db.SetNombreArchivo(0, matricula, "cv", objsolicitud.CV_español_ruta);
                if (!string.IsNullOrEmpty(objsolicitud.CV_ingles_ruta) && cvIngles != null)
                    db.SetNombreArchivo(0, matricula, "cvIG", objsolicitud.CV_ingles_ruta);
                if (!string.IsNullOrEmpty(objsolicitud.Constancia_IMSS_ruta) && contancia_imss != null)
                    db.SetNombreArchivo(0, matricula, "sf", objsolicitud.Constancia_IMSS_ruta);
            }
            catch { }

            return View("~/Views/Home/Index.cshtml");
        }

        public bool isFileValid(HttpPostedFileBase file)
        {
            int maxFileSize = 10 * 1024 * 1024; //10MB
            List<string> extensionesPermitidas = new List<string> { ".pdf" };
            string extension = Path.GetExtension(file.FileName).ToLower();
            return (extensionesPermitidas.Contains(extension) && file.ContentLength <= maxFileSize);
        }
        public string saveFile(HttpPostedFileBase archivo, string tipoDocumento, string nombreArchivo)
        {
            try
            {
                const int maxFileSize = 50 * 1024 * 1024; // 50 MB
                var extension = Path.GetExtension(archivo?.FileName)?.ToLower();
                if (archivo == null || archivo.ContentLength == 0)
                    return null;
                if (extension != ".pdf" || archivo.ContentLength > maxFileSize)
                    return null;

                string subfolder;
                switch ((tipoDocumento ?? string.Empty).ToLower())
                {
                    case "cv":
                        subfolder = "Curriculums Español";
                        break;
                    case "cvig":
                        subfolder = "Curriculums Ingles";
                        break;
                    case "sf":
                        subfolder = "Constancia_IMSS";
                        break;
                    default:
                        subfolder = "otros";
                        break;
                }

                string carpetaBase = Server.MapPath("~/uploadedfiles/" + subfolder + "/");
                if (!Directory.Exists(carpetaBase))
                    Directory.CreateDirectory(carpetaBase);

                string finalName = !string.IsNullOrWhiteSpace(nombreArchivo)
                    ? Path.GetFileName(nombreArchivo)
                    : Path.GetFileName(archivo.FileName);

                if (!finalName.EndsWith(".pdf", StringComparison.OrdinalIgnoreCase))
                    finalName = Path.GetFileNameWithoutExtension(finalName) + ".pdf";

                string baseName = Path.GetFileNameWithoutExtension(finalName);

                string uniqueSuffix = $"{DateTime.Now:yyyyMMdd_HHmmssfff}_{Guid.NewGuid():N}".Substring(0, 23);
                string uniqueName = $"{baseName}_{uniqueSuffix}.pdf";

                string rutaCompleta = Path.Combine(carpetaBase, uniqueName);

                archivo.SaveAs(rutaCompleta);

                return $"uploadedfiles/{subfolder}/{uniqueName}";
            }
            catch
            {
                return null;
            }
        }

        public FileResult openFile(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                return null;

            string rutaFisica = Server.MapPath("~/" + filePath.Replace("\\", "/"));
            if (!System.IO.File.Exists(rutaFisica))
                return null;

            string fileName = Path.GetFileName(rutaFisica);
            var cd = new System.Net.Mime.ContentDisposition
            {
                FileName = fileName,
                Inline = true,
            };
            Response.AppendHeader("Content-Disposition", cd.ToString());

            string mime = MimeMapping.GetMimeMapping(rutaFisica);
            return File(rutaFisica, mime);
        }

        public void deleteFile(string filePath)
        {
            if (string.IsNullOrEmpty(filePath))
                return;

            try
            {
                string rutaFisica = Server.MapPath("~/" + filePath.Replace("\\", "/"));
                if (System.IO.File.Exists(rutaFisica))
                    System.IO.File.Delete(rutaFisica);
            }
            catch
            {
                // Silenciar errores de IO
            }
        }

        [HttpPost]
        public ActionResult FiltrarDesdeVista(Solicitud objsolicitud, int? currentOp = 0)
        {
            int? idn = objsolicitud.IdNivel;
            int? ide = objsolicitud.IdEstado;
            int? idc = objsolicitud.IdCarrera;
            int? idgrado = objsolicitud.IdGrado;
            int? idgrupo = objsolicitud.IdGrupo;

            Session["TableTitle"] = "Alumnos en estadias";

            TempData["IdNivel"] = idn;
            TempData["IdEstado"] = ide;
            TempData["IdCarrera"] = idc;
            TempData["IdGrado"] = idgrado;
            TempData["IdGrupo"] = idgrupo;
            TempData["currentOp"] = currentOp;

            objLista = db.getSolicitudesFilteredWithPhones(idn, ide, idc, idgrado, idgrupo, currentOp);
            return View("getSolicitudes", objLista);
        }
        //Eliminar despues
        [HttpPost]
        public ActionResult ActualizarSolicitud(int id)
        {
            objLista = db.getSolicitudesFiltered();
            Solicitud objsolicitud = objLista.Where(s => s.IdSolicitud == id).FirstOrDefault();
            return View(objsolicitud);
        }

        [HttpPost]
        public ActionResult DetallesAlumno(int id)
        {
            objLista = db.getSolicitudesFiltered();
            Solicitud objsolicitud = objLista.Where(s => s.IdSolicitud == id).FirstOrDefault();
            return View(objsolicitud);
        }

        [HttpPost]
        public ActionResult SolicitudActions(Solicitud objsolicitud, int op, HttpPostedFileBase CV_español_ruta, HttpPostedFileBase CV_ingles_ruta, HttpPostedFileBase Constancia_IMSS_ruta, int? ids = null)
        {
            objLista = db.getSolicitudesFiltered();
            Solicitud UserFiles = objLista.Where(s => s.IdUsuario == Convert.ToInt32(Session["IdUsuario"]))?.FirstOrDefault();

            switch (op)
            {
                case 1:
                    break;

                case 2:
                    if (UserFiles != null)
                        objsolicitud.Observaciones = UserFiles.Observaciones;

                    {
                        string año = DateTime.Now.Year.ToString();
                        string matricula = Session["Mat"]?.ToString();
                        string filePrefix = string.Join("_", año, matricula);

                        if (CV_español_ruta != null)
                        {
                            objsolicitud.CV_español_ruta = saveFile(CV_español_ruta, "cv", filePrefix + "_Español.pdf");

                            objsolicitud.EstadoCVEspañol = null;

                            try
                            {
                                if (objsolicitud.CV_español_ruta != null)
                                {
                                    db.SetNombreArchivo(0, matricula, "cv", objsolicitud.CV_español_ruta);
                                }
                            }
                            catch { }
                        }
                        else
                        {
                            objsolicitud.CV_español_ruta = UserFiles?.CV_español_ruta;
                            objsolicitud.EstadoCVEspañol = UserFiles?.EstadoCVEspañol;
                        }

                        if (CV_ingles_ruta != null)
                        {
                            objsolicitud.CV_ingles_ruta = saveFile(CV_ingles_ruta, "cvig", filePrefix + "_Ingles.pdf");

                            objsolicitud.EstadoCVIngles = null;

                            try
                            {
                                if (objsolicitud.CV_ingles_ruta != null)
                                {
                                    db.SetNombreArchivo(0, matricula, "cvIG", objsolicitud.CV_ingles_ruta);
                                }
                            }
                            catch { }
                        }
                        else
                        {
                            objsolicitud.CV_ingles_ruta = UserFiles?.CV_ingles_ruta;
                            objsolicitud.EstadoCVIngles = UserFiles?.EstadoCVIngles;
                        }

                        if (Constancia_IMSS_ruta != null)
                        {
                            objsolicitud.Constancia_IMSS_ruta = saveFile(Constancia_IMSS_ruta, "sf", filePrefix + "_Constancia_IMSS.pdf");

                            objsolicitud.EstadoSeguroFacultativo = null;

                            try
                            {
                                if (objsolicitud.Constancia_IMSS_ruta != null)
                                {
                                    db.SetNombreArchivo(0, matricula, "sf", objsolicitud.Constancia_IMSS_ruta);
                                }
                            }
                            catch { }
                        }
                        else
                        {
                            objsolicitud.Constancia_IMSS_ruta = UserFiles?.Constancia_IMSS_ruta;
                            objsolicitud.EstadoSeguroFacultativo = UserFiles?.EstadoSeguroFacultativo;
                        }
                    }

                    op = 2;
                    TempData["EditSuccess"] = "La solicitud de apoyo a colocación ha sido editada exitosamente.";
                    break;

                case 3:

                    var original = objLista.FirstOrDefault(s => s.IdSolicitud == objsolicitud.IdSolicitud);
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
                    objsolicitud = objLista.Where(s => s.IdSolicitud == ids).FirstOrDefault();
                    // Eliminar físicamente
                    deleteFile(objsolicitud?.CV_español_ruta);
                    deleteFile(objsolicitud?.CV_ingles_ruta);
                    deleteFile(objsolicitud?.Constancia_IMSS_ruta);

                    op = 3;
                    break;
            }

            db.setSolicitud(objsolicitud, op, objsolicitud.IdSolicitud);

            return RedirectToAction("getAllSolicitudes");
        }

        private ReporteDetallado MapearReporteDetallado(List<Solicitud> lista, bool incluirFecha, bool esImprimir)
        {
            var model = new ReporteDetallado
            {
                IncluirFecha = incluirFecha,
                EsParaImprimir = esImprimir,
                FechaGeneracion = DateTime.Now
            };

            Func<Solicitud, bool> esColocado = s =>
                (s.NombreEstado ?? "").Trim().ToLower().Contains("colocado");

            var carreras = lista
                .GroupBy(s => string.IsNullOrWhiteSpace(s.Carrera) ? "Sin carrera" : s.Carrera)
                .Select(g => new CarreraReporte
                {
                    NombreCarrera = g.Key,
                    TotalAlumnos = g.Count(),
                    Colocados = g.Count(esColocado),
                    Faltan = g.Count() - g.Count(esColocado),
                    GradosYGrupos = g.GroupBy(x => new
                    {
                        Grado = string.IsNullOrWhiteSpace(x.NombreGrado) ? "N/A" : x.NombreGrado,
                        Grupo = string.IsNullOrWhiteSpace(x.NombreGrupo) ? "N/A" : x.NombreGrupo
                    })
                    .Select(gg => new GrupoReporte
                    {
                        Grado = gg.Key.Grado,
                        Grupo = gg.Key.Grupo,
                        TotalAlumnos = gg.Count(),
                        Colocados = gg.Count(esColocado),
                        Faltan = gg.Count(x => !esColocado(x)),
                        Alumnos = gg.ToList()
                    })
                    .OrderBy(o => o.Grado)
                    .ThenBy(o => o.Grupo)
                    .ToList()
                })
                .OrderBy(o => o.NombreCarrera)
                .ToList();

            model.DatosPorCarrera = carreras;
            model.TotalesGenerales = new TotalesGenerales
            {
                TotalAlumnos = lista.Count,
                TotalColocados = lista.Count(esColocado),
                TotalFaltan = lista.Count(x => !esColocado(x))
            };

            return model;
        }

        [HttpPost]
        public ActionResult GenerarPDF(string tipoReporte, bool incluirFiltros = false, bool incluirFecha = false,
            int? IdNivel = null, int? IdEstado = null, int? IdGrado = null, int? IdGrupo = null,
            string Nombre = null, string Paterno = null, string Materno = null, string Username = null, int? IdCarrera = null)
        {
            try
            {
                List<Solicitud> listaSolicitudes;
                if (incluirFiltros)
                {
                    listaSolicitudes = db.getSolicitudesFilteredWithPhones(IdNivel, IdEstado, IdCarrera, IdGrado, IdGrupo, null);
                    if (!string.IsNullOrEmpty(Nombre) || !string.IsNullOrEmpty(Paterno) || !string.IsNullOrEmpty(Materno) || !string.IsNullOrEmpty(Username))
                    {
                        listaSolicitudes = listaSolicitudes.Where(s =>
                            (string.IsNullOrEmpty(Nombre) || (s.Nombre ?? "").IndexOf(Nombre, StringComparison.OrdinalIgnoreCase) >= 0) &&
                            (string.IsNullOrEmpty(Paterno) || (s.Paterno ?? "").IndexOf(Paterno, StringComparison.OrdinalIgnoreCase) >= 0) &&
                            (string.IsNullOrEmpty(Materno) || (s.Materno ?? "").IndexOf(Materno, StringComparison.OrdinalIgnoreCase) >= 0) &&
                            (string.IsNullOrEmpty(Username) || (s.Username ?? "").IndexOf(Username, StringComparison.OrdinalIgnoreCase) >= 0)
                        ).ToList();
                    }
                }
                else
                {
                    listaSolicitudes = db.getSolicitudesFilteredWithPhones();
                }
                listaSolicitudes = FiltrarSolicitudesPreEstadia(listaSolicitudes);

                var vm = MapearReporteDetallado(listaSolicitudes, incluirFecha, true);

                var footerUrl = Url.Action(
                    "PdfFooter",
                    "Solicitud",
                    new { fecha = incluirFecha ? DateTime.Now.ToString("dd/MM/yyyy HH:mm") : "" },
                    Request.Url.Scheme
                );

                var pdf = new ViewAsPdf("ReportePDFDetallado", vm)
                {
                    FileName = $"Reporte_Solicitudes_{DateTime.Now:yyyyMMdd_HHmmss}.pdf",
                    PageSize = Rotativa.Options.Size.Letter,
                    PageOrientation = Rotativa.Options.Orientation.Portrait,
                    PageMargins = new Rotativa.Options.Margins(10, 10, 25, 10),
                    CustomSwitches = $"--encoding utf-8 --print-media-type --footer-html \"{footerUrl}\" --footer-spacing 6"
                };

                return pdf;
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al generar el PDF: {ex.Message}";
                return RedirectToAction("getSolicitudes");
            }
        }

        [HttpPost]
        public ActionResult GenerarPDFImprimir(string tipoReporte, bool incluirFiltros = false, bool incluirFecha = false,
            int? IdNivel = null, int? IdEstado = null, int? IdGrado = null, int? IdGrupo = null,
            string Nombre = null, string Paterno = null, string Materno = null, string Username = null, int? IdCarrera = null)
        {
            try
            {
                List<Solicitud> listaSolicitudes;
                if (incluirFiltros)
                {
                    listaSolicitudes = db.getSolicitudesFilteredWithPhones(IdNivel, IdEstado, IdCarrera, IdGrado, IdGrupo, null);
                    if (!string.IsNullOrEmpty(Nombre) || !string.IsNullOrEmpty(Paterno) || !string.IsNullOrEmpty(Materno) || !string.IsNullOrEmpty(Username))
                    {
                        listaSolicitudes = listaSolicitudes.Where(s =>
                            (string.IsNullOrEmpty(Nombre) || (s.Nombre ?? "").IndexOf(Nombre, StringComparison.OrdinalIgnoreCase) >= 0) &&
                            (string.IsNullOrEmpty(Paterno) || (s.Paterno ?? "").IndexOf(Paterno, StringComparison.OrdinalIgnoreCase) >= 0) &&
                            (string.IsNullOrEmpty(Materno) || (s.Materno ?? "").IndexOf(Materno, StringComparison.OrdinalIgnoreCase) >= 0) &&
                            (string.IsNullOrEmpty(Username) || (s.Username ?? "").IndexOf(Username, StringComparison.OrdinalIgnoreCase) >= 0)
                        ).ToList();
                    }
                }
                else
                {
                    listaSolicitudes = db.getSolicitudesFilteredWithPhones();
                }
                listaSolicitudes = FiltrarSolicitudesPreEstadia(listaSolicitudes);

                var vm = MapearReporteDetallado(listaSolicitudes, incluirFecha, true);

                var footerUrl = Url.Action(
                    "PdfFooter",
                    "Solicitud",
                    new { fecha = incluirFecha ? DateTime.Now.ToString("dd/MM/yyyy HH:mm") : "" },
                    Request.Url.Scheme
                );

                var pdf = new ViewAsPdf("ReportePDFDetallado", vm)
                {
                    PageSize = Rotativa.Options.Size.Letter,
                    PageOrientation = Rotativa.Options.Orientation.Portrait,
                    PageMargins = new Rotativa.Options.Margins(10, 10, 25, 10),
                    CustomSwitches = $"--encoding utf-8 --print-media-type --footer-html \"{footerUrl}\" --footer-spacing 6"
                };

                return pdf;
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al generar el PDF para imprimir: {ex.Message}";
                return RedirectToAction("getSolicitudes");
            }
        }

        [AllowAnonymous]
        public ActionResult PdfFooter(string fecha = "")
        {
            ViewBag.Fecha = fecha;
            return PartialView("_PdfFooter");
        }

        [HttpPost]
        public ActionResult GenerarExcel(string tipoReporte, bool incluirFiltros = false, bool incluirFecha = false,
            int? IdNivel = null, int? IdEstado = null, int? IdGrado = null, int? IdGrupo = null, int? IdCarrera = null,
            string Nombre = null, string Paterno = null, string Materno = null, string Username = null)
        {
            try
            {
                List<Solicitud> listaSolicitudes;
                if (incluirFiltros)
                {
                    listaSolicitudes = db.getSolicitudesFilteredWithPhones(IdNivel, IdEstado, IdCarrera, IdGrado, IdGrupo, null);
                    if (!string.IsNullOrEmpty(Nombre) || !string.IsNullOrEmpty(Paterno) || !string.IsNullOrEmpty(Materno) || !string.IsNullOrEmpty(Username))
                    {
                        listaSolicitudes = listaSolicitudes.Where(s =>
                            (string.IsNullOrEmpty(Nombre) || (s.Nombre ?? "").IndexOf(Nombre, StringComparison.OrdinalIgnoreCase) >= 0) &&
                            (string.IsNullOrEmpty(Paterno) || (s.Paterno ?? "").IndexOf(Paterno, StringComparison.OrdinalIgnoreCase) >= 0) &&
                            (string.IsNullOrEmpty(Materno) || (s.Materno ?? "").IndexOf(Materno, StringComparison.OrdinalIgnoreCase) >= 0) &&
                            (string.IsNullOrEmpty(Username) || (s.Username ?? "").IndexOf(Username, StringComparison.OrdinalIgnoreCase) >= 0)
                        ).ToList();
                    }
                }
                else
                {
                    listaSolicitudes = db.getSolicitudesFilteredWithPhones();
                }
                listaSolicitudes = FiltrarSolicitudesPreEstadia(listaSolicitudes);

                // Ordenar por carrera, luego por apellidos y nombre
                listaSolicitudes = listaSolicitudes
                    .OrderBy(s => s.Carrera ?? "")
                    .ThenBy(s => s.Paterno ?? "")
                    .ThenBy(s => s.Materno ?? "")
                    .ThenBy(s => s.Nombre ?? "")
                    .ToList();

                foreach (var s in listaSolicitudes)
                {
                    if (string.IsNullOrWhiteSpace(s.Celular) && string.IsNullOrWhiteSpace(s.Telefono))
                    {
                        var (cel, tel) = db.GetTelefonosByMatricula(s.Username);
                        s.Celular = cel;
                        s.Telefono = tel;
                    }
                    if (string.IsNullOrWhiteSpace(s.NombreColonia) && string.IsNullOrWhiteSpace(s.NombreCiudad))
                    {
                        var (col, cdd) = db.GetColoniaCiudadByMatricula(s.Username);
                        s.NombreColonia = col;
                        s.NombreCiudad = cdd;
                    }
                }

                var wb = new XLWorkbook();
                var ws = wb.Worksheets.Add("Solicitudes");
                var headers = new[] { "Usuario","Nombre","Apellido Paterno","Apellido Materno","Nivel",
                "Grado","Grupo","Carrera","Estado","Teléfono","Celular","Colonia","Ciudad","Fecha" };

                for (int i = 0; i < headers.Length; i++)
                {
                    var c = ws.Cell(1, i + 1);
                    c.Value = headers[i];
                    c.Style.Font.Bold = true;
                    c.Style.Fill.BackgroundColor = XLColor.FromHtml("#EAEAEA");
                    c.Style.Alignment.Horizontal = XLAlignmentHorizontalValues.Center;
                    c.Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                }

                int row = 2;
                var fechaGeneracion = incluirFecha ? (DateTime?)DateTime.Now.Date : null;

                foreach (var s in listaSolicitudes)
                {
                    var cUsuario = ws.Cell(row, 1); cUsuario.Value = s.Username ?? ""; cUsuario.Style.NumberFormat.Format = "@";
                    ws.Cell(row, 2).Value = s.Nombre ?? "";
                    ws.Cell(row, 3).Value = s.Paterno ?? "";
                    ws.Cell(row, 4).Value = s.Materno ?? "";
                    ws.Cell(row, 5).Value = s.NombreNivel ?? "";
                    ws.Cell(row, 6).Value = s.NombreGrado ?? "";
                    ws.Cell(row, 7).Value = s.NombreGrupo ?? "";
                    ws.Cell(row, 8).Value = s.Carrera ?? "";
                    ws.Cell(row, 9).Value = s.NombreEstado ?? "";
                    var cTel = ws.Cell(row, 10); cTel.Value = s.Telefono ?? ""; cTel.Style.NumberFormat.Format = "@";
                    var cCel = ws.Cell(row, 11); cCel.Value = s.Celular ?? ""; cCel.Style.NumberFormat.Format = "@";
                    ws.Cell(row, 12).Value = s.NombreColonia ?? "";
                    ws.Cell(row, 13).Value = s.NombreCiudad ?? "";
                    var fechaCell = ws.Cell(row, 14);
                    if (fechaGeneracion.HasValue) { fechaCell.Value = fechaGeneracion.Value; fechaCell.Style.NumberFormat.Format = "dd/MM/yyyy"; }
                    else { fechaCell.Value = ""; }

                    var estado = (s.NombreEstado ?? "").Trim().ToLower();
                    XLColor color = XLColor.White;
                    if (estado.Contains("con ayuda"))
                        color = XLColor.LightCoral;
                    else if (estado.Contains("sin ayuda"))
                        color = XLColor.LightBlue;
                    else if (estado.Contains("colocado"))
                        color = XLColor.LightGreen;
                    ws.Cell(row, 9).Style.Fill.BackgroundColor = color;
                    for (int col = 1; col <= headers.Length; col++)
                        ws.Cell(row, col).Style.Border.OutsideBorder = XLBorderStyleValues.Thin;
                    row++;
                }
                ws.SheetView.FreezeRows(1);
                ws.Columns().AdjustToContents();
                ws.Column(10).Width = Math.Max(ws.Column(10).Width, 14);
                ws.Column(11).Width = Math.Max(ws.Column(11).Width, 14);
                ws.Column(14).Width = Math.Max(ws.Column(14).Width, 12);

                using (var stream = new MemoryStream())
                {
                    wb.SaveAs(stream);
                    var fileName = $"Reporte Solicitudes {DateTime.Now:yyyyMMdd_H Hmmss}.xlsx";
                    return File(stream.ToArray(),
                        "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet",
                        fileName);
                }
            }
            catch (Exception ex)
            {
                TempData["Error"] = $"Error al generar el Excel: {ex.Message}";
                return RedirectToAction("getSolicitudes");
            }
        }

        // ALIAS PDF
        [HttpPost]
        public ActionResult GenerarPDFDetallado(string tipoReporte, bool incluirFiltros = false, bool incluirFecha = false,
            int? IdNivel = null, int? IdEstado = null, int? IdGrado = null, int? IdGrupo = null,
            string Nombre = null, string Paterno = null, string Materno = null, string Username = null, int? IdCarrera = null)
        {
            return GenerarPDF(tipoReporte, incluirFiltros, incluirFecha, IdNivel, IdEstado, IdGrado, IdGrupo, Nombre, Paterno, Materno, Username, IdCarrera);
        }

        // ALIAS imprimir
        [HttpPost]
        public ActionResult GenerarPDFDetalladoImprimir(string tipoReporte, bool incluirFiltros = false, bool incluirFecha = false,
            int? IdNivel = null, int? IdEstado = null, int? IdGrado = null, int? IdGrupo = null,
            string Nombre = null, string Paterno = null, string Materno = null, string Username = null, int? IdCarrera = null)
        {
            return GenerarPDFImprimir(tipoReporte, incluirFiltros, incluirFecha, IdNivel, IdEstado, IdGrado, IdGrupo, Nombre, Paterno, Materno, Username, IdCarrera);
        }

        [HttpPost]
        public JsonResult ActualizarSolicitudCompleta(int idSolicitud, int idEstado, string preferencias, string observaciones)
        {
            try
            {

                bool ok = db.ActualizarSolicitudCompleta(idSolicitud, idEstado, preferencias, observaciones);
                if (ok)
                {
                    return Json(new { success = true });
                }
                else
                {
                    return Json(new { success = false, message = "No se pudo actualizar la solicitud. Verifica los datos." });
                }
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error al guardar los cambios: " + ex.Message });
            }
        }

        private List<Solicitud> FiltrarSolicitudesPreEstadia(List<Solicitud> solicitudes)
        {
            var alumnos = db.GetAlumnos() ?? new List<ProyectoIntegracion.Models.GestionUsuarios.Alumno>();
            var gradosValidos = db.GetGrados() ?? new List<Grado>();
            var idGrado5to = gradosValidos.FirstOrDefault(g => (g.grado ?? "").Trim().ToLower().Contains("5to"))?.IdGrado ?? 0;
            var idGrado10mo = gradosValidos.FirstOrDefault(g => (g.grado ?? "").Trim().ToLower().Contains("10mo"))?.IdGrado ?? 0;
            var alumnosPreEstadia = alumnos
                .Where(a => a.Cuatrimestre == 5 || a.Cuatrimestre == 10)
                .ToDictionary(a => a.Matricula, a => a.Cuatrimestre);
            return solicitudes.Where(s =>
                !string.IsNullOrEmpty(s.Username)
                && alumnosPreEstadia.ContainsKey(s.Username)
                && (
                    (alumnosPreEstadia[s.Username] == 5 && s.IdGrado == idGrado5to) ||
                    (alumnosPreEstadia[s.Username] == 10 && s.IdGrado == idGrado10mo)
                )
                && (
                    s.IdEstado != 2 ||
                    (s.EstadoCVEspañol == true && s.EstadoCVIngles == true && s.EstadoSeguroFacultativo == true)
                )
            ).ToList();
        }

        public ActionResult SolicitudesCoordinador()
        {
            int usuarioPerfil = Session["IdPerfil"] != null ? Convert.ToInt32(Session["IdPerfil"]) : 0;
            int usuarioArea = Session["Area"] != null ? Convert.ToInt32(Session["Area"]) : 0;
            bool esCoordinador = (usuarioPerfil == 4);

            if (!esCoordinador || usuarioArea == 0)
            {
                TempData["Error"] = "No autorizado o área no definida.";
                return RedirectToAction("getSolicitudes");
            }

            var solicitudes = db.getSolicitudesFilteredWithPhones(null, null, usuarioArea, null, null, null) ?? new List<Solicitud>();
            solicitudes = FiltrarSolicitudesPreEstadia(solicitudes);

            return View("SolicitudesCoordinador", solicitudes);
        }
    }
}