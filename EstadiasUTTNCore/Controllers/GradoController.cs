using EstadiasUTTNCore.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace EstadiasUTTNCore.Controllers
{
    // [CustomAuthorize(Users = "1")] // Comentado hasta migrar seguridad
    public class GradoController : Controller
    {
        private readonly DBConnection _db;

        // Inyectamos la conexión correctamente
        public GradoController(DBConnection db)
        {
            _db = db;
        }

        // GET: Grado
        public IActionResult Index()
        {
            // Consultamos la base de datos directamente para tener datos frescos
            var listaGrados = _db.GetGrados();
            return View(listaGrados);
        }

        // GET: Grado/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            var grado = _db.GetGrados().FirstOrDefault(x => x.IdGrado == id);
            if (grado == null) return RedirectToAction(nameof(Index));

            return View(grado);
        }

        // GET: Grado/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Grado/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Grado grado)
        {
            if (ModelState.IsValid)
            {
                _db.SetGrados(grado, 1); // 1 = Insertar
                return RedirectToAction(nameof(Index));
            }
            return View(grado);
        }

        // GET: Grado/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            var grado = _db.GetGrados().FirstOrDefault(x => x.IdGrado == id);
            if (grado == null) return RedirectToAction(nameof(Index));

            return View(grado);
        }

        // POST: Grado/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Grado grado)
        {
            if (ModelState.IsValid)
            {
                _db.SetGrados(grado, 2); // 2 = Actualizar
                return RedirectToAction(nameof(Index));
            }
            return View(grado);
        }

        // GET: Grado/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            var grado = _db.GetGrados().FirstOrDefault(x => x.IdGrado == id);
            if (grado == null) return RedirectToAction(nameof(Index));

            return View(grado);
        }

        // POST: Grado/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var grado = new Grado { IdGrado = id };
            _db.SetGrados(grado, 3); // 3 = Eliminar
            return RedirectToAction(nameof(Index));
        }
    }
}