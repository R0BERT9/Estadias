using EstadiasUTTN.Models;
using EstadiasUTTN.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EstadiasUTTN.Controllers
{
    [CustomAuthorize(Users = "3")]
    public class IndexAsesorAlumnoController : Controller
    {
        static List<IndexAsesorAlumno> Alumnos = new List<IndexAsesorAlumno>();
        static List<Avances> Avances = new List<Avances>();
        static List<DetallesAsesor> Detalles = new List<DetallesAsesor>();

        DBConnection db = new DBConnection();

        public IndexAsesorAlumnoController()
        {
            var usuario = System.Web.HttpContext.Current.Session["Usuario"] as Usuario;

            Alumnos = db.GetCPAAsesor(usuario.IdArea, usuario.Username, usuario.Username, usuario.IdPerfil);
            Detalles = db.GetDetallesAsesor();
        }

        // GET: CPAS
        public ActionResult Index()
        {
            foreach (IndexAsesorAlumno a in Alumnos)
            {
                a.Etapa = db.GetEtapa(a.IdIndex);
            }

            return View(Alumnos);
        }

        [HttpPost]
        public ActionResult Index(int IdIndex, int Etapa)
        {
            db.SetAsesorAlumnoEtapa(IdIndex, Etapa);
            var usuario = System.Web.HttpContext.Current.Session["Usuario"] as Usuario;

            Alumnos = db.GetCPAAsesor(usuario.IdArea, usuario.Username, usuario.Username, usuario.IdPerfil);
            foreach (IndexAsesorAlumno a in Alumnos)
            {
                a.Etapa = db.GetEtapa(a.IdIndex);
            }
            return View(Alumnos);
        }

        [HttpPost]
        public ActionResult EliminarEtapa(int IdIndex, int Etapa)
        {
            // Llamar al procedimiento almacenado para eliminar la etapa
            db.EliminarEtapa(IdIndex, Etapa);

            // Actualizar datos
            var usuario = System.Web.HttpContext.Current.Session["Usuario"] as Usuario;
            Alumnos = db.GetCPAAsesor(usuario.IdArea, usuario.Username, usuario.Username, usuario.IdPerfil);
            foreach (IndexAsesorAlumno a in Alumnos)
            {
                a.Etapa = db.GetEtapa(a.IdIndex);
            }

            return RedirectToAction("Index");
        }

        public ActionResult Details(int? id)
        {
            if (id == null)
                return RedirectToAction("Index");

            DetallesAsesor detalles = Detalles.FirstOrDefault(x => x.Id == id);
            if (detalles != null)
                return View(detalles);

            return RedirectToAction("Index");
        }
    }
}