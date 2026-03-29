using EstadiasUTTNCore.Models;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Linq;

namespace EstadiasUTTNCore.Controllers
{
    // [CustomAuthorize(Users = "1")] // Comentado hasta migrar seguridad
    public class GrupoController : Controller
    {
        private readonly DBConnection _db;

        // Inyectamos la conexión (Estándar .NET 10)
        public GrupoController(DBConnection db)
        {
            _db = db;
        }

        // GET: Grupo
        public IActionResult Index()
        {
            // Consultamos la base de datos directamente para obtener datos frescos
            var listaGrupos = _db.GetGrupos();
            return View(listaGrupos);
        }

        // GET: Grupo/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            var grupo = _db.GetGrupos().FirstOrDefault(x => x.IdGrupo == id);
            if (grupo == null) return RedirectToAction(nameof(Index));

            return View(grupo);
        }

        // GET: Grupo/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Grupo/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Grupo grupo)
        {
            if (ModelState.IsValid)
            {
                _db.SetGrupos(grupo, 1); // 1 = Insertar
                return RedirectToAction(nameof(Index));
            }
            return View(grupo);
        }

        // GET: Grupo/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            var grupo = _db.GetGrupos().FirstOrDefault(x => x.IdGrupo == id);
            if (grupo == null) return RedirectToAction(nameof(Index));

            return View(grupo);
        }

        // POST: Grupo/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Grupo grupo)
        {
            if (ModelState.IsValid)
            {
                _db.SetGrupos(grupo, 2); // 2 = Actualizar
                return RedirectToAction(nameof(Index));
            }
            return View(grupo);
        }

        // GET: Grupo/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            var grupo = _db.GetGrupos().FirstOrDefault(x => x.IdGrupo == id);
            if (grupo == null) return RedirectToAction(nameof(Index));

            return View(grupo);
        }

        // POST: Grupo/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var grupo = new Grupo { IdGrupo = id };
            _db.SetGrupos(grupo, 3); // 3 = Eliminar

            TempData["Success"] = "El grupo ha sido eliminado correctamente.";
            return RedirectToAction(nameof(Index));
        }
    }
}