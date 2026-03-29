using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EstadiasUTTN.Models;
using EstadiasUTTN.ViewModel;

namespace EstadiasUTTN.Controllers
{
    [CustomAuthorize(Users = "1,4,1014")]
    public class HistSegAdminController : Controller
    {
        private readonly DBConnection db = new DBConnection();
        private List<Años> ListaAño = new List<Años>();
        private List<Periodos> ListaPeriodo = new List<Periodos>();

        public HistSegAdminController()
        {
            // Catálogos
            ListaAño = db.GetAño();
            ListaPeriodo = db.GetPeriodo();
        }

        // Helper: ids de todas las áreas (para master)
        private List<int> GetAllAreaIds()
        {
            var raw = db.GetAreas();                    // lo que sea que devuelva (List<Algo>)
            if (raw == null) return new List<int>();

            var list = raw as System.Collections.IEnumerable;
            if (list == null) return new List<int>();

            var ids = new List<int>();

            foreach (var item in list)
            {
                // Busca propiedad IdArea sin importar el tipo concreto
                var prop = item.GetType().GetProperty("IdArea");
                if (prop == null) continue;

                var val = prop.GetValue(item, null);
                if (val is int id && id > 0)
                    ids.Add(id);
            }

            return ids.Distinct().ToList();
        }


        // GET: HistSegAdmin
        public ActionResult Index()
        {
            ViewBag.lAño = ListaAño;
            ViewBag.lPeriodo = ListaPeriodo;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Index(int ida, int idp)
        {
            ViewBag.lAño = ListaAño;
            ViewBag.lPeriodo = ListaPeriodo;

            var usuario = System.Web.HttpContext.Current.Session["Usuario"] as Usuario;
            if (usuario == null)
            {
                // Sesión perdida: regresamos solo con filtros
                return View();
            }

            List<SeguimientoAdministrativo> resultados;

            if (usuario.IdPerfil == 1)
            {
                // MASTER: juntar TODAS las áreas
                var acumulado = new List<SeguimientoAdministrativo>();
                foreach (var areaId in GetAllAreaIds())
                {
                    var parte = db.GetHistSeguimientoAdministrativos(areaId, ida, idp);
                    if (parte != null && parte.Count > 0)
                        acumulado.AddRange(parte);
                }

                // Quitar duplicados si el SP pudiera traer repetidos.
                // Preferimos agrupar por Id_SegimientoAdmin si viene poblado, si no, por Username.
                resultados = acumulado
                    .GroupBy(x => x.Id_SegimientoAdmin > 0 ? (object)x.Id_SegimientoAdmin : (object)x.Username)
                    .Select(g => g.First())
                    .ToList();
            }
            else
            {
                // COORDINADOR: solo su área
                int idarea = usuario.IdArea; // más seguro que usar un campo calculado en el ctor
                resultados = db.GetHistSeguimientoAdministrativos(idarea, ida, idp) ?? new List<SeguimientoAdministrativo>();
            }

            return View(resultados);
        }
    }
}