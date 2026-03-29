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
    public class HistTIController : Controller
    {
        DBConnection db = new DBConnection();
        List<CPA> ListaCPA = new List<CPA>();
        List<TI> ListaTI = new List<TI>();
        List<Perfil> ListaPerfil = new List<Perfil>();
        List<Grado> ListaGrado = new List<Grado>();
        List<Grupo> ListaGrupo = new List<Grupo>();
        List<Turno> ListaTurno = new List<Turno>();
        List<Area> ListaArea = new List<Area>();
        List<Años> ListaAño = new List<Años>();
        List<Periodos> ListaPeriodo = new List<Periodos>();
        List<Usuario> ListaUsuario = new List<Usuario>();
        List<IndexAlumno> Alumnos2 = new List<IndexAlumno>();

        public HistTIController()
        {
            //int cmonth = DateTime.Now.Month;
            //int cyear = DateTime.Now.Year;
            //int prevperiod = cmonth < 5 ? 3 : cmonth < 9 ? 1 : 2;
            //int cy = prevperiod == 3 ? cyear - 2020 - 1 : cyear - 2020;
            //ListaCPA = db.GetCPA();
            //ListaTI = db.GetHistTI(prevperiod, cy);
            ListaPerfil = db.GetPerfiles();
            ListaGrado = db.GetGrados();
            ListaGrupo = db.GetGrupos();
            ListaTurno = db.GetTurnos();
            ListaArea = db.GetAreas();
            ListaUsuario = db.GetUsuarios();
            ListaAño = db.GetAño();
            ListaPeriodo = db.GetPeriodo();
            //Alumnos2 = db.GetAvanceAlumno((int)System.Web.HttpContext.Current.Session["Usuario"]);
        }
        // GET: HistTI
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

            ListaTI = db.GetHistTI(ida, idp);
            return View(ListaTI);
        }

        // GET: TI/Details/5
        public ActionResult Details(int? id)
        {

            if (id == null)
                return RedirectToAction("Index");
            int ida = (int)System.Web.HttpContext.Current.Session["IDA"];
            int idp = (int)System.Web.HttpContext.Current.Session["IDP"];
            ListaCPA = db.GetHistCPA(ida, idp);
            ListaTI = db.GetHistTI(ida, idp);
            TI cpa = ListaTI.FirstOrDefault(x => x.IdCPA == id);
            ViewBag.Password = ListaUsuario.FirstOrDefault(x => x.Username == cpa.IdUsuario).Contraseña;
            if (cpa != null)
                return View(cpa);

            return RedirectToAction("Index");
        }

        public ActionResult Print()
        {
            return View(ListaTI);
        }

        public ActionResult PrintPartialViewToPdf(int id)
        {
            int ida = (int)System.Web.HttpContext.Current.Session["IDA"];
            int idp = (int)System.Web.HttpContext.Current.Session["IDP"];
            ListaTI = db.GetHistTI(idp, ida);
            TI cpadetails = ListaTI.FirstOrDefault(e => e.IdCPA == id);
            var report = new PartialViewAsPdf("~/Views/TI/Printv2.cshtml", cpadetails)
            {
                PageSize = Rotativa.Options.Size.Letter,
                PageMargins = new Rotativa.Options.Margins(0, 0, 0, 0)
            };
            return report;

        }
        public ActionResult Print2()
        {
            return View(ListaTI);
        }

        public ActionResult PrintPartialViewToPdf2(int id)
        {
            int ida = (int)System.Web.HttpContext.Current.Session["IDA"];
            int idp = (int)System.Web.HttpContext.Current.Session["IDP"];
            ListaTI = db.GetHistTI(idp, ida);
            TI cpadetails = ListaTI.FirstOrDefault(e => e.IdCPA == id);
            var report = new PartialViewAsPdf("~/Views/TI/Print2.cshtml", cpadetails)
            {
                PageSize = Rotativa.Options.Size.Letter,
                PageMargins = new Rotativa.Options.Margins(0, 0, 0, 0)
            };
            return report;

        }


        public ActionResult Print3()
        {
            return View(ListaTI);
        }

        public ActionResult PrintPartialViewToPdf3(int id)
        {
            int ida = (int)System.Web.HttpContext.Current.Session["IDA"];
            int idp = (int)System.Web.HttpContext.Current.Session["IDP"];
            ListaTI = db.GetHistTI(idp, ida);
            TI cpadetails = ListaTI.FirstOrDefault(e => e.IdCPA == id);
            var report = new PartialViewAsPdf("~/Views/TI/Print3.cshtml", cpadetails)
            {
                PageSize = Rotativa.Options.Size.Letter,
                PageMargins = new Rotativa.Options.Margins(0, 0, 0, 0)
            };
            return report;

        }



        public ActionResult Print4()
        {
            return View(ListaTI);
        }

        public ActionResult PrintPartialViewToPdf4(int id)
        {
            int ida = (int)System.Web.HttpContext.Current.Session["IDA"];
            int idp = (int)System.Web.HttpContext.Current.Session["IDP"];
            ListaTI = db.GetHistTI(idp, ida);
            TI cpadetails = ListaTI.FirstOrDefault(e => e.IdCPA == id);
            var report = new PartialViewAsPdf("~/Views/TI/Print4.cshtml", cpadetails)
            {
                PageSize = Rotativa.Options.Size.Letter,
                PageMargins = new Rotativa.Options.Margins(0, 0, 0, 0)
            };
            return report;

        }
    }
}
