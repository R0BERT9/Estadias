using EstadiasUTTNCore.Models;
using EstadiasUTTNCore.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Rotativa.AspNetCore;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EstadiasUTTNCore.Controllers
{
    // [CustomAuthorize(Users = "4,1014")] // Comentado hasta migrar seguridad
    public class EnergiasController : BaseController
    {
        // En .NET 10 usamos el constructor para recibir la DB a través del BaseController
        public EnergiasController(DBConnection db) : base(db)
        {
        }

        // Método auxiliar para cargar catálogos solo cuando es necesario (Create/Edit)
        private void CargarCatalogosFormulario()
        {
            ViewBag.Area = _db.GetAreas();
            ViewBag.Grado = _db.GetGrados();
            ViewBag.Grupo = _db.GetGrupos();
            ViewBag.Turno = _db.GetTurnos();
            ViewBag.Año = _db.GetAño();
            ViewBag.Periodo = _db.GetPeriodo();
            ViewBag.Usuario = _db.GetUsuarios();
        }

        // GET: Energias
        public IActionResult Index()
        {
            var listaEne = _db.GetENER_MECA();
            return View(listaEne);
        }

        // GET: Energias/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            var listaEne = _db.GetENER_MECA();
            var cpa = listaEne.FirstOrDefault(x => x.IdCPA == id);

            if (cpa == null) return RedirectToAction(nameof(Index));

            // Buscamos la contraseña del usuario relacionado
            var usuario = _db.GetUsuarios().FirstOrDefault(x => x.Username == cpa.IdUsuario);
            ViewBag.Password = usuario?.Contraseña ?? "N/A";

            return View(cpa);
        }

        // GET: Energias/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            var cpa = _db.GetCPA().FirstOrDefault(x => x.IdCPA == id);
            if (cpa == null) return RedirectToAction(nameof(Index));

            CargarCatalogosFormulario();
            return View(cpa);
        }

        // POST: Energias/Edit/5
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

            CargarCatalogosFormulario();
            return View(cpa);
        }

        // GET: Energias/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            var cpa = _db.GetCPA().FirstOrDefault(x => x.IdCPA == id);
            if (cpa == null) return RedirectToAction(nameof(Index));

            return View(cpa);
        }

        // POST: Energias/Delete/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var cpa = new CPA { IdCPA = id };
            _db.SetCPA2(cpa, 3); // Opción 3 para eliminar en tu SP

            TempData["DeleteSuccess"] = "La carta de presentación ha sido eliminada.";
            return RedirectToAction(nameof(Index));
        }

        // --- SECCIÓN DE IMPRESIÓN PDF (Rotativa.AspNetCore) ---

        private IActionResult GenerarPdf(int id)
        {
            var cpadetails = _db.GetENER_MECA().FirstOrDefault(e => e.IdCPA == id);
            if (cpadetails == null) return NotFound();

            // En .NET 10 usamos ViewAsPdf (que funciona para parciales y vistas completas)
            return new ViewAsPdf("PrintVE", cpadetails)
            {
                PageSize = Rotativa.AspNetCore.Options.Size.Letter,
                PageMargins = new Rotativa.AspNetCore.Options.Margins(0, 0, 0, 0)
            };
        }

        public IActionResult Print() => View(_db.GetENER_MECA());
        public IActionResult PrintPartialViewToPdf(int id) => GenerarPdf(id);

        public IActionResult Print2() => View(_db.GetENER_MECA());
        public IActionResult PrintPartialViewToPdf2(int id) => GenerarPdf(id);

        public IActionResult Print3() => View(_db.GetENER_MECA());
        public IActionResult PrintPartialViewToPdf3(int id) => GenerarPdf(id);

        public IActionResult Print4() => View(_db.GetENER_MECA());
        public IActionResult PrintPartialViewToPdf4(int id) => GenerarPdf(id);
    }
}