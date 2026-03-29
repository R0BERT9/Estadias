using EstadiasUTTN.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EstadiasUTTN.Controllers
{
    [CustomAuthorize(Users = "1")]
    public class TurnoController : Controller
    {

        DBConnection db = new DBConnection();
        List<Turno> ListaTurno = new List<Turno>();

        public TurnoController()
        {
            ListaTurno = db.GetTurnos();
        }

        // GET: Turno
        public ActionResult Index()
        {
            return View(ListaTurno);
        }

        // GET: Turno/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null)
                return RedirectToAction("Index");

            Turno turno = ListaTurno.FirstOrDefault(x => x.IdTurno == id);
            if (turno != null)
                return View(turno);

            return RedirectToAction("Index");
        }

        // GET: Turno/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Turno/Create
        [HttpPost]
        public ActionResult Create(Turno turno)
        {
            if (ModelState.IsValid)
            {
                db.SetTurnos(turno, 1);
                return RedirectToAction("Index");

            }
            return View(turno);
        }

        // GET: Turno/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null) // Si el id es nulo regresa al index
                return RedirectToAction("Index");
            // Busca el Perfil en la lista y lo recupera por su id
            Turno turno = ListaTurno.FirstOrDefault(x => x.IdTurno == id);
            if (turno != null)
                return View(turno);
            // Si no encuentra al Perfil regresa al index
            return RedirectToAction("Index");
        }

        // POST: Turno/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here

                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: Turno/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null) // Si el id es nulo regresa al index
                return RedirectToAction("Index");

            Turno turno = ListaTurno.FirstOrDefault(x => x.IdTurno == id);
            if (turno != null)
                return View(turno);   // Muestra la vista detalles y envia el Perfil

            // Si no encuentra el Perfil regresa al index
            return RedirectToAction("Index");
        }

        // POST: Turno/Delete/5
        [HttpPost]
        public ActionResult Delete(int? id,Turno turno)
        {
            turno.IdTurno = (int)id;
            db.SetTurnos(turno, 3);
            // Si no encuentra el Perfil regresa al index
            return RedirectToAction("Index");
        }
    }
}
