using EstadiasUTTNCore.Models;
using EstadiasUTTNCore.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Rotativa.AspNetCore;
using System.Collections.Generic;
using System.Linq;

namespace EstadiasUTTNCore.Controllers
{
    // [CustomAuthorize(Users = "4,1014")] // Migrar a políticas de ASP.NET Core después
    public class HistPROController : BaseController
    {
        public HistPROController(DBConnection db) : base(db)
        {
        }

        // Helper para cargar catálogos de filtrado (Años y Periodos)
        private void CargarCatalogosFiltro()
        {
            ViewBag.lAño = _db.GetAño();
            ViewBag.lPeriodo = _db.GetPeriodo();
        }

        // GET: HistPRO
        public IActionResult Index()
        {
            CargarCatalogosFiltro();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(int ida, int idp)
        {
            CargarCatalogosFiltro();
            ViewBag.selIda = ida;
            ViewBag.selIdp = idp;

            // Guardar en sesión moderna de .NET 10
            HttpContext.Session.SetInt32("IDA", ida);
            HttpContext.Session.SetInt32("IDP", idp);

            var listaPRO = _db.GetHistPRO(ida, idp);
            return View(listaPRO);
        }

        // GET: HistPRO/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            int? ida = HttpContext.Session.GetInt32("IDA");
            int? idp = HttpContext.Session.GetInt32("IDP");

            if (ida == null || idp == null) return RedirectToAction(nameof(Index));

            var listaPRO = _db.GetHistPRO(ida.Value, idp.Value);
            var cpa = listaPRO.FirstOrDefault(x => x.IdCPA == id);

            if (cpa == null) return RedirectToAction(nameof(Index));

            // Obtener contraseña del alumno para consulta del coordinador
            var usuario = _db.GetUsuarios().FirstOrDefault(x => x.Username == cpa.IdUsuario);
            ViewBag.Password = usuario?.Contraseña ?? "";

            return View(cpa);
        }

        // --- SECCIÓN DE IMPRESIÓN PDF (Rotativa.AspNetCore) ---

        private IActionResult GenerarPdfHist(int id, string vista)
        {
            int? ida = HttpContext.Session.GetInt32("IDA");
            int? idp = HttpContext.Session.GetInt32("IDP");

            if (ida == null || idp == null) return RedirectToAction(nameof(Index));

            // Siguiendo tu lógica original de parámetros para Procesos Industriales
            var listaPRO = _db.GetHistPRO(ida.Value, idp.Value);
            var cpadetails = listaPRO.FirstOrDefault(e => e.IdCPA == id);

            if (cpadetails == null) return NotFound();

            return new ViewAsPdf(vista, cpadetails)
            {
                PageSize = Rotativa.AspNetCore.Options.Size.Letter,
                PageMargins = new Rotativa.AspNetCore.Options.Margins(0, 0, 0, 0)
            };
        }

        public IActionResult PrintPartialViewToPdf(int id) => GenerarPdfHist(id, "Print");
        public IActionResult PrintPartialViewToPdf2(int id) => GenerarPdfHist(id, "Print2");
        public IActionResult PrintPartialViewToPdf3(int id) => GenerarPdfHist(id, "Print3");
        public IActionResult PrintPartialViewToPdf4(int id) => GenerarPdfHist(id, "Print4");

        // Vistas de impresión (Tablas de listado)
        public IActionResult Print()
        {
            int? ida = HttpContext.Session.GetInt32("IDA");
            int? idp = HttpContext.Session.GetInt32("IDP");
            return View(_db.GetHistPRO(ida ?? 0, idp ?? 0));
        }

        public IActionResult Print2() => Print();
        public IActionResult Print3() => Print();
        public IActionResult Print4() => Print();
    }
}