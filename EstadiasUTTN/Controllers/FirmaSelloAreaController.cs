using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EstadiasUTTN.Models;
using System.IO;

namespace EstadiasUTTN.Controllers
{
    [CustomAuthorize(Users = "1")]
    public class FirmaSelloAreaController : Controller
    {
        private readonly DBConnection db = new DBConnection();
        private readonly List<Carrera> ListaCarrera;

        public FirmaSelloAreaController()
        {
            ListaCarrera = (db.GetCarrera() ?? new List<Carrera>())
                .Where(c => !string.Equals(c.Area, "Vinculación", StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        // ================== INDEX ==================
        public ActionResult Index()
        {
            var configuraciones = db.GetFirmasSellosArea() ?? new List<FirmaSelloArea>();
            ViewBag.Carreras = ListaCarrera;
            return View(configuraciones);
        }

        // ================== OBTENER POR ÁREA ==================
        public JsonResult ObtenerPorArea(int idArea)
        {
            var f = db.GetFirmaSelloAreaByIdArea(idArea);

            if (f == null)
            {
                return Json(null, JsonRequestBehavior.AllowGet);
            }

            // Buscar nombre de area
            var carrera = ListaCarrera.FirstOrDefault(c => c.IdArea == f.IdArea);
            string nombreArea = carrera != null ? carrera.Area : f.IdArea.ToString();

            string rutaFirmaWeb = string.IsNullOrEmpty(f.RutaFirma)
                ? null
                : Url.Content(f.RutaFirma) + "?v=" + f.UltimaModificacion.Ticks;

            string rutaSelloWeb = string.IsNullOrEmpty(f.RutaSello)
                ? null
                : Url.Content(f.RutaSello) + "?v=" + f.UltimaModificacion.Ticks;


            return Json(new
            {
                f.IdFirmaSello,
                f.IdArea,
                NombreArea = nombreArea,
                f.RutaFirma,
                f.RutaSello,
                RutaFirmaWeb = rutaFirmaWeb,
                RutaSelloWeb = rutaSelloWeb,
                f.FirmaTop,
                f.FirmaLeft,
                f.FirmaHeight,
                f.SelloTop,
                f.SelloLeft,
                f.SelloHeight,
                f.Activo
            }, JsonRequestBehavior.AllowGet);
        }



        // ================== GUARDAR ==================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Guardar(
            FirmaSelloArea model,
            HttpPostedFileBase archivoFirma,
            HttpPostedFileBase archivoSello)
        {
            // 1) Normalizar checkbox "Activo"
            bool activo = !string.IsNullOrEmpty(Request.Form["Activo"]);
            model.Activo = activo;

            // 2) Traer configuraciones existentes (las usaremos varias veces)
            var configuraciones = db.GetFirmasSellosArea() ?? new List<FirmaSelloArea>();

            // 3) Regla: sólo una configuración por carrera (IdArea)
            if (model.IdFirmaSello == 0) // NUEVO
            {
                var yaExisteParaCarrera = configuraciones
                    .FirstOrDefault(x => x.IdArea == model.IdArea);

                if (yaExisteParaCarrera != null)
                {
                    ViewBag.Carreras = ListaCarrera;
                    TempData["Error"] = "Ya existe una configuración de firma y sello para esta carrera. "
                                       + "Por favor utiliza la opción 'Editar'.";
                    return View("Index", configuraciones);
                }
            }

            // 4) Buscar, si aplica, el registro existente (para conservar rutas)
            FirmaSelloArea existente = null;
            if (model.IdFirmaSello > 0)
            {
                existente = configuraciones
                    .FirstOrDefault(x => x.IdFirmaSello == model.IdFirmaSello);
            }

            // 🔹 4.1) Validar que los archivos nuevos sean PNG
            bool firmaNueva = (archivoFirma != null && archivoFirma.ContentLength > 0);
            bool selloNuevo = (archivoSello != null && archivoSello.ContentLength > 0);

            if (firmaNueva && !EsPngValido(archivoFirma))
            {
                TempData["ModalError"] = "La imagen de firma debe ser un archivo PNG.";
                TempData["ModalEsEdicion"] = (model.IdFirmaSello > 0);
                TempData["ModalIdArea"] = model.IdArea;
                return RedirectToAction("Index");
            }

            if (selloNuevo && !EsPngValido(archivoSello))
            {
                TempData["ModalError"] = "La imagen de sello debe ser un archivo PNG.";
                TempData["ModalEsEdicion"] = (model.IdFirmaSello > 0);
                TempData["ModalIdArea"] = model.IdArea;
                return RedirectToAction("Index");
            }

            // 5) Preparar carpetas donde se guardan las imágenes
            string baseFolder = Server.MapPath("~/images/FirmasSellos");
            if (!Directory.Exists(baseFolder))
                Directory.CreateDirectory(baseFolder);

            string areaFolder = Path.Combine(baseFolder, model.IdArea.ToString());
            if (!Directory.Exists(areaFolder))
                Directory.CreateDirectory(areaFolder);

            // 6) Firma
            if (archivoFirma != null && archivoFirma.ContentLength > 0)
            {
                string ext = Path.GetExtension(archivoFirma.FileName);
                string fileName = "firma_" + model.IdArea + ext;
                string fullPath = Path.Combine(areaFolder, fileName);

                archivoFirma.SaveAs(fullPath);
                model.RutaFirma = $"~/images/FirmasSellos/{model.IdArea}/{fileName}";
            }
            else if (existente != null)
            {
                // Editando sin subir nueva firma → conservar la anterior
                model.RutaFirma = existente.RutaFirma;
            }

            // 7) Sello
            if (archivoSello != null && archivoSello.ContentLength > 0)
            {
                string ext = Path.GetExtension(archivoSello.FileName);
                string fileName = "sello_" + model.IdArea + ext;
                string fullPath = Path.Combine(areaFolder, fileName);

                archivoSello.SaveAs(fullPath);
                model.RutaSello = $"~/images/FirmasSellos/{model.IdArea}/{fileName}";
            }
            else if (existente != null)
            {
                // Editando sin subir nuevo sello → conservar el anterior
                model.RutaSello = existente.RutaSello;
            }

            // 8) Validación final: NO permitir guardar si falta firma o sello
            if (string.IsNullOrEmpty(model.RutaFirma) || string.IsNullOrEmpty(model.RutaSello))
            {
                // Mensaje más claro dependiendo de si es nuevo o edición
                TempData["ModalError"] = (model.IdFirmaSello == 0)
                    ? "Debes seleccionar una imagen de firma y una imagen de sello para crear la configuración."
                    : "La configuración debe tener una imagen de firma y una de sello. "
                      + "Si quieres quitar una imagen, primero sube la nueva.";

                // Info extra para saber si era edición y qué área
                TempData["ModalEsEdicion"] = (model.IdFirmaSello > 0);
                TempData["ModalIdArea"] = model.IdArea;

                // Volvemos al Index (PRG) y el JS se encargará de abrir el modal con el mensaje
                return RedirectToAction("Index");
            }

            // 9) Auditoría
            model.UltimaModificacion = DateTime.Now;
            model.UsuarioModifico = ObtenerUsuarioActual() ?? "MASTER";

            // 10) Guardar en BD
            db.SaveFirmaSelloArea(model);

            TempData["Mensaje"] = "Configuración guardada.";
            return RedirectToAction("Index");
        }



        // ================== DESACTIVAR ==================
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Desactivar(int id)
        {
            var lista = db.GetFirmasSellosArea() ?? new List<FirmaSelloArea>();
            var modelo = lista.FirstOrDefault(f => f.IdFirmaSello == id);

            if (modelo == null)
                return RedirectToAction("Index");

            modelo.Activo = false;
            modelo.UltimaModificacion = DateTime.Now;
            modelo.UsuarioModifico = ObtenerUsuarioActual() ?? "MASTER";

            db.SaveFirmaSelloArea(modelo);

            TempData["Mensaje"] = "Configuración desactivada.";
            return RedirectToAction("Index");
        }

        // ================== AUDITORÍA ==================
        private string ObtenerUsuarioActual()
        {
            try
            {
                // Si ya existe un Username directo en sesión, úsalo
                if (Session["Username"] != null)
                    return Session["Username"].ToString();

                // Si existe el objeto Usuario en sesión
                if (Session["Usuario"] != null)
                {
                    var obj = Session["Usuario"];

                    // Si es string, lo devolvemos
                    if (obj is string s)
                        return s;

                    // Si es un objeto Usuario, tomamos sus datos
                    var u = obj as Usuario;
                    if (u != null)
                    {
                        // Si tiene perfil MASTER
                        if (u.IdPerfil == 1 || u.IdPerfil == 1014)
                            return "MASTER";

                        // Nombre completo
                        string nombreCompleto = $"{u.Nombre} {u.Paterno} {u.Materno}".Trim();
                        return nombreCompleto;
                    }

                    // Fallback por si estuviera guardado raro
                    return obj.ToString();
                }
            }
            catch
            {
                // en caso de error ignoramos y devolvemos null
            }

            return null;
        }


        // ================== VALIDACIÓN PNG ==================  🔹
        private bool EsPngValido(HttpPostedFileBase file)
        {
            if (file == null || file.ContentLength <= 0)
                return false;

            var ext = Path.GetExtension(file.FileName);
            if (string.IsNullOrEmpty(ext))
                return false;

            ext = ext.ToLowerInvariant();
            if (ext != ".png")
                return false;

            // Algunos navegadores pueden usar "image/png" o "image/x-png"
            var contentType = (file.ContentType ?? "").ToLowerInvariant();
            if (!(contentType == "image/png" || contentType == "image/x-png"))
                return false;

            return true;
        }
    }
}