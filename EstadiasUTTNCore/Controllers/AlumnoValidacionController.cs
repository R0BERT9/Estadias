using EstadiasUTTNCore.Models;
using EstadiasUTTNCore.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;

namespace EstadiasUTTNCore.Controllers
{
    // El atributo CustomAuthorize debe ser migrado a Policy-Based en .NET 10
    // [Authorize(Policy = "AdminPolicy")] 
    public class AlumnoValidacionController : Controller
    {
        private readonly DBConnection _db;

        // Inyectamos la conexión desde Program.cs
        public AlumnoValidacionController(DBConnection db)
        {
            _db = db;
        }

        // Acción para mostrar todos los alumnos validados del área de la sesión actual
        public IActionResult Busqueda()
        {
            // En .NET 10 usamos HttpContext.Session.GetInt32
            int? area = HttpContext.Session.GetInt32("Area");

            if (area == null)
            {
                ViewBag.Mensaje = "No hay área activa en la sesión. Por favor, vuelva a iniciar sesión.";
                return View(new List<IndexValidacion>());
            }

            // Llamamos al método que ya refactorizamos en la capa de datos
            var listaValidados = _db.GetIndexValidacion(area.Value);

            return View(listaValidados);
        }
    }
}