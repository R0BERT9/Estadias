using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using EstadiasUTTNCore.Functionalities;
using System.Text.Json; // Para deserializar el usuario de la sesión

namespace EstadiasUTTNCore.Models
{
    public class CustomAuthorize : ActionFilterAttribute, IAuthorizationFilter
    {
        public string Users { get; set; }

        public void OnAuthorization(AuthorizationFilterContext context)
        {
            var session = context.HttpContext.Session;
            // En .NET 10, la sesión guarda strings o bytes. 
            // Necesitamos obtener el string del usuario.
            string usuarioJson = session.GetString("Usuario");

            if (string.IsNullOrEmpty(usuarioJson))
            {
                System.Diagnostics.Debug.WriteLine("No hay usuario en sesión");
                RedirectToLogin(context);
                return;
            }

            // Deserializamos el objeto Usuario que ya limpiamos antes
            var userLogged = JsonSerializer.Deserialize<Usuario>(usuarioJson);

            if (!string.IsNullOrEmpty(Users))
            {
                System.Diagnostics.Debug.WriteLine($"Usuario: {userLogged.Username}, IdPerfil: {userLogged.IdPerfil}");

                string[] allowedProfiles = Users.Split(',');
                bool isAuthorized = allowedProfiles.Any(p => p.Trim() == userLogged.IdPerfil.ToString());

                if (isAuthorized)
                {
                    return; // El usuario tiene permiso, salimos sin hacer nada (permitimos el acceso)
                }
            }

            // Si llegamos aquí, es que no tiene permiso
            RedirectToRestricted(context);
        }

        private void RedirectToLogin(AuthorizationFilterContext context)
        {
            // Usamos tu LinkGenerator modernizado con el nombre completo para evitar ambigüedad
            var url = EstadiasUTTNCore.Functionalities.LinkGenerator.Create("login", "Home/Unauthorized");
            context.Result = new RedirectResult(url);
        }

        private void RedirectToRestricted(AuthorizationFilterContext context)
        {
            // Redirige a Home/Restringido si está logueado pero no tiene el perfil correcto
            context.Result = new RedirectToActionResult("Restringido", "Home", null);
        }
    }
}