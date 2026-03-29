using EstadiasUTTNCore.Models;
using EstadiasUTTNCore.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Rotativa.AspNetCore;
using System.Collections.Generic;
using System.Linq;

namespace EstadiasUTTNCore.Controllers
{
    // [CustomAuthorize(Users = "1, 2")] // Implementar políticas de seguridad después
    public class PDFController : Controller
    {
        private readonly DBConnection _db;

        // Inyectamos la base de datos para corregir el error de argumentos
        public PDFController(DBConnection db)
        {
            _db = db;
        }

        // GET: PDF/ConvertToPDF
        public IActionResult ConvertToPDF()
        {
            // En .NET 10, ViewAsPdf maneja la sesión de forma nativa
            return new ViewAsPdf("Print", _db.GetIndex2())
            {
                FileName = "Carta_De_Presentacion.pdf",
                CustomSwitches = "--load-error-handling ignore"
            };
        }

        // GET: PDF/Print
        public IActionResult Print()
        {
            var listaPDF = _db.GetIndex2() ?? new List<PDF>();
            return View(listaPDF);
        }

        // GET: PDF/PrintPartialViewToPdf/5
        public IActionResult PrintPartialViewToPdf(int id)
        {
            var listaPDF = _db.GetIndex2() ?? new List<PDF>();
            var cpa = listaPDF.FirstOrDefault(e => e.IdCPA == id);

            if (cpa == null) return NotFound();

            // Cambiamos PartialViewAsPdf por ViewAsPdf (estándar de .NET 10)
            return new ViewAsPdf("Print", cpa)
            {
                PageSize = Rotativa.AspNetCore.Options.Size.Letter,
                PageMargins = new Rotativa.AspNetCore.Options.Margins(0, 0, 0, 0)
            };
        }
    }
}