using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EstadiasUTTN.Models;
using System.IO;

namespace EstadiasUTTN.Controllers
{
    [CustomAuthorize(Users = "2")]
    public class SeguimientoAdministrativoAlumnoController : Controller
    {
        DBConnection db = new DBConnection();

        // GET: SeguimientoAdministrativoAlumno
        public ActionResult Index()
        {
            int idarea = (int)System.Web.HttpContext.Current.Session["Area"];
            string matricula = (string)System.Web.HttpContext.Current.Session["Mat"];
            var segAdmin = db.GetSeguimientoAdministrativos(idarea)
                             .FirstOrDefault(x => x.Matricula == matricula);

            if (segAdmin == null)
            {
                ViewBag.isSetSegAdmin = false;
            }
            else
            {
                ViewBag.isSetSegAdmin = true;
            }
            return View(segAdmin);
        }

        [HttpPost]
        public ActionResult UploadDocumento(string tipo, HttpPostedFileBase archivo)
        {
            try
            {
                if (archivo == null || archivo.ContentLength == 0)
                {
                    TempData["Error"] = "No se seleccionó ningún archivo.";
                    return RedirectToAction("Index");
                }

                // Validar tamaño máximo (50 MB)
                const int maxFileSize = 50 * 1024 * 1024; // 50 MB en bytes
                if (archivo.ContentLength > maxFileSize)
                {
                    TempData["Error"] = "El archivo excede el tamaño máximo permitido de 50 MB.";
                    return RedirectToAction("Index");
                }

                // Validar que sea PDF
                var extension = Path.GetExtension(archivo.FileName)?.ToLower();
                if (extension != ".pdf")
                {
                    TempData["Error"] = "Solo se permiten archivos PDF.";
                    return RedirectToAction("Index");
                }


                // Validaciones de extensión...

                int idarea = (int)System.Web.HttpContext.Current.Session["Area"];
                string matricula = (string)System.Web.HttpContext.Current.Session["Mat"];

                // Obtener información del seguimiento administrativo
                var segAdmin = db.GetSeguimientoAdministrativos(idarea)
                                 .FirstOrDefault(x => x.Matricula == matricula);

                if (segAdmin == null)
                {
                    TempData["Error"] = "No se encontró información del alumno.";
                    return RedirectToAction("Index");
                }

                // Validar estado actual
                string estadoActual = GetEstadoDocumento(segAdmin, tipo);
                if (estadoActual == "EN ESPERA" || estadoActual == "ACEPTADO")
                {
                    TempData["Error"] = "Ya has enviado este documento. Espera la revisión.";
                    return RedirectToAction("Index");
                }

                // Guardar archivo físicamente
                string rutaArchivo = GuardarArchivo(archivo, segAdmin, tipo);
                if (string.IsNullOrEmpty(rutaArchivo))
                {
                    TempData["Error"] = "Error al guardar el archivo.";
                    return RedirectToAction("Index");
                }

                // Guardar nombre del archivo en SQL Server
                string nombreArchivo = Path.GetFileName(rutaArchivo);
                db.SetNombreArchivo(segAdmin.Id_SegimientoAdmin, matricula, tipo.ToLower(), nombreArchivo);


                // Actualizar estado en SQL Server
                int resultadoSQL = db.SetSeguimientoAdministrativo(
                    segAdmin.Id_SegimientoAdmin,
                    matricula,
                    tipo.ToLower(),
                    0  // op = 0 para EN ESPERA
                );

                if (resultadoSQL <= 0)
                {
                    // Si falla SQL Server, eliminar el archivo físico
                    System.IO.File.Delete(Server.MapPath(rutaArchivo));
                    TempData["Error"] = "Error al actualizar el estado del documento.";
                    return RedirectToAction("Index");
                }

                // Registrar en MongoDB
                var documentoMongo = new DocumentoAlumno
                {
                    Matricula = matricula,
                    NombreAlumno = $"{segAdmin.Paterno} {segAdmin.Materno} {segAdmin.NombreAlumno}",
                    TipoDocumento = tipo,
                    NombreArchivo = Path.GetFileName(rutaArchivo),
                    RutaArchivo = rutaArchivo,
                    FechaSubida = DateTime.Now,
                    TamanoArchivo = archivo.ContentLength,
                    Extension = Path.GetExtension(archivo.FileName),
                    Estado = "EN ESPERA",
                    AceptadorPor = ""
                };

                var mongo = new MongoDBConnection();
                mongo.InsertarDocumentoAlumno(documentoMongo);

                TempData["Success"] = "Documento subido correctamente y enviado para revisión.";
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                // Log del error
                TempData["Error"] = "Ocurrió un error al procesar el documento.";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        public ActionResult EliminarDocumento(string tipo)
        {
            try
            {
                int idarea = (int)System.Web.HttpContext.Current.Session["Area"];
                string matricula = (string)System.Web.HttpContext.Current.Session["Mat"];

                var segAdmin = db.GetSeguimientoAdministrativos(idarea)
                                 .FirstOrDefault(x => x.Matricula == matricula);

                if (segAdmin == null)
                {
                    TempData["Error"] = "No se encontró información del alumno.";
                    return RedirectToAction("Index");
                }

                string estadoActual = GetEstadoDocumento(segAdmin, tipo);
                if (estadoActual == "ACEPTADO")
                {
                    TempData["Error"] = "No puedes eliminar un documento que ya ha sido aceptado.";
                    return RedirectToAction("Index");
                }

                string nombreArchivo = GetNombreArchivo(segAdmin, tipo);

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

                    db.SetNombreArchivo(segAdmin.Id_SegimientoAdmin, matricula, tipo.ToLower(), null);
                    db.SetSeguimientoAdministrativo(segAdmin.Id_SegimientoAdmin, matricula, tipo.ToLower(), 4); // PENDIENTE

                    var mongo = new MongoDBConnection();
                    mongo.EliminarDocumentoAlumno(matricula, tipo);
                }

                TempData["Success"] = "Documento eliminado correctamente.";
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                TempData["Error"] = "Ocurrió un error al eliminar el documento.";
                return RedirectToAction("Index");
            }
        }




        public ActionResult VerDocumento(string tipo)
        {
            int idarea = (int)System.Web.HttpContext.Current.Session["Area"];
            string matricula = (string)System.Web.HttpContext.Current.Session["Mat"];
            var segAdmin = db.GetSeguimientoAdministrativos(idarea)
                             .FirstOrDefault(x => x.Matricula == matricula);

            if (segAdmin == null)
                return HttpNotFound("No se encontró información del alumno.");

            string nombreArchivo = GetNombreArchivo(segAdmin, tipo);
            if (string.IsNullOrEmpty(nombreArchivo))
                return HttpNotFound("No se encontró el archivo solicitado.");

            // Reconstruir la ruta relativa igual que en GuardarArchivo
            string generacionFolder = string.IsNullOrWhiteSpace(segAdmin.Año) ? "SinGeneracion" : segAdmin.Año.Replace(" ", "_");
            string carreraFolder = string.IsNullOrWhiteSpace(segAdmin.Nombre) ? "SinCarrera" : segAdmin.Nombre.Replace(" ", "_");
            string gradoFolder = string.IsNullOrWhiteSpace(segAdmin.Grado) ? "SinGrado" : segAdmin.Grado.Replace(" ", "_");

            string rutaRelativa = $"~/Media/DocumentosAlumnos/{generacionFolder}/{carreraFolder}/{gradoFolder}/{segAdmin.Matricula}/{nombreArchivo}";
            string rutaFisica = Server.MapPath(rutaRelativa);

            if (!System.IO.File.Exists(rutaFisica))
                return HttpNotFound("El archivo no existe en el servidor.");

            return File(rutaFisica, "application/pdf");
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


        private string GetEstadoDocumento(SeguimientoAdministrativo segAdmin, string tipo)
        {
            switch (tipo.ToLower())
            {
                case "cv": return segAdmin.cv_estado;
                case "cvig": return segAdmin.cvIG_ESTADO;
                case "sf": return segAdmin.sf_estado;
                case "cpa": return segAdmin.cpa_estado;
                case "caa": return segAdmin.caa_estado;
                case "re": return segAdmin.re_estado;
                case "dic": return segAdmin.dic_estado;
                case "prot": return segAdmin.prot_estado;
                case "rp": return segAdmin.rp_estado;
                case "cta": return segAdmin.cta_estado;
                default: return "";
            }
        }

        private string GuardarArchivo(HttpPostedFileBase archivo, SeguimientoAdministrativo segAdmin, string tipo)
        {
            try
            {
                string generacionFolder = string.IsNullOrWhiteSpace(segAdmin.Año) ? "SinGeneracion" : segAdmin.Año.Replace(" ", "_");
                string carreraFolder = string.IsNullOrWhiteSpace(segAdmin.Nombre) ? "SinCarrera" : segAdmin.Nombre.Replace(" ", "_");
                string gradoFolder = string.IsNullOrWhiteSpace(segAdmin.Grado) ? "SinGrado" : segAdmin.Grado.Replace(" ", "_");

                string carpetaBase = Server.MapPath("~/Media/DocumentosAlumnos/");
                string[] carpetas = new[] { generacionFolder, carreraFolder, gradoFolder, segAdmin.Matricula };

                string rutaActual = carpetaBase;
                foreach (var carpeta in carpetas)
                {
                    rutaActual = Path.Combine(rutaActual, carpeta);
                    if (!Directory.Exists(rutaActual))
                        Directory.CreateDirectory(rutaActual);
                }

                string fecha = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string nombreArchivo = $"{tipo.ToUpper()}_{fecha}{Path.GetExtension(archivo.FileName)}";
                string rutaCompleta = Path.Combine(rutaActual, nombreArchivo);

                archivo.SaveAs(rutaCompleta);

                return $"Media/DocumentosAlumnos/{generacionFolder}/{carreraFolder}/{gradoFolder}/{segAdmin.Matricula}/{nombreArchivo}";
            }
            catch
            {
                return null;
            }
        }


        // Métodos CRUD generados por defecto (no se eliminan)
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

        public ActionResult Delete(int id)
        {
            return View();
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
    }
}