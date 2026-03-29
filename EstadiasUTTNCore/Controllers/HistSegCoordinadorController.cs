using EstadiasUTTNCore.Models;
using EstadiasUTTNCore.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EstadiasUTTNCore.Controllers
{
    // [CustomAuthorize(Users = "1,4,1014")]
    public class HistSegCoordinadorController : BaseController
    {
        public HistSegCoordinadorController(DBConnection db) : base(db)
        {
        }

        // ⭐ Helper moderno para saber si es Master/Admin
        private bool EsAdmin()
        {
            int? idPerfil = HttpContext.Session.GetInt32("IdPerfil");
            return idPerfil == 1; // Ajusta si el ID de Master en la UTTN es distinto
        }

        private void CargarFiltros()
        {
            ViewBag.lAño = _db.GetAño();
            ViewBag.lPeriodo = _db.GetPeriodo();
        }

        // GET: HistSegCoordinador
        public IActionResult Index()
        {
            CargarFiltros();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(int? ida, int? idp)
        {
            CargarFiltros();
            ViewBag.selIda = ida;
            ViewBag.selIdp = idp;

            if (ida.HasValue) HttpContext.Session.SetInt32("IDA", ida.Value);
            if (idp.HasValue) HttpContext.Session.SetInt32("IDP", idp.Value);

            List<Seguimiento> seguimientos;
            List<Asesor> asesores;

            if (EsAdmin())
            {
                seguimientos = _db.GetHistSeguimientoTodasLasAreas(ida, idp);
                asesores = _db.GetAllAsesores();
            }
            else
            {
                int idArea = HttpContext.Session.GetInt32("Area") ?? 0;
                seguimientos = _db.GetHistSeguimiento(idArea, ida, idp);
                asesores = _db.GetAsesor(idArea);
            }

            foreach (var s in seguimientos)
            {
                s.Asesor = asesores.FirstOrDefault(x => x.IdAsesor == s.IdAsesor);
            }

            return View(seguimientos);
        }

        public IActionResult Registro()
        {
            CargarFiltros();
            return View(new List<IndexSeguimiento>());
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Registro(int? ida, int? idp)
        {
            CargarFiltros();
            ViewBag.selIda = ida;
            ViewBag.selIdp = idp;

            if (ida.HasValue) HttpContext.Session.SetInt32("IDA", ida.Value);
            if (idp.HasValue) HttpContext.Session.SetInt32("IDP", idp.Value);

            List<Seguimiento> seguimientos;
            List<Asesor> asesores;
            int idArea = HttpContext.Session.GetInt32("Area") ?? 0;

            if (EsAdmin())
            {
                seguimientos = _db.GetHistSeguimientoTodasLasAreas(ida, idp);
                asesores = _db.GetAllAsesores();
            }
            else
            {
                seguimientos = _db.GetHistSeguimiento(idArea, ida, idp);
                asesores = _db.GetAsesor(idArea);
            }

            var indexSeguimientos = seguimientos.Select(s => {
                var asesor = asesores.FirstOrDefault(x => x.IdAsesor == s.IdAsesor);
                return new IndexSeguimiento
                {
                    Id = s.IdSeguimiento,
                    IdUsuario = s.IdUsuario,
                    Nombre = s.Nombre,
                    AsesorAcademico = asesor?.Nombre,
                    Paterno = asesor?.Paterno,
                    Materno = asesor?.Materno,
                    AsesorEmpresarial = s.AsesorEmpresarial,
                    FechaRegistro = s.FechaRegistro
                };
            }).ToList();

            ViewBag.Cantidad = indexSeguimientos.Count;
            ViewBag.Etapas = new List<int>(); // Cambiado a int o el tipo que devuelva GetEtapa

            foreach (var a in indexSeguimientos)
            {
                int idCpa = _db.GetHistIdCPA_Mat(a.IdUsuario, ida ?? 0, idp ?? 0);
                ViewBag.Etapas.Add(_db.GetEtapa(idCpa));
            }

            ViewBag.IDA = ida;
            ViewBag.IDP = idp;

            return View(indexSeguimientos);
        }

        public IActionResult Details(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Registro));

            int ida = HttpContext.Session.GetInt32("IDA") ?? 0;
            int idp = HttpContext.Session.GetInt32("IDP") ?? 0;
            int idArea = HttpContext.Session.GetInt32("Area") ?? 0;

            List<Seguimiento> seguimientos;
            List<Asesor> asesores;

            if (EsAdmin())
            {
                seguimientos = _db.GetHistSeguimientoTodasLasAreas(ida, idp);
                asesores = _db.GetAllAsesores();
            }
            else
            {
                seguimientos = _db.GetHistSeguimiento(idArea, ida, idp);
                asesores = _db.GetAsesor(idArea);
            }

            var seg = seguimientos.FirstOrDefault(x => x.IdSeguimiento == id);
            if (seg != null)
            {
                seg.Asesor = asesores.FirstOrDefault(x => x.IdAsesor == seg.IdAsesor);
                return View(seg);
            }

            return RedirectToAction(nameof(Registro));
        }

        // --- MÉTODOS DE ACCIÓN ADICIONALES ---
        // Se mantienen como IActionResult para compatibilidad futura
        public IActionResult Create() => View();

        [HttpPost]
        public IActionResult Create(IFormCollection collection) => RedirectToAction(nameof(Index));

        public IActionResult Edit(int id) => View();

        [HttpPost]
        public IActionResult Edit(int id, IFormCollection collection) => RedirectToAction(nameof(Index));

        public IActionResult Delete(int id) => View();

        [HttpPost]
        public IActionResult Delete(int id, IFormCollection collection) => RedirectToAction(nameof(Index));
    }
}