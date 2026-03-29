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
    // [CustomAuthorize(Users = "1")] // Implementar políticas de seguridad de Core después
    public class IndexVModelsController : Controller
    {
        private readonly DBConnection _db;

        // ESTO CORRIGE: "There is no argument given that corresponds to the required parameter..."
        public IndexVModelsController(DBConnection db)
        {
            _db = db;
        }

        // Helper para no repetir la carga de catálogos en Edit/Index
        private void CargarCatalogos()
        {
            ViewBag.Area = _db.GetAreas();
            ViewBag.Grado = _db.GetGrados();
            ViewBag.Grupo = _db.GetGrupos();
            ViewBag.Turno = _db.GetTurnos();
        }

        // GET: IndexVModels
        public IActionResult Index()
        {
            var indexData = _db.GetIndex() ?? new List<IndexVM>();
            var areas = indexData.Select(x => x.area).Distinct().OrderBy(x => x).ToList();

            ViewBag.Areas = new SelectList(areas);
            return View();
        }

        [HttpPost]
        public JsonResult ObtenerDatos(string areaFiltro = "", int draw = 1, int start = 0, int length = 20)
        {
            var resultados = _db.GetIndex() ?? new List<IndexVM>();

            if (!string.IsNullOrEmpty(areaFiltro))
            {
                resultados = resultados.Where(x => x.area == areaFiltro).ToList();
            }

            int totalRecords = resultados.Count;
            var paginatedData = resultados.Skip(start).Take(length).ToList();

            // En .NET 10 no se requiere JsonRequestBehavior.AllowGet
            return Json(new
            {
                draw = draw,
                recordsTotal = totalRecords,
                recordsFiltered = totalRecords,
                data = paginatedData
            });
        }

        public IActionResult Details(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            var cpa = _db.GetIndex().FirstOrDefault(x => x.IdCPA == id);
            if (cpa == null) return RedirectToAction(nameof(Index));

            return View(cpa);
        }

        // ESTO CORRIGE: Errores de cookies y FormsAuthentication de System.Web
        public IActionResult ConvertToPDF()
        {
            return new ViewAsPdf("Print", _db.GetIndex())
            {
                FileName = "Carta_De_Presentacion.pdf",
                CustomSwitches = "--load-error-handling ignore"
            };
        }

        public IActionResult Print()
        {
            return View(_db.GetIndex());
        }

        public IActionResult Edit(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            var cpa = _db.GetIndex().FirstOrDefault(x => x.IdCPA == id);
            if (cpa == null) return RedirectToAction(nameof(Index));

            CargarCatalogos();
            return View(cpa);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(CPA cpa)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    _db.UpdateCPA(cpa);
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    ModelState.AddModelError("", "Error al actualizar: " + ex.Message);
                }
            }

            CargarCatalogos();
            return View(cpa);
        }

        public IActionResult Delete(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            var cpa = _db.GetIndex().FirstOrDefault(x => x.IdCPA == id);
            if (cpa == null) return RedirectToAction(nameof(Index));

            return View(cpa);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                _db.DeleteCPA(id);
                return RedirectToAction(nameof(Index));
            }
            catch (Exception ex)
            {
                ModelState.AddModelError("", "Error al eliminar: " + ex.Message);
                var cpa = _db.GetIndex().FirstOrDefault(x => x.IdCPA == id);
                return View(cpa);
            }
        }

        // ESTO CORRIGE: Errores de PartialViewAsPdf
        public IActionResult PrintPartialViewToPdf(int id)
        {
            var cpa = _db.GetIndex().FirstOrDefault(e => e.IdCPA == id);
            return new ViewAsPdf("Print", cpa);
        }
    }
}