using System;
using System.Threading.Tasks;
using Microsoft.AspNetCore.Mvc;
using EstadiasUTTNCore.Models;

namespace EstadiasUTTNCore.Controllers
{
    public class TestConnectionController : Controller
    {
        private readonly MongoDBConnection _mongoDb;

        // Migración: Inyectamos la instancia ya configurada
        public TestConnectionController(MongoDBConnection mongoDb)
        {
            _mongoDb = mongoDb;
        }

        // GET: TestConnection
        // Migración: ActionResult cambia a Task<IActionResult>
        public async Task<IActionResult> Index()
        {
            try
            {
                // Mantenemos tu lógica original de verificación asíncrona
                bool conexionExitosa = await _mongoDb.VerificarConexionAsync();

                if (conexionExitosa)
                {
                    ViewBag.Mensaje = "✅ Conexión exitosa a MongoDB";
                    ViewBag.Estado = "success";
                }
                else
                {
                    ViewBag.Mensaje = "❌ No se pudo conectar a MongoDB";
                    ViewBag.Estado = "error";
                }
            }
            catch (Exception ex)
            {
                // Mantenemos el detalle del error para depuración en la UTTN
                ViewBag.Mensaje = $"❌ Error de conexión: {ex.Message}";
                ViewBag.Estado = "error";
            }

            return View();
        }
    }
}