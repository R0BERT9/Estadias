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
    // [CustomAuthorize(Users = "4,1014")]
    public class TIController : Controller
    {
        private readonly DBConnection db;

        public TIController(DBConnection _db)
        {
            db = _db;
        }

        // Helper para cargar catálogos y respetar tu lógica de ViewBags
        private void CargarCatalogos()
        {
            ViewBag.Area = db.GetAreas();
            ViewBag.Grado = db.GetGrados();
            ViewBag.Grupo = db.GetGrupos();
            ViewBag.Turno = db.GetTurnos();
            ViewBag.Año = db.GetAño();
            ViewBag.Periodo = db.GetPeriodo();
            ViewBag.Usuario = db.GetUsuarios();
        }

        // GET: TI
        public IActionResult Index()
        {
            var ListaTI = db.GetTI() ?? new List<TI>();
            return View(ListaTI);
        }

        // GET: TI/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            var cpa = db.GetTI().FirstOrDefault(x => x.IdCPA == id);
            if (cpa != null)
            {
                ViewBag.Password = db.GetUsuarios().FirstOrDefault(x => x.Username == cpa.IdUsuario)?.Contraseña;
                return View(cpa);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: TI/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            CPA cpa = db.GetCPA().FirstOrDefault(x => x.IdCPA == id);
            CargarCatalogos();

            if (cpa != null) return View(cpa);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(CPA cpa)
        {
            if (ModelState.IsValid)
            {
                db.SetCPA2(cpa, 2);
                TempData["EditSuccess"] = "La carta de presentación ha sido editado.";
                return RedirectToAction(nameof(Index));
            }
            CargarCatalogos();
            return View(cpa);
        }

        // GET: TI/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            CPA cpa = db.GetCPA().FirstOrDefault(x => x.IdCPA == id);
            if (cpa != null) return View(cpa);

            return RedirectToAction(nameof(Index));
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            CPA cpa = new CPA { IdCPA = id.Value };
            db.SetCPA2(cpa, 3);

            TempData["DeleteSuccess"] = "La carta de presentación ha sido eliminada.";
            return RedirectToAction(nameof(Index));
        }

        // --- SECCIÓN DE IMPRESIÓN (Rotativa.AspNetCore) ---

        private IActionResult GenerarPdfTI(int id)
        {
            var cpadetails = db.GetTI().FirstOrDefault(e => e.IdCPA == id);
            if (cpadetails == null) return NotFound();

            return new ViewAsPdf("PrintVE", cpadetails)
            {
                PageSize = Rotativa.AspNetCore.Options.Size.Letter,
                PageMargins = new Rotativa.AspNetCore.Options.Margins(0, 0, 0, 0)
            };
        }

        public IActionResult Print() => View(db.GetTI());
        public IActionResult PrintPartialViewToPdf(int id) => GenerarPdfTI(id);
        public IActionResult PrintPartialViewToPdf2(int id) => GenerarPdfTI(id);
        public IActionResult PrintPartialViewToPdf3(int id) => GenerarPdfTI(id);
        public IActionResult PrintPartialViewToPdf4(int id) => GenerarPdfTI(id);

        // --- SECCIÓN ALUMNOS ---

        public IActionResult IndexAlumno()
        {
            // Usamos GetInt32 para evitar errores de conversión de string a int
            int idUsuario = HttpContext.Session.GetInt32("IdUsuario") ?? 0;
            var Alumnos2 = db.GetAvanceAlumno(idUsuario) ?? new List<IndexAlumno>();

            foreach (IndexAlumno a in Alumnos2)
            {
                a.Etapa = db.GetEtapa(a.IdIndex);
            }

            return View(Alumnos2);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult IndexAlumno(int IdIndex, int Etapa)
        {
            db.SetAsesorAlumnoEtapa(IdIndex, Etapa);

            int idUsuario = HttpContext.Session.GetInt32("IdUsuario") ?? 0;
            var Alumnos2 = db.GetAvanceAlumno(idUsuario) ?? new List<IndexAlumno>();

            foreach (IndexAlumno a in Alumnos2)
            {
                a.Etapa = db.GetEtapa(a.IdIndex);
            }
            return View(Alumnos2);
        }

        // --- MÉTODOS ESPECÍFICOS DE TI ---

        public IActionResult EditarTI(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            CPA cpa = db.GetCPA().FirstOrDefault(x => x.IdCPA == id);
            CargarCatalogos();

            if (cpa != null) return View(cpa);
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditarTI(CPA cpa)
        {
            if (ModelState.IsValid)
            {
                db.SetCPA2(cpa, 2);
                TempData["EditSuccess"] = "La carta de presentación ha sido editado.";
                return RedirectToAction(nameof(Index));
            }
            CargarCatalogos();
            return View(cpa);
        }
    }
}