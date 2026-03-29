using EstadiasUTTN.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Linq;

namespace EstadiasUTTNCore.Controllers
{
    public class LoginController : Controller
    {
        private readonly DBConnection _db = new DBConnection();

        // GET: Muestra la vista del Login
        public IActionResult Index()
        {
            // Limpiamos cualquier sesión vieja al entrar
            HttpContext.Session.Clear();
            return View();
        }

        // POST: Procesa el formulario que ya tenemos funcionando
        [HttpPost]
        public IActionResult Index(string Username, string Contraseña)
        {
            // 1. Obtenemos los usuarios con el método que ya arreglamos
            var listaUsuarios = _db.GetAllUsuarios();

            // 2. Buscamos con limpieza de espacios (Trim)
            var usuario = listaUsuarios.FirstOrDefault(x =>
                (x.Username ?? "").Trim().Equals((Username ?? "").Trim(), StringComparison.OrdinalIgnoreCase) &&
                (x.Contraseña ?? "").Trim() == (Contraseña ?? "").Trim());

            if (usuario != null)
            {
                // Guardamos los datos básicos
                HttpContext.Session.SetString("Mat", usuario.Username?.Trim() ?? "");
                HttpContext.Session.SetInt32("IdUsuario", usuario.IdUsuario);
                HttpContext.Session.SetInt32("IdPerfil", usuario.IdPerfil);

                // --- AGREGA ESTAS DOS LÍNEAS PARA EL LAYOUT ---
                HttpContext.Session.SetString("UsuarioNombre", usuario.Nombre?.Trim() ?? "");
                HttpContext.Session.SetString("UsuarioPaterno", usuario.Paterno?.Trim() ?? "");

                // ... resto de tu código
           // 4. CARGAMOS EL PROGRESO (Igual que el original)
            try
                {
                    var PUP = _db.GetProgresoUsuarioPlataforma(usuario.Username);
                    if (PUP != null)
                    {
                        if (PUP.IdCPA > 0) HttpContext.Session.SetInt32("IdCPA", PUP.IdCPA);
                        if (PUP.IdSeguimiento > 0) HttpContext.Session.SetInt32("IdSeguimiento", PUP.IdSeguimiento);
                    }
                }
                catch { /* Ignoramos si falla el progreso para dejar entrar */ }

                // 5. REDIRECCIÓN AL HOME (Sin LinkGenerator externo)
                return RedirectToAction("Index", "Home");
            }

            // Si falla, mandamos el mensaje a la vista
            ViewBag.Message = "Matrícula o contraseña incorrecta.";
            return View();
        }

        // LOGOUT: Limpia todo y regresa al login
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index");
        }
    }
}