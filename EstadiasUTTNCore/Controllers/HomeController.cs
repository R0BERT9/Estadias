using EstadiasUTTNCore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using EstadiasUTTNCore.Functionalities;

namespace EstadiasUTTNCore.Controllers
{
    public class HomeController : BaseController
    {
        // Inyectamos la DB a través del BaseController
        public HomeController(DBConnection db) : base(db)
        {
        }

        public IActionResult Index()
        {
            // COMENTA ESTO POR AHORA PARA ROMPER EL BUCLE
            // var carreras = db.GetCarrera(); 
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }
    }
}