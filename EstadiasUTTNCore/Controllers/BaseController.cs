using EstadiasUTTNCore.Models;
using EstadiasUTTNCore.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters; // Espacio de nombres para los filtros en .NET 10

namespace EstadiasUTTNCore.Controllers
{
    public class BaseController : Controller
    {
        protected readonly DBConnection _db;

        // Recibimos la conexión por inyección de dependencias
        public BaseController(DBConnection db)
        {
            _db = db;
        }

        // En .NET 10 se sobreescribe este método de Microsoft.AspNetCore.Mvc.Filters
        public override void OnActionExecuting(ActionExecutingContext context)
        {
            // 1. Obtener la ruta actual para saber dónde estamos
            var controllerName = context.RouteData.Values["controller"]?.ToString();
            var actionName = context.RouteData.Values["action"]?.ToString();

            // 2. Si estamos en el Login o en el Home/Index, saltamos la carga de DB si queremos evitar errores
            if (controllerName == "Login" || (controllerName == "Home" && actionName == "Index"))
            {
                base.OnActionExecuting(context);
                return;
            }

            try
            {
                // Esto solo se ejecutará si NO estamos en las páginas de acceso
                var carreras = _db.GetCarrera();
                ViewData["Carreras"] = carreras;
            }
            catch (Exception ex)
            {
                // Si la base de datos falla, imprimimos el error en la consola pero dejamos que la página cargue
                Console.WriteLine("Error cargando carreras en BaseController: " + ex.Message);
            }

            base.OnActionExecuting(context);
        }
    }
}