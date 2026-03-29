using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using System.Web.Routing;

namespace EstadiasUTTN
{
    public class RouteConfig
    {
        public static void RegisterRoutes(RouteCollection routes)
        {
            routes.IgnoreRoute("{resource}.axd/{*pathInfo}");

            routes.MapRoute(
                name: "Default",
                url: "{controller}/{action}/{id}",
                defaults: new { controller = "Home", action = "Index", id = UrlParameter.Optional }
            );
            routes.MapRoute("Root", "", new { controller = "Home", action = "Index", id = "" });
            routes.MapRoute(
                name: "saveFile",
                url: "{filename}",
                defaults: new
                {
                    controller = "Solicitud",
                    action = "viewCurriculum",
                    filename = UrlParameter.Optional
                }
            );
        }
    }
}
