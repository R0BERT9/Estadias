using EstadiasUTTN.Models;
using EstadiasUTTN.ViewModel;
using Rotativa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EstadiasUTTN.Controllers
{
    [CustomAuthorize(Users = "1, 2")]
    public class PDFController : Controller
    {

        DBConnection db = new DBConnection();
        List<CPA> ListaCPA = new List<CPA>();
        List<PDF> ListaPDF = new List<PDF>();
        List<Perfil> ListaPerfil = new List<Perfil>();
        List<Grado> ListaGrado = new List<Grado>();
        List<Grupo> ListaGrupo = new List<Grupo>();
        List<Turno> ListaTurno = new List<Turno>();
        List<Area> ListaArea = new List<Area>();
        List<Usuario> ListaUsuario = new List<Usuario>();

        public PDFController()
        {
            ListaPDF = db.GetIndex2();
            ListaGrado = db.GetGrados();
            ListaGrupo = db.GetGrupos();
            ListaTurno = db.GetTurnos();
            ListaArea = db.GetAreas();
            ListaUsuario = db.GetUsuarios();
        }

        public ActionResult ConvertToPDF()
        {

            var a = new ActionAsPdf("Print") { FileName = "Carta_De_Presentacion.pdf" };
            a.Cookies = Request.Cookies.AllKeys.ToDictionary(k => k, k => Request.Cookies[k].Value);
            a.FormsAuthenticationCookieName = System.Web.Security.FormsAuthentication.FormsCookieName;
            a.CustomSwitches = "--load-error-handling ignore";
            return a;

        }

        public ActionResult Print()
        {
            return View(ListaPDF);
        }

        public ActionResult PrintPartialViewToPdf(int id)
        {

            PDF cpa = ListaPDF.FirstOrDefault(e => e.IdCPA == id);
            var report = new PartialViewAsPdf("~/Views/PDF/Print.cshtml", cpa);
            return report;

        }

    }
}
