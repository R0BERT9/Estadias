using ProyectoIntegracion.Functionalities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace EstadiasUTTN.Models
{
    public class CustomAuthorize : AuthorizeAttribute
    {
        public string Users { get; set; }

        private string accion = "Index";
        private string control = "Login";

        protected override bool AuthorizeCore(HttpContextBase httpContext)
        {
            if (httpContext.Session["Usuario"] == null)
            {
                System.Diagnostics.Debug.WriteLine("No hay usuario en sesión");
                return false;
            }
            else if (Users != null && Users != string.Empty)
            {
                Usuario userLogged = (Usuario)httpContext.Session["Usuario"];
                System.Diagnostics.Debug.WriteLine($"Usuario en sesión: {userLogged.Username}, IdPerfil: {userLogged.IdPerfil}");
                string[] us = Users.Split(',');
                foreach (string u in us)
                {
                    if (u == userLogged.IdPerfil.ToString())
                        return true;
                }
            }
            accion = "Restringido";
            control = "Home";
            return false;
        }

        protected override void HandleUnauthorizedRequest(AuthorizationContext filterContext)
        {
            filterContext.Result = new RedirectResult(LinkGenerator.Create("login", "Home/Unauthorized"));
        }
    }
}