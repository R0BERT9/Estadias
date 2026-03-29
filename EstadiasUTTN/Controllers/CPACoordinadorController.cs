//using EstadiasUTTN.Models;
//using EstadiasUTTN.ViewModel;
//using Rotativa;
//using System;
//using System.Collections.Generic;
//using System.IO;
//using System.Linq;
//using System.Web;
//using System.Web.Mvc;

//namespace EstadiasUTTN.Controllers
//{
//    [CustomAuthorize(Users = "4")]
//    public class CPACoordinadorController : Controller
//    {
//        DBConnection db = new DBConnection();
//        List<CPA> ListaCPA = new List<CPA>();
//        List<IndexVM> ListaCPADetails = new List<IndexVM>();
//        List<Perfil> ListaPerfil = new List<Perfil>();
//        List<Grado> ListaGrado = new List<Grado>();
//        List<Grupo> ListaGrupo = new List<Grupo>();
//        List<Turno> ListaTurno = new List<Turno>();
//        List<Area> ListaArea = new List<Area>();
//        List<Usuario> ListaUsuario = new List<Usuario>();

//        public CPACoordinadorController()
//        {
//            ListaCPA = db.GetCPA((int)System.Web.HttpContext.Current.Session["Area"]);
//            //ListaCPA2 = db.GetCPA2();
//            ListaCPADetails = db.GetCPADetails((int)System.Web.HttpContext.Current.Session["Area"]);
//            ListaPerfil = db.GetPerfiles();
//            ListaGrado = db.GetGrados();
//            ListaGrupo = db.GetGrupos();
//            ListaTurno = db.GetTurnos();
//            ListaArea = db.GetAreas();
//            ListaUsuario = db.GetUsuarios();
//        }

//        // GET: CPADetailsModels
//        public ActionResult Index()
//        {
//            foreach (CPA a in ListaCPA)
//            {
//                //a.Asesor = ListaAsesores.FirstOrDefault(x => x.IdAsesor == a.IdAsesor);
//                a.Area = ListaArea.FirstOrDefault(x => x.IdArea == a.IdArea);
//                a.Grado = ListaGrado.FirstOrDefault(x => x.IdGrado == a.IdGrado);
//                a.Grupo = ListaGrupo.FirstOrDefault(x => x.IdGrupo == a.IdGrupo);
//                a.Turno = ListaTurno.FirstOrDefault(x => x.IdTurno == a.IdTurno);

//            }

//            return View(ListaCPA);
//        }

//        // GET: CPADetailsModels/Details/5
//        public ActionResult Details(int? id)
//        {
//            if (id == null)
//                return RedirectToAction("Index");

//            CPA cpa = ListaCPA.FirstOrDefault(x => x.IdCPA == id);
//            if (cpa != null)
//            {
//                cpa.Area = ListaArea.FirstOrDefault(x => x.IdArea == cpa.IdArea);
//                cpa.Grado = ListaGrado.FirstOrDefault(x => x.IdGrado == cpa.IdGrado);
//                cpa.Grupo = ListaGrupo.FirstOrDefault(x => x.IdGrupo == cpa.IdGrupo);
//                cpa.Turno = ListaTurno.FirstOrDefault(x => x.IdTurno == cpa.IdTurno);
//                return View(cpa);
//            }
               

//            return RedirectToAction("Index");
//        }

//        public ActionResult Edit(int? id)
//        {
//            if (id == null) // Si el id es nulo regresa al index
//                return RedirectToAction("Index");

//            // Busca el usuario en la lista y lo recupera por su id
//            CPA cpa = ListaCPA.FirstOrDefault(x => x.IdCPA == id);
//            ViewBag.Area = ListaArea;
//            ViewBag.Grado = ListaGrado;
//            ViewBag.Grupo = ListaGrupo;
//            ViewBag.Turno = ListaTurno;
//            ViewBag.Usuario = ListaUsuario;

//            if (cpa != null)
//                return View(cpa);
//            // Si no encuentra al usuario regresa al index
//            return RedirectToAction("Index");
//        }

//        // POST: CPA/Edit/5
//        [HttpPost]
//        public ActionResult Edit(CPA cpa)
//        {
//            ListaCPA = db.GetCPA();
//            if (ModelState.IsValid)
//            {
//                db.SetCPA(cpa, 2);
//                return RedirectToAction("Index");
//            }
//            // Si los datos no son correctos regresa al formulario de Edit
//            return View(cpa);
//        }

//        // GET: CPA/Delete/5
//        public ActionResult Delete(int? id)
//        {
//            if (id == null)
//                return RedirectToAction("Index");

//            CPA cpa = ListaCPA.FirstOrDefault(x => x.IdCPA == id);
//            if (cpa != null)

//                return View(cpa);
//            return RedirectToAction("Index");

//        }

//        // POST: CPA/Delete/5
//        [HttpPost]
//        public ActionResult Delete(int? id, CPA cpa)
//        {
//            if (id == null)
//                return RedirectToAction("Index");
//            cpa = ListaCPA.FirstOrDefault(x => x.IdCPA == id);
//            db.SetCPA(cpa, 3);
//            TempData["DeleteSuccess"] = "La carta de presentacion ha sido eliminada.";
//            return RedirectToAction("Index");
//        }

//        public ActionResult Print()
//        {
//            return View(ListaCPA);
//        }

//        public ActionResult PrintPartialViewToPdf(int id)
//        {

//            CPA cpadetails = ListaCPA.FirstOrDefault(e => e.IdCPA == id);
//            var report = new PartialViewAsPdf("~/Views/CPACoordinador/Print.cshtml", cpadetails);
//            return report;

//        }
//        public ActionResult Print2()
//        {
//            return View(ListaCPA);
//        }

//        public ActionResult PrintPartialViewToPdf2(int id)
//        {

//            CPA cpadetails = ListaCPA.FirstOrDefault(e => e.IdCPA == id);
//            var report = new PartialViewAsPdf("~/Views/CPACoordinador/Print2.cshtml", cpadetails);
//            return report;

//        }

//    }
//}
