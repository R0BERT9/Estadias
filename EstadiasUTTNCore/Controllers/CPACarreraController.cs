using EstadiasUTTNCore.Models;
using EstadiasUTTNCore.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.Extensions.Configuration;
using Rotativa.AspNetCore;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;

namespace EstadiasUTTNCore.Controllers
{
    // [CustomAuthorize(Users = "1,4,1014")] // Migrar a políticas de ASP.NET Core después
    public class CPACarreraController : BaseController
    {
        private readonly IConfiguration _config;

        public CPACarreraController(DBConnection db, IConfiguration config) : base(db)
        {
            _config = config;
        }

        // ---------------- Utilidades de Normalización ----------------
        private static string NormalizeKey(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "";
            var formD = s.Trim().Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(formD.Length);
            foreach (var ch in formD)
            {
                var uc = CharUnicodeInfo.GetUnicodeCategory(ch);
                if (uc != UnicodeCategory.NonSpacingMark) sb.Append(ch);
            }
            return sb.ToString().ToUpperInvariant();
        }

        private bool IsAdmin()
        {
            int? idPerfil = HttpContext.Session.GetInt32("IdPerfil");
            return (idPerfil == 1 || idPerfil == 1014);
        }

        private void CargarCatalogosEdicion()
        {
            ViewBag.Area = _db.GetAreas();
            ViewBag.Grado = _db.GetGrados();
            ViewBag.Grupo = _db.GetGrupos();
            ViewBag.Turno = _db.GetTurnos();
            ViewBag.Año = _db.GetAño();
            ViewBag.Periodo = _db.GetPeriodo();
            ViewBag.Usuario = _db.GetUsuarios();
        }

        // ---------------- Lógica de Mapeo de Carreras ----------------
        private Dictionary<string, List<int>> BuildCarreraMap(List<Carrera> listaCarreras)
        {
            return (listaCarreras ?? new List<Carrera>())
                .Where(c => !string.IsNullOrWhiteSpace(c.Area))
                .GroupBy(c => NormalizeKey(c.Area))
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => x.IdArea).Distinct().ToList()
                );
        }

        private List<CPACarrera> LoadCPAs(IEnumerable<int> areaIds)
        {
            var all = new List<CPACarrera>();
            foreach (var id in (areaIds ?? Enumerable.Empty<int>()).Distinct())
            {
                var chunk = _db.GetCPACarrera(id);
                if (chunk != null) all.AddRange(chunk);
            }
            return all
                .GroupBy(x => x.IdCPA)
                .Select(g => g.First())
                .OrderBy(x => x.Nombre)
                .ToList();
        }

        // ---------------- Acciones del Controlador ----------------

        public IActionResult Index(int? idareaFiltro)
        {
            var listaCarreras = _db.GetCarrera();
            var carreraMap = BuildCarreraMap(listaCarreras);

            // Construir Combo
            var comboItems = new List<SelectListItem>();
            foreach (var kv in carreraMap.OrderBy(k => k.Key))
            {
                var repIdArea = kv.Value.First();
                var display = listaCarreras.FirstOrDefault(c => c.IdArea == repIdArea)?.Area ?? "";
                comboItems.Add(new SelectListItem { Value = repIdArea.ToString(), Text = display });
            }

            ViewBag.lCarreras = comboItems;
            ViewBag.selCarrera = idareaFiltro;

            List<CPACarrera> modelo;

            if (IsAdmin())
            {
                if (idareaFiltro.HasValue && idareaFiltro.Value > 0)
                {
                    var filaCarrera = listaCarreras.FirstOrDefault(c => c.IdArea == idareaFiltro.Value);
                    var key = NormalizeKey(filaCarrera?.Area);
                    var ids = carreraMap.ContainsKey(key) ? carreraMap[key] : new List<int> { idareaFiltro.Value };
                    modelo = LoadCPAs(ids);
                }
                else
                {
                    var allIds = _db.GetAreas().Select(a => a.IdArea).Distinct();
                    modelo = LoadCPAs(allIds);
                }
            }
            else
            {
                int idarea = HttpContext.Session.GetInt32("Area") ?? 0;
                modelo = LoadCPAs(new[] { idarea });
            }

            return View(modelo);
        }

        public IActionResult Details(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            // Para detalles buscamos directamente el CPA sin cargar toda la lista por performance
            var cpa = _db.GetPRO().FirstOrDefault(x => x.IdCPA == id); // Usamos GetPRO o similar que trae datos completos
            if (cpa == null) return RedirectToAction(nameof(Index));

            var usuario = _db.GetUsuarios().FirstOrDefault(x => x.Username == cpa.IdUsuario);
            ViewBag.Password = usuario?.Contraseña ?? "";

            return View(cpa);
        }

        public IActionResult Edit(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            var cpa = _db.GetCPA().FirstOrDefault(x => x.IdCPA == id);
            if (cpa == null) return RedirectToAction(nameof(Index));

            CargarCatalogosEdicion();
            return View(cpa);
        }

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
            CargarCatalogosEdicion();
            return View(cpa);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var cpa = new CPA { IdCPA = id };
            _db.SetCPA2(cpa, 3);
            TempData["DeleteSuccess"] = "La carta de presentación ha sido eliminada.";
            return RedirectToAction(nameof(Index));
        }

        // ---------------- SECCIÓN PDF (Rotativa.AspNetCore) ----------------

        private IActionResult BuildPdf(int id)
        {
            // Carga individual para el PDF
            var cpadetails = _db.GetTI().FirstOrDefault(e => e.IdCPA == id); // O el modelo que use tu vista PrintVE
            if (cpadetails == null) return RedirectToAction(nameof(Index));

            int idAreaSesion = HttpContext.Session.GetInt32("Area") ?? 0;
            var firmaSello = _db.GetFirmasSellosArea()?.FirstOrDefault(f => f.IdArea == idAreaSesion && f.Activo);
            ViewBag.FirmaSelloArea = firmaSello;

            return new ViewAsPdf("PrintVE", cpadetails)
            {
                PageSize = Rotativa.AspNetCore.Options.Size.Letter,
                PageMargins = new Rotativa.AspNetCore.Options.Margins(0, 0, 0, 0)
            };
        }

        public IActionResult PrintPartialViewToPdf(int id) => BuildPdf(id);
        public IActionResult PrintPartialViewToPdf2(int id) => BuildPdf(id);
        public IActionResult PrintPartialViewToPdf3(int id) => BuildPdf(id);
        public IActionResult PrintPartialViewToPdf4(int id) => BuildPdf(id);

        // ---------------- SECCIÓN ALUMNOS ----------------

        public IActionResult IndexAlumno()
        {
            int idUsuario = HttpContext.Session.GetInt32("IdUsuario") ?? 0;
            var alumnos = _db.GetAvanceAlumno(idUsuario);
            foreach (var a in alumnos)
            {
                a.Etapa = _db.GetEtapa(a.IdIndex);
            }
            return View(alumnos);
        }

        [HttpPost]
        public IActionResult IndexAlumno(int IdIndex, int Etapa)
        {
            _db.SetAsesorAlumnoEtapa(IdIndex, Etapa);
            return RedirectToAction(nameof(IndexAlumno));
        }
    }
}