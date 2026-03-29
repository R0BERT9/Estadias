using EstadiasUTTN.Models;
using EstadiasUTTN.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EstadiasUTTN.Controllers
{
    public class CPADetailsAlumnoController : Controller
    {
        // GET: CPADetailsAlumno
        

        DBConnection db = new DBConnection();

        List<IndexVM> ListaCPAS = new List<IndexVM>();
        List<Usuario> ListaUsuario = new List<Usuario>();
        List<Usuario> ListaUsuario2 = new List<Usuario>();

        public CPADetailsAlumnoController()
        {
            ListaCPAS = db.GetCPADetails((int)System.Web.HttpContext.Current.Session["Area"]);
            ListaUsuario = db.GetUsuarios2();
            ListaUsuario2 = db.GetUsuarios3();
        }

        // GET: CPA
        public ActionResult Index()
        {
            return View(ListaCPAS);
        }

        //// GET: CPA/Details/5
        //public ActionResult Details(int id)
        //{
        //    return View();
        //}

        public ActionResult Details(int? id)
        {
            if (id == null)
                return RedirectToAction("Index");

            IndexVM cpa = ListaCPAS.FirstOrDefault(x => x.IdCPA == id);
            if (cpa != null)
                return View(cpa);
            return RedirectToAction("Index");
        }
    }
}
