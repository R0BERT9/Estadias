using EstadiasUTTN.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EstadiasUTTN.Controllers
{
    [CustomAuthorize(Users = "1")]
    public class AreaController : Controller
    {
        DBConnection db = new DBConnection();
        static List<Area> ListaAreas = new List<Area>();

        public AreaController()
        {
            ListaAreas = db.GetAreas();
        }

        // GET: Area
        public ActionResult Index()
        {
            return View(ListaAreas);
        }

        // GET: Area/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
                return RedirectToAction("Index");

            Area area = ListaAreas.FirstOrDefault(x => x.IdArea == id);
            if (area != null)
                return View(area);

            return RedirectToAction("Index");
        }

        // GET: Area/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Area/Create
        [HttpPost]
        public ActionResult Create(Area area)
        {
            if (ModelState.IsValid)
            {
                db.SetAreas(area, 1);
                return RedirectToAction("Index");

            }
            return View(area);
        }

        // GET: Area/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Area/Edit/5
        [HttpPost]
        public ActionResult Edit(int? id)
        {
            if (id == null) // Si el id es nulo regresa al index
                return RedirectToAction("Index");
            // Busca el Perfil en la lista y lo recupera por su id
            Area area = ListaAreas.FirstOrDefault(x => x.IdArea == id);
            if (area != null)
                return View(area);
            // Si no encuentra al Perfil regresa al index
            return RedirectToAction("Index");
        }

        // GET: Area/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) // Si el id es nulo regresa al index
                return RedirectToAction("Index");

            Area area = ListaAreas.FirstOrDefault(x => x.IdArea == id);
            if (area != null)
                return View(area);   // Muestra la vista detalles y envia el Perfil

            // Si no encuentra el Perfil regresa al index
            return RedirectToAction("Index");
        }

        // POST: Area/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, Area area)
        {
            area.IdArea = (int)id;
            db.SetAreas(area, 3);
            // Si no encuentra el Perfil regresa al index
            return RedirectToAction("Index");
        }
    }
}
