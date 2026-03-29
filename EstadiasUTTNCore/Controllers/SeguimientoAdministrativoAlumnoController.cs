using System;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Hosting;
using EstadiasUTTNCore.Models;

namespace EstadiasUTTNCore.Controllers
{
    // [CustomAuthorize(Users = "2")]
    public class SeguimientoAdministrativoAlumnoController : Controller
    {
        private readonly DBConnection db;
        private readonly IWebHostEnvironment _env;
        private readonly MongoDBConnection _mongo;

        // Inyectamos DB y el entorno para manejo de rutas físicas
        public SeguimientoAdministrativoAlumnoController(
     DBConnection _db,
     IWebHostEnvironment env,
     MongoDBConnection mongo)
        {
            db = _db;
            _env = env;
            _mongo = mongo;
        }

        // GET: SeguimientoAdministrativoAlumno
        public IActionResult Index()
        {
            int idarea = HttpContext.Session.GetInt32("Area") ?? 0;
            string matricula = HttpContext.Session.GetString("Mat") ?? "";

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
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadDocumento(string tipo, IFormFile archivo)
        {
            try
            {
                if (archivo == null || archivo.Length == 0)
                {
                    TempData["Error"] = "No se seleccionó ningún archivo.";
                    return RedirectToAction("Index");
                }

                // Validar tamaño máximo (50 MB)
                const int maxFileSize = 50 * 1024 * 1024;
                if (archivo.Length > maxFileSize)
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

                int idarea = HttpContext.Session.GetInt32("Area") ?? 0;
                string matricula = HttpContext.Session.GetString("Mat") ?? "";

                var segAdmin = db.GetSeguimientoAdministrativos(idarea)
                                 .FirstOrDefault(x => x.Matricula == matricula);

                if (segAdmin == null)
                {
                    TempData["Error"] = "No se encontró información del alumno.";
                    return RedirectToAction("Index");
                }

                string estadoActual = GetEstadoDocumento(segAdmin, tipo);
                if (estadoActual == "EN ESPERA" || estadoActual == "ACEPTADO")
                {
                    TempData["Error"] = "Ya has enviado este documento. Espera la revisión.";
                    return RedirectToAction("Index");
                }

                // Guardar archivo físicamente
                string rutaArchivo = await GuardarArchivoAsync(archivo, segAdmin, tipo);
                if (string.IsNullOrEmpty(rutaArchivo))
                {
                    TempData["Error"] = "Error al guardar el archivo.";
                    return RedirectToAction("Index");
                }

                string nombreArchivo = Path.GetFileName(rutaArchivo);
                db.SetNombreArchivo(segAdmin.Id_SegimientoAdmin, matricula, tipo.ToLower(), nombreArchivo);

                int resultadoSQL = db.SetSeguimientoAdministrativo(
                    segAdmin.Id_SegimientoAdmin,
                    matricula,
                    tipo.ToLower(),
                    0
                );

                if (resultadoSQL <= 0)
                {
                    string rutaFisica = Path.Combine(_env.WebRootPath, rutaArchivo);
                    if (System.IO.File.Exists(rutaFisica)) System.IO.File.Delete(rutaFisica);
                    TempData["Error"] = "Error al actualizar el estado del documento.";
                    return RedirectToAction("Index");
                }

                var documentoMongo = new DocumentoAlumno
                {
                    Matricula = matricula,
                    NombreAlumno = $"{segAdmin.Paterno} {segAdmin.Materno} {segAdmin.NombreAlumno}",
                    TipoDocumento = tipo,
                    NombreArchivo = nombreArchivo,
                    RutaArchivo = rutaArchivo,
                    FechaSubida = DateTime.Now,
                    TamanoArchivo = (int)archivo.Length,
                    Extension = Path.GetExtension(archivo.FileName),
                    Estado = "EN ESPERA",
                    AceptadorPor = ""
                };

                await _mongo.InsertarDocumentoAsync(documentoMongo);

                TempData["Success"] = "Documento subido correctamente y enviado para revisión.";
                return RedirectToAction("Index");
            }
            catch (Exception)
            {
                TempData["Error"] = "Ocurrió un error al procesar el documento.";
                return RedirectToAction("Index");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EliminarDocumento(string tipo)
        {
            try
            {
                int idarea = HttpContext.Session.GetInt32("Area") ?? 0;
                string matricula = HttpContext.Session.GetString("Mat") ?? "";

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

                    string rutaRelativa = Path.Combine("Media", "DocumentosAlumnos", generacionFolder, carreraFolder, gradoFolder, segAdmin.Matricula, nombreArchivo);
                    string rutaFisica = Path.Combine(_env.WebRootPath, rutaRelativa);

                    if (System.IO.File.Exists(rutaFisica))
                    {
                        System.IO.File.Delete(rutaFisica);
                    }

                    db.SetNombreArchivo(segAdmin.Id_SegimientoAdmin, matricula, tipo.ToLower(), null);
                    db.SetSeguimientoAdministrativo(segAdmin.Id_SegimientoAdmin, matricula, tipo.ToLower(), 4);

                    _mongo.EliminarDocumentoAlumno(matricula, tipo);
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

        public IActionResult VerDocumento(string tipo)
        {
            int idarea = HttpContext.Session.GetInt32("Area") ?? 0;
            string matricula = HttpContext.Session.GetString("Mat") ?? "";
            var segAdmin = db.GetSeguimientoAdministrativos(idarea)
                             .FirstOrDefault(x => x.Matricula == matricula);

            if (segAdmin == null) return NotFound();

            string nombreArchivo = GetNombreArchivo(segAdmin, tipo);
            if (string.IsNullOrEmpty(nombreArchivo)) return NotFound();

            string generacionFolder = string.IsNullOrWhiteSpace(segAdmin.Año) ? "SinGeneracion" : segAdmin.Año.Replace(" ", "_");
            string carreraFolder = string.IsNullOrWhiteSpace(segAdmin.Nombre) ? "SinCarrera" : segAdmin.Nombre.Replace(" ", "_");
            string gradoFolder = string.IsNullOrWhiteSpace(segAdmin.Grado) ? "SinGrado" : segAdmin.Grado.Replace(" ", "_");

            string rutaRelativa = Path.Combine("Media", "DocumentosAlumnos", generacionFolder, carreraFolder, gradoFolder, segAdmin.Matricula, nombreArchivo);
            string rutaFisica = Path.Combine(_env.WebRootPath, rutaRelativa);

            if (!System.IO.File.Exists(rutaFisica)) return NotFound();

            return PhysicalFile(rutaFisica, "application/pdf");
        }

        private string GetNombreArchivo(SeguimientoAdministrativo segAdmin, string tipo)
        {
            return tipo.ToLower() switch
            {
                "cv" => segAdmin.cv_nombreArchivo,
                "cvig" => segAdmin.cvIG_nombreArchivo,
                "sf" => segAdmin.sf_nombreArchivo,
                "cpa" => segAdmin.cpa_nombreArchivo,
                "caa" => segAdmin.caa_nombreArchivo,
                "re" => segAdmin.re_nombreArchivo,
                "dic" => segAdmin.dic_nombreArchivo,
                "prot" => segAdmin.prot_nombreArchivo,
                "rp" => segAdmin.rp_nombreArchivo,
                "cta" => segAdmin.cta_nombreArchivo,
                _ => null
            };
        }

        private string GetEstadoDocumento(SeguimientoAdministrativo segAdmin, string tipo)
        {
            return tipo.ToLower() switch
            {
                "cv" => segAdmin.cv_estado,
                "cvig" => segAdmin.cvIG_ESTADO,
                "sf" => segAdmin.sf_estado,
                "cpa" => segAdmin.cpa_estado,
                "caa" => segAdmin.caa_estado,
                "re" => segAdmin.re_estado,
                "dic" => segAdmin.dic_estado,
                "prot" => segAdmin.prot_estado,
                "rp" => segAdmin.rp_estado,
                "cta" => segAdmin.cta_estado,
                _ => ""
            };
        }

        private async Task<string> GuardarArchivoAsync(IFormFile archivo, SeguimientoAdministrativo segAdmin, string tipo)
        {
            try
            {
                string generacionFolder = string.IsNullOrWhiteSpace(segAdmin.Año) ? "SinGeneracion" : segAdmin.Año.Replace(" ", "_");
                string carreraFolder = string.IsNullOrWhiteSpace(segAdmin.Nombre) ? "SinCarrera" : segAdmin.Nombre.Replace(" ", "_");
                string gradoFolder = string.IsNullOrWhiteSpace(segAdmin.Grado) ? "SinGrado" : segAdmin.Grado.Replace(" ", "_");

                string carpetaBase = Path.Combine(_env.WebRootPath, "Media", "DocumentosAlumnos");
                string rutaFinal = Path.Combine(carpetaBase, generacionFolder, carreraFolder, gradoFolder, segAdmin.Matricula);

                if (!Directory.Exists(rutaFinal)) Directory.CreateDirectory(rutaFinal);

                string fecha = DateTime.Now.ToString("yyyyMMdd_HHmmss");
                string nombreArchivo = $"{tipo.ToUpper()}_{fecha}{Path.GetExtension(archivo.FileName)}";
                string rutaCompleta = Path.Combine(rutaFinal, nombreArchivo);

                using (var stream = new FileStream(rutaCompleta, FileMode.Create))
                {
                    await archivo.CopyToAsync(stream);
                }

                return Path.Combine("Media", "DocumentosAlumnos", generacionFolder, carreraFolder, gradoFolder, segAdmin.Matricula, nombreArchivo);
            }
            catch { return null; }
        }

        // Métodos CRUD por defecto
        public IActionResult Details(int id) => View();
        public IActionResult Create() => View();
        [HttpPost] public IActionResult Create(IFormCollection collection) => RedirectToAction("Index");
        public IActionResult Edit(int id) => View();
        [HttpPost] public IActionResult Edit(int id, IFormCollection collection) => RedirectToAction("Index");
        public IActionResult Delete(int id) => View();
        [HttpPost] public IActionResult Delete(int id, IFormCollection collection) => RedirectToAction("Index");
    }
}