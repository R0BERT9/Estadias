using EstadiasUTTNCore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Linq;

namespace EstadiasUTTNCore.Controllers
{
    // [CustomAuthorize(Users = "1")] // Implementar políticas de ASP.NET Core después
    public class PerfilController : Controller
    {
        private readonly DBConnection _db;

        // Inyectamos la DB para solucionar el error de parámetros faltantes
        public PerfilController(DBConnection db)
        {
            _db = db;
        }

        // GET: Perfil
        public IActionResult Index()
        {
            var listaPerfiles = _db.GetPerfiles() ?? new List<Perfil>();
            return View(listaPerfiles);
        }

        // GET: Perfil/Details/5
        public IActionResult Details(int id)
        {
            var perfil = _db.GetPerfiles().FirstOrDefault(p => p.IdPerfil == id);

            if (perfil == null)
                return RedirectToAction(nameof(Index));

            return View(perfil);
        }

        // GET: Perfil/Create
        public IActionResult Create()
        {
            return View();
        }

        // POST: Perfil/Create
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Perfil perfil)
        {
            if (ModelState.IsValid)
            {
                _db.SetPerfil(perfil);
                return RedirectToAction(nameof(Index));
            }
            return View(perfil);
        }

        // GET: Perfil/Edit/5
        public IActionResult Edit(int id)
        {
            var perfil = _db.GetPerfiles().FirstOrDefault(p => p.IdPerfil == id);

            if (perfil == null)
                return RedirectToAction(nameof(Index));

            return View(perfil);
        }

        // POST: Perfil/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id, Perfil perfil)
        {
            if (ModelState.IsValid)
            {
                // Aseguramos que el ID coincida
                perfil.IdPerfil = id;
                _db.SetPerfil(perfil);
                return RedirectToAction(nameof(Index));
            }
            return View(perfil);
        }

        // GET: Perfil/Delete/5
        public IActionResult Delete(int id)
        {
            var perfil = _db.GetPerfiles().FirstOrDefault(p => p.IdPerfil == id);

            if (perfil == null)
                return RedirectToAction(nameof(Index));

            return View(perfil);
        }

        // POST: Perfil/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            // Lógica para eliminar el perfil usando tu método de DB
            // _db.DeletePerfil(id); 

            return RedirectToAction(nameof(Index));
        }
    }
}