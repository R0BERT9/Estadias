using EstadiasUTTNCore.Models;
using EstadiasUTTNCore.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Rotativa.AspNetCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EstadiasUTTNCore.Controllers
{
    // [CustomAuthorize(Users = "4,1014")] // Implementar políticas de ASP.NET Core después
    public class MecatronicaController : Controller
    {
        private readonly DBConnection _db;

        // Inyectamos la base de datos para corregir el error de argumentos en DBConnection
        public MecatronicaController(DBConnection db)
        {
            _db = db;
        }

        // Helper para cargar catálogos solo cuando se necesiten (Edit)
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

        // GET: Mecatronica
        public IActionResult Index()
        {
            var listaMeca = _db.GetMecatronica() ?? new List<Mecatronica>();
            return View(listaMeca);
        }

        // GET: Mecatronica/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            var listaMeca = _db.GetMecatronica() ?? new List<Mecatronica>();
            var cpa = listaMeca.FirstOrDefault(x => x.IdCPA == id);

            if (cpa == null) return RedirectToAction(nameof(Index));

            var usuario = _db.GetUsuarios().FirstOrDefault(x => x.Username == cpa.IdUsuario);
            ViewBag.Password = usuario?.Contraseña ?? "N/A";

            return View(cpa);
        }

        // GET: Mecatronica/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            var cpa = _db.GetCPA().FirstOrDefault(x => x.IdCPA == id);
            if (cpa == null) return RedirectToAction(nameof(Index));

            CargarCatalogos();
            return View(cpa);
        }

        // POST: Mecatronica/Edit/5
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

        // GET: Mecatronica/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            var cpa = _db.GetCPA().FirstOrDefault(x => x.IdCPA == id);
            if (cpa == null) return RedirectToAction(nameof(Index));

            return View(cpa);
        }

        // POST: Mecatronica/Delete/5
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

        private IActionResult GenerarPdfMeca(int id)
        {
            var listaMeca = _db.GetMecatronica() ?? new List<Mecatronica>();
            var cpadetails = listaMeca.FirstOrDefault(e => e.IdCPA == id);

            if (cpadetails == null) return NotFound();

            return new ViewAsPdf("PrintVE", cpadetails)
            {
                PageSize = Rotativa.AspNetCore.Options.Size.Letter,
                PageMargins = new Rotativa.AspNetCore.Options.Margins(0, 0, 0, 0)
            };
        }

        public IActionResult Print() => View(_db.GetMecatronica());

        public IActionResult PrintPartialViewToPdf(int id) => GenerarPdfMeca(id);
        public IActionResult PrintPartialViewToPdf2(int id) => GenerarPdfMeca(id);
        public IActionResult PrintPartialViewToPdf3(int id) => GenerarPdfMeca(id);
        public IActionResult PrintPartialViewToPdf4(int id) => GenerarPdfMeca(id);
    }
}