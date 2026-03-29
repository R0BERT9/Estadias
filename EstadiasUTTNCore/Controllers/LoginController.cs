using EstadiasUTTNCore.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using EstadiasUTTNCore.Functionalities;
using System.Diagnostics;
using System.Net;
using System.Net.Mail;
using System.Security.Claims;

namespace EstadiasUTTNCore.Controllers
{
    public class LoginController : Controller
    {
        private readonly DBConnection _db;
        private readonly IConfiguration _config;

        public LoginController(DBConnection db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        public IActionResult Index(string redirect = "")
        {
            // 1. Limpiamos sesión y obtenemos el token de la cookie
            HttpContext.Session.Clear();
            string token = Request.Cookies["tkn"];

            // 2. Borramos la cookie para que no se use dos veces (Seguridad)
            Response.Cookies.Delete("tkn", new CookieOptions
            {
                Domain = _config["AppSettings:CookieDomain"]
            });

            if (!string.IsNullOrEmpty(token))
            {
                try
                {

                    // ... dentro del try del Index
                    string connUsuariosStr = _config.GetConnectionString("usuarios_model_db");

                    // 1. Configuramos las opciones para SQL Server manualmente
                    var optionsBuilder = new DbContextOptionsBuilder<EstadiasUTTNCore.Models.GestionUsuarios.usuarios_model_db>();
                    optionsBuilder.UseSqlServer(connUsuariosStr);

                    // 2. Pasamos las 'options' al constructor en lugar del string
                    var contextoUsuarios = new EstadiasUTTNCore.Models.GestionUsuarios.usuarios_model_db(optionsBuilder.Options);

                    // 3. Ahora sí consumimos el token
                    string strId = ExternalLoginToken.Consume(contextoUsuarios, token);



                    if (string.IsNullOrEmpty(strId)) return Redirect(EstadiasUTTNCore.Functionalities.LinkGenerator.Create("login", "Home/Unauthorized"));
                    string[] sections = strId.Split('/');
                    var oid = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

                    // 4. Validaciones de Seguridad contra el SubDominio de Estadías
                    if (int.TryParse(sections[0], out int id)
                        && sections[1] == oid
                        && sections[2] == _config["AppSettings:SubDomain"])
                    {
                        var usuario = _db.GetAllUsuarios().FirstOrDefault(x => x.IdUsuario == id);
                        if (usuario != null)
                        {
                            // 5. Mapeo de sesión en .NET 10
                            HttpContext.Session.SetString("Mat", usuario.Username ?? "");
                            HttpContext.Session.SetInt32("IdUsuario", usuario.IdUsuario);
                            HttpContext.Session.SetInt32("IdPerfil", usuario.IdPerfil);
                            HttpContext.Session.SetInt32("Area", usuario.IdArea);

                            ProgresoUsuarioPlataforma PUP = _db.GetProgresoUsuarioPlataforma(usuario.Username);
                            if (PUP.IdCPA > 0) HttpContext.Session.SetInt32("IdCPA", PUP.IdCPA);
                            if (PUP.IdSeguimiento > 0) HttpContext.Session.SetInt32("IdSeguimiento", PUP.IdSeguimiento);

                            return Redirect(EstadiasUTTNCore.Functionalities.LinkGenerator.Create(_config["AppSettings:SubDomain"], redirect));
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Error consumiendo token: " + ex.Message);
                }

                return Redirect(EstadiasUTTNCore.Functionalities.LinkGenerator.Create("login", "Home/Unauthorized"));
            }

            // --- AQUÍ ES EL CAMBIO ---
            // En lugar de redireccionar siempre, preguntamos si estamos en LOCALHOST
            if (_config["LinkConfig:CookieDomain"] == "localhost")
            {
                // Esto cargará la vista Views/Login/Index.cshtml en lugar de sacarte al sitio de la UTTN
                return View();
            }

            // Si no es localhost, entonces sí redirigimos al login central
            return Redirect(EstadiasUTTNCore.Functionalities.LinkGenerator.Create("login", "Home/Index"));

            // Si no hay token, mandamos al login central de la universidad
        }

        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return Redirect(EstadiasUTTNCore.Functionalities.LinkGenerator.Create("login", "Usuarios/CerrarSesion"));
        }

        [HttpGet]
        public IActionResult ClearSession()
        {
            HttpContext.Session.Clear();
            return Content("Sesión cerrada en estadías...");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Recovery(Usuario usuario, string CorreoAlt)
        {
            if (usuario.Username != null)
            {
                var datos = _db.GetAllUsuarios().FirstOrDefault(x =>
                    x.Username == usuario.Username &&
                    x.CorreoElectronico.ToLower().Trim() == (usuario.CorreoElectronico ?? "").ToLower().Trim());

                if (datos == null)
                {
                    ViewBag.Mensaje = "No existe un usuario con esos datos.";
                    return View(usuario);
                }

                try
                {
                    using (MailMessage m = new MailMessage())
                    {
                        m.From = new MailAddress("uttn.tutorias@gmail.com", "Recuperación de contraseña - Estadías");
                        m.To.Add(datos.CorreoElectronico);
                        if (!string.IsNullOrEmpty(CorreoAlt)) m.To.Add(CorreoAlt);

                        // Copias institucionales por Área UTTN
                        string copia = datos.IdArea switch
                        {
                            1 => "myriam.benitez@uttn.mx",
                            3 => "Claudia.delarosa@uttn.mx",
                            4 or 6 => "alma.lechuga@uttn.mx",
                            5 => "carmen.garcia@uttn.mx",
                            2 => "silvia.dorado@uttn.mx",
                            _ => ""
                        };
                        if (!string.IsNullOrEmpty(copia)) m.To.Add(copia);

                        m.Subject = "Credenciales de Acceso - Estadías";
                        m.Body = $"<h3>Estimado Alumno</h3><br/>Usuario: {datos.Username}<br/>Contraseña: {datos.Contraseña}";
                        m.IsBodyHtml = true;

                        using (SmtpClient smtp = new SmtpClient("smtp.gmail.com", 587))
                        {
                            smtp.Credentials = new NetworkCredential("uttn.tutorias@gmail.com", "xhxrfrfpxhaipohw");
                            smtp.EnableSsl = true;
                            smtp.Send(m);
                        }
                    }
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("Error envío correo: " + ex.Message);
                    ViewBag.Mensaje = "Favor de introducir un correo válido.";
                    return View(usuario);
                }
                return RedirectToAction("Index");
            }
            return View(usuario);
        }
        [HttpPost]
        public IActionResult Index(string Username, string Contraseña)
        {
            var listaUsuarios = _db.GetAllUsuarios();

            if (listaUsuarios == null || !listaUsuarios.Any())
            {
                ViewBag.Message = "Error: No se pudieron cargar los usuarios de la base de datos.";
                return View();
            }

            var usuario = listaUsuarios.FirstOrDefault(x =>
                (x.Username ?? "").Trim().Equals((Username ?? "").Trim(), StringComparison.OrdinalIgnoreCase) &&
                (x.Contraseña ?? "").Trim() == (Contraseña ?? "").Trim());

            if (usuario != null)
            {
                // 1. Guardamos los datos básicos
                HttpContext.Session.SetString("Mat", usuario.Username.Trim());
                HttpContext.Session.SetString("UsuarioNombre", usuario.Nombre?.Trim() ?? "");
                HttpContext.Session.SetString("UsuarioPaterno", usuario.Paterno?.Trim() ?? "");
                HttpContext.Session.SetInt32("IdUsuario", usuario.IdUsuario);
                HttpContext.Session.SetInt32("IdPerfil", usuario.IdPerfil);
                HttpContext.Session.SetInt32("Area", usuario.IdArea);

                // 2. CARGAMOS EL PROGRESO (Exactamente igual a tu lógica vieja)
                // 2. CARGAMOS EL PROGRESO (Exactamente igual a tu lógica vieja)
                try
                {
                    var PUP = _db.GetProgresoUsuarioPlataforma(usuario.Username);

                    // --- LÍNEAS DE DEBUG ---
                    if (PUP == null)
                    {
                        Debug.WriteLine("=== DEBUG: El método devolvió PUP como NULL ===");
                    }
                    else
                    {
                        Debug.WriteLine($"=== DEBUG: CPA traído de la base: {PUP.IdCPA} ===");
                        Debug.WriteLine($"=== DEBUG: Seguimiento traído de la base: {PUP.IdSeguimiento} ===");

                        if (PUP.IdCPA > 0) HttpContext.Session.SetInt32("IdCPA", PUP.IdCPA);
                        if (PUP.IdSeguimiento > 0) HttpContext.Session.SetInt32("IdSeguimiento", PUP.IdSeguimiento);
                    }
                    // -----------------------
                }
                catch (Exception ex)
                {
                    Debug.WriteLine("ERROR AL TRAER EL PROGRESO (CPA/SEGUIMIENTO): " + ex.Message);
                }

                return RedirectToAction("Index", "Home");
            }

            ViewBag.Message = "Matrícula o contraseña incorrecta.";
            return View();
        }

    }
}