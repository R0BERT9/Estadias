using EstadiasUTTNCore.Models;
using EstadiasUTTNCore.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Rotativa.AspNetCore;
using System.Collections.Generic;
using System.Linq;

namespace EstadiasUTTNCore.Controllers
{
    // [CustomAuthorize(Users = "4,1014")] // Comentado hasta migrar seguridad
    public class HistTIController : BaseController
    {
        // En .NET 10 inyectamos la DB a través del BaseController
        public HistTIController(DBConnection db) : base(db)
        {
        }

        // Helper para cargar catálogos (evita cargar todo en el constructor)
        private void CargarFiltrosHistorial()
        {
            ViewBag.lAño = _db.GetAño();
            ViewBag.lPeriodo = _db.GetPeriodo();
        }

        // GET: HistTI
        public IActionResult Index()
        {
            CargarFiltrosHistorial();
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(int ida, int idp)
        {
            CargarFiltrosHistorial();
            ViewBag.selIda = ida;
            ViewBag.selIdp = idp;

            // Guardar en la sesión moderna de .NET 10
            HttpContext.Session.SetInt32("IDA", ida);
            HttpContext.Session.SetInt32("IDP", idp);

            var listaTI = _db.GetHistTI(ida, idp);
            return View(listaTI);
        }

        // GET: HistTI/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            int? ida = HttpContext.Session.GetInt32("IDA");
            int? idp = HttpContext.Session.GetInt32("IDP");

            if (ida == null || idp == null) return RedirectToAction(nameof(Index));

            // Siguiendo tu lógica original de recuperar listas por sesión
            var listaTI = _db.GetHistTI(ida.Value, idp.Value);
            var cpa = listaTI.FirstOrDefault(x => x.IdCPA == id);

            if (cpa == null) return RedirectToAction(nameof(Index));

            var usuario = _db.GetUsuarios().FirstOrDefault(x => x.Username == cpa.IdUsuario);
            ViewBag.Password = usuario?.Contraseña ?? "";

            return View(cpa);
        }

        // --- SECCIÓN DE IMPRESIÓN PDF (Rotativa.AspNetCore) ---

        private IActionResult GenerarPdfHistorial(int id, string vista)
        {
            int? ida = HttpContext.Session.GetInt32("IDA");
            int? idp = HttpContext.Session.GetInt32("IDP");

            if (ida == null || idp == null) return RedirectToAction(nameof(Index));

            // Respetando tu lógica original: idp como primer parámetro e ida como segundo
            var listaTI = _db.GetHistTI(idp.Value, ida.Value);
            var cpadetails = listaTI.FirstOrDefault(e => e.IdCPA == id);

            if (cpadetails == null) return NotFound();

            return new ViewAsPdf(vista, cpadetails)
            {
                PageSize = Rotativa.AspNetCore.Options.Size.Letter,
                PageMargins = new Rotativa.AspNetCore.Options.Margins(0, 0, 0, 0)
            };
        }

        public IActionResult Print()
        {
            int? ida = HttpContext.Session.GetInt32("IDA");
            int? idp = HttpContext.Session.GetInt32("IDP");
            return View(_db.GetHistTI(ida ?? 0, idp ?? 0));
        }

        public IActionResult PrintPartialViewToPdf(int id) => GenerarPdfHistorial(id, "Printv2");

        public IActionResult Print2() => Print();
        public IActionResult PrintPartialViewToPdf2(int id) => GenerarPdfHistorial(id, "Print2");

        public IActionResult Print3() => Print();
        public IActionResult PrintPartialViewToPdf3(int id) => GenerarPdfHistorial(id, "Print3");

        public IActionResult Print4() => Print();
        public IActionResult PrintPartialViewToPdf4(int id) => GenerarPdfHistorial(id, "Print4");
    }
}