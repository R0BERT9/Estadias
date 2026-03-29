using EstadiasUTTN.Models;
using EstadiasUTTN.ViewModel;
using System.Collections.Generic;
using System.Web.Mvc;

namespace EstadiasUTTN.Controllers
{
    [CustomAuthorize(Users = "1,4,1014")]
    public class AlumnoValidacionController : Controller
    {
        DBConnection db = new DBConnection();

        // Acción para mostrar todos los alumnos validados del área de la sesión actual
        public ActionResult Busqueda()
        {
            if (Session["Area"] == null)
            {
                ViewBag.Mensaje = "No hay área en sesión";
                return View(new List<IndexValidacion>());
            }

            int area = (int)Session["Area"];
            var listaValidados = db.GetIndexValidacion(area);

            return View(listaValidados);
        }
    }
}