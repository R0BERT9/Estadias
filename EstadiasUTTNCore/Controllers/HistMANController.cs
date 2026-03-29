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
    public class HistMANController : BaseController
    {
        public HistMANController(DBConnection db) : base(db)
        {
        }

        // Helper para cargar catálogos de filtrado
        private void CargarCatalogosFiltro()
        {
            ViewBag.lAño = _db.GetAño();
            ViewBag.lPeriodo = _db.GetPeriodo();
        }

        // GET: HistMAN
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

            // Guardar en la sesión moderna de .NET 10
            HttpContext.Session.SetInt32("IDA", ida);
            HttpContext.Session.SetInt32("IDP", idp);

            var listaMAN = _db.GetHistMAN(ida, idp);
            return View(listaMAN);
        }

        // GET: HistMAN/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            int? ida = HttpContext.Session.GetInt32("IDA");
            int? idp = HttpContext.Session.GetInt32("IDP");

            if (ida == null || idp == null) return RedirectToAction(nameof(Index));

            var listaMAN = _db.GetHistMAN(ida.Value, idp.Value);
            var cpa = listaMAN.FirstOrDefault(x => x.IdCPA == id);

            if (cpa == null) return RedirectToAction(nameof(Index));

            var usuario = _db.GetUsuarios().FirstOrDefault(x => x.Username == cpa.IdUsuario);
            ViewBag.Password = usuario?.Contraseña ?? "";

            return View(cpa);
        }

        // --- SECCIÓN DE IMPRESIÓN PDF (Rotativa.AspNetCore) ---

        private IActionResult GenerarPdfHist(int id, string nombreVista)
        {
            int? ida = HttpContext.Session.GetInt32("IDA");
            int? idp = HttpContext.Session.GetInt32("IDP");

            if (ida == null || idp == null) return RedirectToAction(nameof(Index));

            // Siguiendo tu lógica original de histórico para Mantenimiento
            var listaMAN = _db.GetHistMAN(ida.Value, idp.Value);
            var cpadetails = listaMAN.FirstOrDefault(e => e.IdCPA == id);

            if (cpadetails == null) return NotFound();

            return new ViewAsPdf(nombreVista, cpadetails)
            {
                PageSize = Rotativa.AspNetCore.Options.Size.Letter,
                PageMargins = new Rotativa.AspNetCore.Options.Margins(0, 0, 0, 0)
            };
        }

        public IActionResult PrintPartialViewToPdf(int id) => GenerarPdfHist(id, "Printv2");
        public IActionResult PrintPartialViewToPdf2(int id) => GenerarPdfHist(id, "Print2");
        public IActionResult PrintPartialViewToPdf3(int id) => GenerarPdfHist(id, "Print3");
        public IActionResult PrintPartialViewToPdf4(int id) => GenerarPdfHist(id, "Print4");

        // Vistas de impresión (Listado de tabla)
        public IActionResult Print()
        {
            int? ida = HttpContext.Session.GetInt32("IDA");
            int? idp = HttpContext.Session.GetInt32("IDP");
            return View(_db.GetHistMAN(ida ?? 0, idp ?? 0));
        }

        public IActionResult Print2() => Print();
        public IActionResult Print3() => Print();
        public IActionResult Print4() => Print();
    }
}