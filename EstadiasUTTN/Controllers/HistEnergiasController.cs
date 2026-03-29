using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EstadiasUTTN.Models;
using EstadiasUTTN.ViewModel;
using Rotativa;

namespace EstadiasUTTN.Controllers
{
    [CustomAuthorize(Users = "4,1014")]
    public class HistEnergiasController : Controller
    {
        DBConnection db = new DBConnection();
        List<CPA> ListaCPA = new List<CPA>();
        List<ENE_MECA> ListaENEMECA = new List<ENE_MECA>();
        List<Perfil> ListaPerfil = new List<Perfil>();
        List<Grado> ListaGrado = new List<Grado>();
        List<Grupo> ListaGrupo = new List<Grupo>();
        List<Turno> ListaTurno = new List<Turno>();
        List<Area> ListaArea = new List<Area>();
        List<Años> ListaAño = new List<Años>();
        List<Periodos> ListaPeriodo = new List<Periodos>();
        List<Usuario> ListaUsuario = new List<Usuario>();
        List<IndexAlumno> Alumnos2 = new List<IndexAlumno>();
        public HistEnergiasController()
        {
            ListaPerfil = db.GetPerfiles();
            ListaGrado = db.GetGrados();
            ListaGrupo = db.GetGrupos();
            ListaTurno = db.GetTurnos();
            ListaArea = db.GetAreas();
            ListaUsuario = db.GetUsuarios();
            ListaAño = db.GetAño();
            ListaPeriodo = db.GetPeriodo();
        }
        // GET: HistEnergias
        public ActionResult Index()
        {
            ViewBag.lAño = ListaAño;
            ViewBag.lPeriodo = ListaPeriodo;
            return View();
        }
        [HttpPost]
        public ActionResult Index(int ida, int idp)
        {
            ViewBag.lAño = ListaAño;
            ViewBag.lPeriodo = ListaPeriodo;
            ViewBag.selIda = ida;
            ViewBag.selIdp = idp;
            Session["IDA"] = ida;
            Session["IDP"] = idp;

            ListaENEMECA = db.GetHistENEMECA(ida, idp);
            return View(ListaENEMECA);
        }

        // GET: HistEnergias/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
                return RedirectToAction("Index");
            int ida = (int)System.Web.HttpContext.Current.Session["IDA"];
            int idp = (int)System.Web.HttpContext.Current.Session["IDP"];
            ListaCPA = db.GetHistCPA(ida, idp);
            ListaENEMECA = db.GetHistENEMECA(ida, idp);
            ENE_MECA cpa = ListaENEMECA.FirstOrDefault(x => x.IdCPA == id);
            ViewBag.Password = ListaUsuario.FirstOrDefault(x => x.Username == cpa.IdUsuario).Contraseña;
            if (cpa != null)
                return View(cpa);

            return RedirectToAction("Index");
        }

        public ActionResult Print()
        {
            return View(ListaENEMECA);
        }

        public ActionResult PrintPartialViewToPdf(int id)
        {
            int ida = (int)System.Web.HttpContext.Current.Session["IDA"];
            int idp = (int)System.Web.HttpContext.Current.Session["IDP"];
            ListaENEMECA = db.GetHistENEMECA(idp, ida);
            ENE_MECA cpadetails = ListaENEMECA.FirstOrDefault(e => e.IdCPA == id);
            var report = new PartialViewAsPdf("~/Views/Energias/Printv2.cshtml", cpadetails)
            {
                PageSize = Rotativa.Options.Size.Letter,
                PageMargins = new Rotativa.Options.Margins(0, 0, 0, 0)
            };
            return report;

        }
        public ActionResult Print2()
        {
            return View(ListaENEMECA);
        }

        public ActionResult PrintPartialViewToPdf2(int id)
        {
            int ida = (int)System.Web.HttpContext.Current.Session["IDA"];
            int idp = (int)System.Web.HttpContext.Current.Session["IDP"];
            ListaENEMECA = db.GetHistENEMECA(idp, ida);
            ENE_MECA cpadetails = ListaENEMECA.FirstOrDefault(e => e.IdCPA == id);
            var report = new PartialViewAsPdf("~/Views/Energias/Print2.cshtml", cpadetails)
            {
                PageSize = Rotativa.Options.Size.Letter,
                PageMargins = new Rotativa.Options.Margins(0, 0, 0, 0)
            };
            return report;

        }


        public ActionResult Print3()
        {
            return View(ListaENEMECA);
        }

        public ActionResult PrintPartialViewToPdf3(int id)
        {
            int ida = (int)System.Web.HttpContext.Current.Session["IDA"];
            int idp = (int)System.Web.HttpContext.Current.Session["IDP"];
            ListaENEMECA = db.GetHistENEMECA(idp, ida);
            ENE_MECA cpadetails = ListaENEMECA.FirstOrDefault(e => e.IdCPA == id);
            var report = new PartialViewAsPdf("~/Views/Energias/Print3.cshtml", cpadetails)
            {
                PageSize = Rotativa.Options.Size.Letter,
                PageMargins = new Rotativa.Options.Margins(0, 0, 0, 0)
            };
            return report;

        }



        public ActionResult Print4()
        {
            return View(ListaENEMECA);
        }

        public ActionResult PrintPartialViewToPdf4(int id)
        {
            int ida = (int)System.Web.HttpContext.Current.Session["IDA"];
            int idp = (int)System.Web.HttpContext.Current.Session["IDP"];
            ListaENEMECA = db.GetHistENEMECA(idp, ida);
            ENE_MECA cpadetails = ListaENEMECA.FirstOrDefault(e => e.IdCPA == id);
            var report = new PartialViewAsPdf("~/Views/Energias/Print4.cshtml", cpadetails)
            {
                PageSize = Rotativa.Options.Size.Letter,
                PageMargins = new Rotativa.Options.Margins(0, 0, 0, 0)
            };
            return report;

        }
    }
}
