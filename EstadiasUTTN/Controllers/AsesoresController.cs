using EstadiasUTTN.Models;
using ProyectoIntegracion.Models.GestionUsuarios;
using System;
using System.Collections.Generic;
using System.Data.SqlClient;
using System.Data;
using System.Linq;
using System.Web;
using System.Web.Mvc;


namespace EstadiasUTTN.Controllers
{
    [CustomAuthorize(Users = "1,4,1014")]
    public class AsesoresController : Controller
    {
        static List<Asesor> Asesores = new List<Asesor>();
        static List<Carrera> Carreras = new List<Carrera>();
        static List<Seguimiento> ListaSeguimientos = new List<Seguimiento>();
        DBConnection db = new DBConnection();

        public AsesoresController()
        {
            int? rol = System.Web.HttpContext.Current.Session["IdPerfil"] as int?;
            if (rol.HasValue && rol.Value == 1)
            {
                Asesores = db.GetAsesor(); //Ahora el rol de admin puede ver los registros, sin eso del -1
            }
            else if (System.Web.HttpContext.Current.Session["Area"] != null)
            {
                Asesores = db.GetAsesor((int)System.Web.HttpContext.Current.Session["Area"]);
                ListaSeguimientos = db.GetSeguimiento((int)System.Web.HttpContext.Current.Session["Area"]);
            }
            else
            {
                ListaSeguimientos = new List<Seguimiento>();
            }
            Carreras = db.GetCarrera();
        }
        public ActionResult Index(string search = null)
        {
            var asesores = Asesores;

            if (!string.IsNullOrEmpty(search))
            {
                asesores = asesores
                    .Where(a => a.Nombre.IndexOf(search, StringComparison.OrdinalIgnoreCase) >= 0)
                    .ToList();
            }
            ViewBag.Carreras = Carreras;
            ViewBag.Search = search;
            return View(asesores);
        }

        public ActionResult Create()
        {
            ViewBag.Carreras = Carreras;
            int? areaSesion = System.Web.HttpContext.Current.Session["Area"] as int?;
            int? perfilSesion = System.Web.HttpContext.Current.Session["IdPerfil"] as int?;
            if (perfilSesion.HasValue)
            {
                ViewBag.PerfilSesion = perfilSesion.Value;
            }
            if (perfilSesion == 4 && areaSesion.HasValue)
            {
                ViewBag.AreaSesion = areaSesion.Value;
            }
            using (var db = new usuarios_model_db())
            {
                ViewBag.CorreosDocentes = db.Docentes
                    .Where(d => d.Autorizado && d.Habilitado)
                    .OrderBy(d => d.CorreoElectronico)
                    .Select(d => d.CorreoElectronico)
                    .ToList();
            }
            return View();
        }


        [HttpPost]
        public ActionResult Create(Asesor asesor)
        {
            ViewBag.Carreras = Carreras;
            int? areaSesion = System.Web.HttpContext.Current.Session["Area"] as int?;
            int? perfilSesion = System.Web.HttpContext.Current.Session["IdPerfil"] as int?;
            if (perfilSesion.HasValue)
            {
                ViewBag.PerfilSesion = perfilSesion.Value;
            }
            if (perfilSesion == 4 && areaSesion.HasValue)
            {
                asesor.IdArea = areaSesion.Value;
                ViewBag.AreaSesion = areaSesion.Value;
            }
            using (var dbu = new usuarios_model_db())
            {
                ViewBag.CorreosDocentes = dbu.Docentes
                    .Where(d => d.Autorizado && d.Habilitado)
                    .Select(d => d.CorreoElectronico)
                    .ToList();

                var docente = dbu.Docentes
                    .FirstOrDefault(d => d.CorreoElectronico == asesor.CorreoElectronico && d.Autorizado && d.Habilitado);

                // Validación en Asesores para evitar duplicados por correo electrónico y área
                var db = new DBConnection();
                var asesores = db.GetAsesor();
                var existeCorreoArea = asesores.Any(a =>
                    a.CorreoElectronico != null && asesor.CorreoElectronico != null &&
                    a.CorreoElectronico.Trim().ToLower() == asesor.CorreoElectronico.Trim().ToLower() &&
                    a.IdArea == asesor.IdArea
                );
                if (existeCorreoArea)
                {
                    ModelState.AddModelError("", "Ya existe un asesor con ese correo electrónico en el área seleccionada.");
                    return View(asesor);
                }

                if (docente != null && ModelState.IsValid)
                {
                    int resultado = db.SetAsesor(asesor, 1); // 1 para insertar

                    if (resultado == 1)
                    {
                        return RedirectToAction("Index");
                    }
                    else
                    {
                        ModelState.AddModelError("", "Error al guardar el asesor.");
                    }
                }
                else if (docente == null)
                {
                    ModelState.AddModelError("", "No se encontró un docente autorizado y habilitado con ese correo.");
                }
            }
            return View(asesor);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null)
                return RedirectToAction("Index");

