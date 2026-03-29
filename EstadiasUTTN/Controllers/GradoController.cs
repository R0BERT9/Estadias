using EstadiasUTTN.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EstadiasUTTN.Controllers
{
    [CustomAuthorize(Users = "1")]
    public class GradoController : Controller
    {
        DBConnection db = new DBConnection();
        static List<Grado> ListaGrados = new List<Grado>();

        public GradoController()
        {
            ListaGrados = db.GetGrados();
        }

        // GET: Grado
        public ActionResult Index()
        {
            return View(ListaGrados);
        }

        // GET: Grado/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
                return RedirectToAction("Index");

            Grado grado = ListaGrados.FirstOrDefault(x => x.IdGrado == id);
            if (grado != null)
                return View(grado);

            return RedirectToAction("Index");
        }

        // GET: Grado/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Grado/Create
        [HttpPost]
        public ActionResult Create(Grado grado)
        {
            
            if (ModelState.IsValid)
            {
                db.SetGrados(grado, 1);
                return RedirectToAction("Index");

            }
                return View(grado);
            
        }

        // GET: Grado/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) // Si el id es nulo regresa al index
                return RedirectToAction("Index");
            // Busca el Perfil en la lista y lo recupera por su id
            Grado grado = ListaGrados.FirstOrDefault(x => x.IdGrado == id);
            if (grado != null)
                return View(grado);
            // Si no encuentra al Perfil regresa al index
            return RedirectToAction("Index");
        }

        // POST: Grado/Edit/5
        [HttpPost]
        public ActionResult Edit(Grado grado)
        {
            if (ModelState.IsValid)
            {

                db.SetGrados(grado, 2);
                return RedirectToAction("Index");
            }

            return View(grado);
        }

        // GET: Grado/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) // Si el id es nulo regresa al index
                return RedirectToAction("Index");

            Grado grado = ListaGrados.FirstOrDefault(x => x.IdGrado == id);
            if (grado != null)
                return View(grado);   // Muestra la vista detalles y envia el Perfil

            // Si no encuentra el Perfil regresa al index
            return RedirectToAction("Index");
        }

        // POST: Grado/Delete/5
        [HttpPost]
        public ActionResult Delete(int? id, Grado grado)
        {
            grado.IdGrado = (int)id;
            db.SetGrados(grado, 3);
            // Si no encuentra el Perfil regresa al index
            return RedirectToAction("Index");
        }
    }
}
