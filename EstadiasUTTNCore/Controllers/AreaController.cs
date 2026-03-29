using EstadiasUTTNCore.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace EstadiasUTTN.Controllers
{
    // Nota: El CustomAuthorize antiguo de System.Web debe comentarse o migrarse
    // [CustomAuthorize(Users = "1")]
    public class AreaController : Controller
    {
        private readonly DBConnection _db;

        // Inyectamos la conexión (Configurado en Program.cs)
        public AreaController(DBConnection db)
        {
            _db = db;
        }

        // GET: Area
        public IActionResult Index()
        {
            // Cargamos la lista fresca de la base de datos
            var listaAreas = _db.GetAreas();
            return View(listaAreas);
        }

        // GET: Area/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            var area = _db.GetAreas().FirstOrDefault(x => x.IdArea == id);
            if (area == null) return RedirectToAction(nameof(Index));

            return View(area);
        }

        // GET: Area/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Area/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Area area)
        {
            if (ModelState.IsValid)
            {
                _db.SetAreas(area, 1);
                return RedirectToAction(nameof(Index));
            }
            return View(area);
        }

        // GET: Area/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            var area = _db.GetAreas().FirstOrDefault(x => x.IdArea == id);
            if (area == null) return RedirectToAction(nameof(Index));

            return View(area);
        }

        // POST: Area/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Area area)
        {
            if (ModelState.IsValid)
            {
                _db.SetAreas(area, 2); // Opción 2 suele ser Update en tus SP
                return RedirectToAction(nameof(Index));
            }
            return View(area);
        }

        // GET: Area/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            var area = _db.GetAreas().FirstOrDefault(x => x.IdArea == id);
            if (area == null) return RedirectToAction(nameof(Index));

            return View(area);
        }

        // POST: Area/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var area = new Area { IdArea = id };
            _db.SetAreas(area, 3); // Opción 3 es Delete
            return RedirectToAction(nameof(Index));
        }
    }
}