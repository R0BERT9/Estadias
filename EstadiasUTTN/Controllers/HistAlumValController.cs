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
    public class HistAlumValController : Controller
    {
        static List<Area> ListaAreas = new List<Area>();
        static List<IndexValidacion> ListaModels = new List<IndexValidacion>();
        static List<Grado> ListaGrados = new List<Grado>();
        static List<Grupo> ListaGrupos = new List<Grupo>();
        static List<Turno> ListaTurnos = new List<Turno>();
        static List<Avances> ListaAvances = new List<Avances>();
        static List<CPA> ListaCPAS = new List<CPA>();
        DBConnection db = new DBConnection();

        List<Años> ListaAño = new List<Años>();
        List<Periodos> ListaPeriodo = new List<Periodos>();

        public HistAlumValController()
        {
            ListaAreas = db.GetAreas();
            ListaGrados = db.GetGrados();
            ListaGrupos = db.GetGrupos();
            ListaCPAS = db.GetCPA();

            ListaAño = db.GetAño();
            ListaPeriodo = db.GetPeriodo();
        }

        // === Helper: Ids de TODAS las áreas (sin depender del tipo concreto) ===
        private List<int> GetAllAreaIds()
        {
            var raw = db.GetAreas();
            if (raw == null) return new List<int>();

            var list = raw as System.Collections.IEnumerable;
            if (list == null) return new List<int>();

            var ids = new List<int>();
            foreach (var item in list)
            {
                var prop = item.GetType().GetProperty("IdArea");
                if (prop == null) continue;
                var val = prop.GetValue(item, null);
                if (val is int id && id > 0) ids.Add(id);
            }
            return ids.Distinct().ToList();
        }

        // GET
        public ActionResult Busqueda()
        {
            ViewBag.lAño = ListaAño;
            ViewBag.lPeriodo = ListaPeriodo;
            return View();
        }

        // POST
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Busqueda(int ida, int idp)
        {
            ViewBag.lAño = ListaAño;
            ViewBag.lPeriodo = ListaPeriodo;

            // Detectar si es Master (por Usuario o por IdPerfil suelto en Session)
            var usuario = System.Web.HttpContext.Current.Session["Usuario"] as Usuario;
            bool esAdmin = (usuario != null && usuario.IdPerfil == 1);
            if (!esAdmin && System.Web.HttpContext.Current.Session["IdPerfil"] != null)
            {
                int idPerfil;
                if (int.TryParse(System.Web.HttpContext.Current.Session["IdPerfil"].ToString(), out idPerfil))
                    esAdmin = (idPerfil == 1);
            }

            if (esAdmin)
            {
                // Master: juntar resultados de TODAS las áreas
                var all = new List<IndexValidacion>();
                foreach (var areaId in GetAllAreaIds())
                {
                    var parte = db.GetHistIndexValidacion(areaId, ida, idp);
                    if (parte != null && parte.Count > 0) all.AddRange(parte);
                }

                // Quitar duplicados por matrícula (ajusta si prefieres otro campo)
                ListaModels = all
                    .GroupBy(x => x.Matricula ?? string.Empty)
                    .Select(g => g.First())
                    .ToList();
            }
            else
            {
                // Coordinador: solo su propia área
                int idarea = (int)(System.Web.HttpContext.Current.Session["Area"] ?? 0);
                ListaModels = db.GetHistIndexValidacion(idarea, ida, idp) ?? new List<IndexValidacion>();
            }

            return View(ListaModels);
        }
    }
}