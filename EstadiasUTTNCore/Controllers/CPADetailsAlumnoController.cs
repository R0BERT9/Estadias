using EstadiasUTTNCore.Models;
using EstadiasUTTNCore.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Linq;

namespace EstadiasUTTNCore.Controllers
{
    public class CPADetailsAlumnoController : BaseController
    {
        // Inyectamos la conexión a través del BaseController
        public CPADetailsAlumnoController(DBConnection db) : base(db)
        {
        }

        // GET: CPADetailsAlumno
        public IActionResult Index()
        {
            // Obtenemos el área de la sesión de .NET 10
            int? areaSesion = HttpContext.Session.GetInt32("Area");

            if (areaSesion == null)
            {
                return RedirectToAction("Index", "Login");
            }

            // Cargamos los detalles filtrados por el área del alumno/coordinador
            var listaCPAS = _db.GetCPADetails(areaSesion.Value);

            return View(listaCPAS);
        }

        // GET: CPADetailsAlumno/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null)
            {
                return RedirectToAction(nameof(Index));
            }

            int? areaSesion = HttpContext.Session.GetInt32("Area");
            if (areaSesion == null) return RedirectToAction("Index", "Login");

            // Buscamos el registro específico dentro del área permitida
            var listaCPAS = _db.GetCPADetails(areaSesion.Value);
            IndexVM cpa = listaCPAS.FirstOrDefault(x => x.IdCPA == id);

            if (cpa != null)
            {
                return View(cpa);
            }

            return RedirectToAction(nameof(Index));
        }
    }
}