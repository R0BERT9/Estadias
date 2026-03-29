using EstadiasUTTNCore.Models;
using EstadiasUTTNCore.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Rotativa.AspNetCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EstadiasUTTNCore.Controllers
{
    // [CustomAuthorize(Users = "4,1014")] // Implementar políticas de seguridad de Core después
    public class ManController : Controller
    {
        private readonly DBConnection _db;

        // Inyectamos la DB para corregir el error de argumentos requeridos
        public ManController(DBConnection db)
        {
            _db = db;
        }

        // Helper para cargar catálogos solo cuando se necesitan (Edit)
        private void CargarCatalogos()
        {
            ViewBag.Area = _db.GetAreas();
            ViewBag.Grado = _db.GetGrados();
            ViewBag.Grupo = _db.GetGrupos();
            ViewBag.Turno = _db.GetTurnos();
            ViewBag.Año = _db.GetAño();
            ViewBag.Periodo = _db.GetPeriodo();
            ViewBag.Usuario = _db.GetUsuarios();
        }

        // GET: MAN
        public IActionResult Index()
        {
            var listaMAN = _db.GetMAN() ?? new List<MAN>();
            return View(listaMAN);
        }

        // GET: MAN/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            var listaMAN = _db.GetMAN() ?? new List<MAN>();
            var cpa = listaMAN.FirstOrDefault(x => x.IdCPA == id);

            if (cpa == null) return RedirectToAction(nameof(Index));

            var usuario = _db.GetUsuarios().FirstOrDefault(x => x.Username == cpa.IdUsuario);
            ViewBag.Password = usuario?.Contraseña ?? "N/A";

            return View(cpa);
        }

        // GET: MAN/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            var cpa = _db.GetCPA().FirstOrDefault(x => x.IdCPA == id);
            if (cpa == null) return RedirectToAction(nameof(Index));

            CargarCatalogos();
            return View(cpa);
        }

        // POST: MAN/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(CPA cpa)
        {
            if (ModelState.IsValid)
            {
                _db.SetCPA2(cpa, 2);
                TempData["EditSuccess"] = "La carta de presentación ha sido editada.";
                return RedirectToAction(nameof(Index));
            }

            CargarCatalogos();
            return View(cpa);
        }

        // GET: MAN/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            var cpa = _db.GetCPA().FirstOrDefault(x => x.IdCPA == id);
            if (cpa == null) return RedirectToAction(nameof(Index));

            return View(cpa);
        }

        // POST: MAN/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            var cpa = new CPA { IdCPA = id };
            _db.SetCPA2(cpa, 3);

            TempData["DeleteSuccess"] = "La carta de presentación ha sido eliminada.";
            return RedirectToAction(nameof(Index));
        }

        // --- SECCIÓN DE IMPRESIÓN PDF (Rotativa.AspNetCore) ---

        private IActionResult GenerarPdf(int id)
        {
            var listaMAN = _db.GetMAN() ?? new List<MAN>();
            var cpadetails = listaMAN.FirstOrDefault(e => e.IdCPA == id);

            if (cpadetails == null) return NotFound();

            return new ViewAsPdf("PrintVE", cpadetails)
            {
                PageSize = Rotativa.AspNetCore.Options.Size.Letter,
                PageMargins = new Rotativa.AspNetCore.Options.Margins(0, 0, 0, 0)
            };
        }

        public IActionResult Print() => View(_db.GetMAN());

        public IActionResult PrintPartialViewToPdf(int id) => GenerarPdf(id);
        public IActionResult PrintPartialViewToPdf2(int id) => GenerarPdf(id);
        public IActionResult PrintPartialViewToPdf3(int id) => GenerarPdf(id);
        public IActionResult PrintPartialViewToPdf4(int id) => GenerarPdf(id);
    }
}