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
    // [CustomAuthorize(Users = "1,4,1014")] // Migrar a políticas de ASP.NET Core después
    public class HistCPACarreraController : BaseController
    {
        public HistCPACarreraController(DBConnection db) : base(db)
        {
        }

        private void CargarCatalogosFiltro()
        {
            ViewBag.lAño = _db.GetAño();
            ViewBag.lPeriodo = _db.GetPeriodo();
            ViewBag.lCarreras = _db.GetCarrera().OrderBy(c => c.Area).ToList();
        }

        private bool IsAdmin()
        {
            int? idPerfil = HttpContext.Session.GetInt32("IdPerfil");
            return (idPerfil == 1 || idPerfil == 1014);
        }

        // GET: HistCPACarrera
        public IActionResult Index(int? idareaFiltro)
        {
            CargarCatalogosFiltro();
            ViewBag.selCarrera = idareaFiltro;

            int idareaSesion = HttpContext.Session.GetInt32("Area") ?? 0;
            List<CPACarrera> modelo = new List<CPACarrera>();

            if (IsAdmin())
            {
                if (idareaFiltro.HasValue && idareaFiltro.Value > 0)
                {
                    modelo = _db.GetHistCPACarrera(idareaFiltro.Value, null, null) ?? new List<CPACarrera>();
                }
                else
                {
                    // Obtener todas las carreras y deduplicar
                    var listaCarreras = _db.GetCarrera();
                    var all = new List<CPACarrera>();
                    foreach (var c in listaCarreras)
                    {
                        var chunk = _db.GetHistCPACarrera(c.IdArea, null, null);
                        if (chunk != null) all.AddRange(chunk);
                    }
                    modelo = all.GroupBy(x => x.IdCPA).Select(g => g.First()).OrderBy(x => x.Nombre).ToList();
                }
            }
            else
            {
                modelo = _db.GetHistCPACarrera(idareaSesion, null, null) ?? new List<CPACarrera>();
            }

            return View(modelo);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(int? ida, int? idp, int? idareaFiltro)
        {
            CargarCatalogosFiltro();
            ViewBag.selIda = ida;
            ViewBag.selIdp = idp;
            ViewBag.selCarrera = idareaFiltro;

            // Guardar filtros en sesión moderna
            if (ida.HasValue) HttpContext.Session.SetInt32("IDA", ida.Value);
            if (idp.HasValue) HttpContext.Session.SetInt32("IDP", idp.Value);

            int idareaSesion = HttpContext.Session.GetInt32("Area") ?? 0;
            List<CPACarrera> modelo = new List<CPACarrera>();

            if (IsAdmin())
            {
                if (idareaFiltro.HasValue && idareaFiltro.Value > 0)
                {
                    modelo = _db.GetHistCPACarrera(idareaFiltro.Value, ida, idp) ?? new List<CPACarrera>();
                }
                else
                {
                    var listaCarreras = _db.GetCarrera();
                    var all = new List<CPACarrera>();
                    foreach (var c in listaCarreras)
                    {
                        var chunk = _db.GetHistCPACarrera(c.IdArea, ida, idp);
                        if (chunk != null) all.AddRange(chunk);
                    }
                    modelo = all.GroupBy(x => x.IdCPA).Select(g => g.First()).OrderBy(x => x.Nombre).ToList();
                }
            }
            else
            {
                modelo = _db.GetHistCPACarrera(idareaSesion, ida, idp) ?? new List<CPACarrera>();
            }

            return View(modelo);
        }

        public IActionResult Details(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            int idaSel = HttpContext.Session.GetInt32("IDA") ?? 0;
            int idpSel = HttpContext.Session.GetInt32("IDP") ?? 0;
            int idareaSesion = HttpContext.Session.GetInt32("Area") ?? 0;

            List<CPACarrera> listaTotal = new List<CPACarrera>();

            if (IsAdmin())
            {
                var areas = _db.GetAreas();
                var all = new List<CPACarrera>();
                foreach (var a in areas)
                {
                    var chunk = _db.GetHistCPACarrera(a.IdArea, idaSel, idpSel);
                    if (chunk != null) all.AddRange(chunk);
                }
                listaTotal = all.GroupBy(x => x.IdCPA).Select(g => g.First()).ToList();
            }
            else
            {
                listaTotal = _db.GetHistCPACarrera(idareaSesion, idaSel, idpSel) ?? new List<CPACarrera>();
            }

            var cpa = listaTotal.FirstOrDefault(x => x.IdCPA == id);
            if (cpa == null) return RedirectToAction(nameof(Index));

            var user = _db.GetUsuarios().FirstOrDefault(x => x.Username == cpa.IdUsuario);
            ViewBag.Password = user?.Contraseña ?? "";

            return View(cpa);
        }

        // --- SECCIÓN PDF (Rotativa.AspNetCore) ---

        private IActionResult BuildPdf(int id)
        {
            int idareaSesion = HttpContext.Session.GetInt32("Area") ?? 0;
            int ida = HttpContext.Session.GetInt32("IDA") ?? 0;
            int idp = HttpContext.Session.GetInt32("IDP") ?? 0;

            var lista = _db.GetHistCPACarrera(idareaSesion, ida, idp);
            var cpadetails = lista?.FirstOrDefault(e => e.IdCPA == id);

            if (cpadetails == null) return NotFound();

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

        public IActionResult Print()
        {
            int idarea = HttpContext.Session.GetInt32("Area") ?? 0;
            int ida = HttpContext.Session.GetInt32("IDA") ?? 0;
            int idp = HttpContext.Session.GetInt32("IDP") ?? 0;
            return View(_db.GetHistCPACarrera(idarea, ida, idp));
        }
    }
}