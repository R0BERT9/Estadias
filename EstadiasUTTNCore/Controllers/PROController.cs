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
    public class PROController : Controller
    {
        private readonly DBConnection db;

        // Inyección de dependencias para corregir el error de parámetros en DBConnection
        public PROController(DBConnection _db)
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

        // GET: PRO
        public IActionResult Index()
        {
            var ListaPRO = db.GetPRO() ?? new List<PRO>();
            return View(ListaPRO);
        }

        // GET: PRO/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            var ListaPRO = db.GetPRO();
            var ListaUsuario = db.GetUsuarios();

            PRO cpa = ListaPRO.FirstOrDefault(x => x.IdCPA == id);
            if (cpa != null)
            {
                ViewBag.Password = ListaUsuario.FirstOrDefault(x => x.Username == cpa.IdUsuario)?.Contraseña;
                return View(cpa);
            }

            return RedirectToAction(nameof(Index));
        }

        // GET: PRO/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            CPA cpa = db.GetCPA().FirstOrDefault(x => x.IdCPA == id);
            CargarCatalogos();

            if (cpa != null) return View(cpa);
            return RedirectToAction(nameof(Index));
        }

        // POST: PRO/Edit/5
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

        // GET: PRO/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));
            CPA cpa = db.GetCPA().FirstOrDefault(x => x.IdCPA == id);
            return cpa != null ? View(cpa) : RedirectToAction(nameof(Index));
        }

        // POST: PRO/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            CPA cpa = new CPA { IdCPA = (int)id };
            db.SetCPA2(cpa, 3);
            TempData["DeleteSuccess"] = "La carta de presentación ha sido eliminada.";
            return RedirectToAction(nameof(Index));
        }

        // --- SECCIÓN DE IMPRESIÓN (Rotativa.AspNetCore) ---

        private IActionResult GenerarPdf(int id)
        {
            var cpadetails = db.GetPRO().FirstOrDefault(e => e.IdCPA == id);
            if (cpadetails == null) return NotFound();

            return new ViewAsPdf("PrintVE", cpadetails)
            {
                PageSize = Rotativa.AspNetCore.Options.Size.Letter,
                PageMargins = new Rotativa.AspNetCore.Options.Margins(0, 0, 0, 0)
            };
        }

        public IActionResult Print() => View(db.GetPRO());
        public IActionResult PrintPartialViewToPdf(int id) => GenerarPdf(id);
        public IActionResult PrintPartialViewToPdf2(int id) => GenerarPdf(id);
        public IActionResult PrintPartialViewToPdf3(int id) => GenerarPdf(id);
        public IActionResult PrintPartialViewToPdf4(int id) => GenerarPdf(id);

        // --- SECCIÓN ALUMNOS (Corrección de error de conversión) ---

        public IActionResult IndexAlumno()
        {
            // SOLUCIÓN AL ERROR: Obtenemos el ID como Int32 directamente de la sesión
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

            // Reutilizamos la lógica del ID convertido
            int idUsuario = HttpContext.Session.GetInt32("IdUsuario") ?? 0;
            var Alumnos2 = db.GetAvanceAlumno(idUsuario) ?? new List<IndexAlumno>();

            foreach (IndexAlumno a in Alumnos2)
            {
                a.Etapa = db.GetEtapa(a.IdIndex);
            }
            return View(Alumnos2);
        }
    }
}