using EstadiasUTTN.Models;
using Rotativa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using ProyectoIntegracion.Functionalities;

namespace EstadiasUTTN.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            if (Session["Usuario"] == null)
            {
                return Redirect(LinkGenerator.Create("login", "Home/Index"));
            }

            return View();
        }
    }
}