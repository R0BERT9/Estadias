using EstadiasUTTNCore.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EstadiasUTTNCore.Controllers
{
    // [CustomAuthorize(Users = "1")]
    public class TurnoController : Controller
    {
        private readonly DBConnection db;

        // Migración: Inyección de dependencias
        public TurnoController(DBConnection _db)
        {
            db = _db;
        }

        // GET: Turno
        public IActionResult Index()
        {
            var listaTurno = db.GetTurnos() ?? new List<Turno>();
            return View(listaTurno);
        }

        // GET: Turno/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            var turno = db.GetTurnos().FirstOrDefault(x => x.IdTurno == id);
            if (turno != null) return View(turno);

            return RedirectToAction(nameof(Index));
        }

        // GET: Turno/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Turno/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Turno turno)
        {
            if (ModelState.IsValid)
            {
                db.SetTurnos(turno, 1);
                return RedirectToAction(nameof(Index));
            }
            return View(turno);
        }

        // GET: Turno/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            var turno = db.GetTurnos().FirstOrDefault(x => x.IdTurno == id);
            if (turno != null) return View(turno);

            return RedirectToAction(nameof(Index));
        }

        // POST: Turno/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Turno turno)
        {
            if (ModelState.IsValid)
            {
                // Usamos la operación 2 para actualización según tu lógica de DB
                db.SetTurnos(turno, 2);
                return RedirectToAction(nameof(Index));
            }
            return View(turno);
        }

        // GET: Turno/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            var turno = db.GetTurnos().FirstOrDefault(x => x.IdTurno == id);
            if (turno != null) return View(turno);

            return RedirectToAction(nameof(Index));
        }

        // POST: Turno/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            var turno = new Turno { IdTurno = id.Value };
            db.SetTurnos(turno, 3);

            return RedirectToAction(nameof(Index));
        }
    }
}