            Asesor asesor = Asesores.FirstOrDefault(x => x.IdAsesor == id);
            ViewBag.Carreras = Carreras;

            if (asesor != null)

                return View(asesor);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult Edit(Asesor asesor)
        {
            Carreras = db.GetCarrera();
            if (ModelState.IsValid)
            {
                db.SetAsesor(asesor, 2);
                return RedirectToAction("Index");
            }
            return View(asesor);
        }
        public ActionResult Delete(int? id)
        {
            if (id == null)
                return RedirectToAction("Index");

            Asesor asesor = Asesores.FirstOrDefault(x => x.IdAsesor == id);
            if (asesor != null)

                return View(asesor);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult Delete(int? id, Asesor asesor)
        {
            if (id == null)
                return RedirectToAction("Index");
            asesor = Asesores.FirstOrDefault(x => x.IdAsesor == id);
            db.SetAsesor(asesor, 3); // Elimina asesor en tabla Asesores

            // Deshabilita el usuario relacionado en Usuario1
            if (asesor != null && !string.IsNullOrEmpty(asesor.CorreoElectronico))
            {
                db.DeshabilitarUsuarioPorAsesor(asesor.CorreoElectronico, 3, asesor.IdArea);
            }
            TempData["DeleteSuccess"] = "El asesor academico ha sido eliminado.";
            return RedirectToAction("Index");

        }

        public JsonResult BuscarDocentePorCorreo(string correo)
        {
            using (var db = new usuarios_model_db())
            {
                var docente = db.Docentes
                    .FirstOrDefault(d => d.CorreoElectronico == correo && d.Autorizado && d.Habilitado);

                string microsoftIdentifier = null;
                if (docente != null)
                {
                    using (var conn = new System.Data.SqlClient.SqlConnection(System.Configuration.ConfigurationManager.ConnectionStrings["usuarios_model_db"].ConnectionString))
                    {
                        string sql = "SELECT MicrosoftIdentifier FROM Docentes WHERE CorreoElectronico = @correo AND MicrosoftIdentifier IS NOT NULL";
                        var cmd = new System.Data.SqlClient.SqlCommand(sql, conn);
                        cmd.Parameters.AddWithValue("@correo", correo);
                        conn.Open();
                        var result = cmd.ExecuteScalar();
                        if (result != null && result != DBNull.Value)
                        {
                            microsoftIdentifier = result.ToString();
                        }
                        conn.Close();
                    }

                    return Json(new
                    {
                        success = true,
                        nombre = docente.Nombre,
                        paterno = docente.ApellidoPaterno,
                        materno = docente.ApellidoMaterno,
                        telefono = docente.NumeroEmpleado, // O el campo correcto para teléfono si lo tienes
                        microsoftIdentifier = microsoftIdentifier
                    }, JsonRequestBehavior.AllowGet);
                }
                else
                {
                    return Json(new { success = false }, JsonRequestBehavior.AllowGet);
                }
            }
        }
    }
}