using EstadiasUTTNCore.Models;
using EstadiasUTTNCore.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Linq;

namespace EstadiasUTTNCore.Controllers
{
    // [CustomAuthorize(Users = "1")] // Comentado hasta migrar el sistema de permisos
    public class AvancesController : Controller
    {
        private readonly DBConnection _db;

        // Inyectamos la conexión correctamente
        public AvancesController(DBConnection db)
        {
            _db = db;
        }

        // GET: Avances
        public IActionResult Index()
        {
            // Cargamos la información fresca en cada petición para evitar datos obsoletos
            var listaAlumnos = _db.GetIndexValidacion();

            // Si necesitas pasar catálogos a la vista, usa ViewBag o un ViewModel compuesto
            ViewBag.Grados = _db.GetGrados();
            ViewBag.Grupos = _db.GetGrupos();
            ViewBag.Areas = _db.GetAreas();

            return View(listaAlumnos);
        }

        // Puedes agregar aquí los métodos que faltaban en tu archivo original (Details, Edit, etc.)
        // siguiendo el mismo patrón de usar _db.Metodo()
    }
}