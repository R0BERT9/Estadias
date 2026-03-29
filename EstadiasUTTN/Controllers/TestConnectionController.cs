using System;
using System.Threading.Tasks;
using System.Web.Mvc;
using EstadiasUTTN.Models;

namespace EstadiasUTTN.Controllers
{
    public class TestConnectionController : Controller
    {
        private readonly MongoDBConnection _mongoDb;

        public TestConnectionController()
        {
            _mongoDb = new MongoDBConnection();
        }

        // Acción para verificar la conexión a MongoDB
        public async Task<ActionResult> Index()
        {
            try
            {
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
                ViewBag.Mensaje = $"❌ Error de conexión: {ex.Message}";
                ViewBag.Estado = "error";
            }

            return View();
        }
    }
}
