using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EstadiasUTTN.Models;
using EstadiasUTTN.ViewModel;

namespace EstadiasUTTN.Controllers
{
    [CustomAuthorize(Users = "1,4,1014")]
    public class HistIndexCoordAlumController : Controller
    {
        static List<IndexAsesorAlumno> Alumnos = new List<IndexAsesorAlumno>();
        DBConnection db = new DBConnection();
        List<Años> ListaAño = new List<Años>();
        List<Periodos> ListaPeriodo = new List<Periodos>();

        public HistIndexCoordAlumController()
        {
            ListaAño = db.GetAño();
            ListaPeriodo = db.GetPeriodo();
        }

        // ========= Helpers para Master (idéntico patrón al otro controller) =========
        private static string ResolveConnectionString()
        {
            // Permite forzar por appSettings si lo desean:
            var forcedName = ConfigurationManager.AppSettings["MainConnectionName"];
            if (!string.IsNullOrWhiteSpace(forcedName))
            {
                var forced = ConfigurationManager.ConnectionStrings[forcedName];
                if (forced != null && !string.IsNullOrWhiteSpace(forced.ConnectionString))
                    return forced.ConnectionString;
            }

            // Candidatos típicos del proyecto
            var candidates = new[]
            {
                "estadias_model_db",
                "ModeloPlataforma",
                "tutorias_model_db",
                "usuarios_model_db",
                "DefaultConnection"
            };

            foreach (var name in candidates)
            {
                var cs = ConfigurationManager.ConnectionStrings[name];
                if (cs != null && IsServerConnection(cs.ConnectionString))
                    return cs.ConnectionString;
            }

            // Recorremos todas
            var all = ConfigurationManager.ConnectionStrings;
            foreach (ConnectionStringSettings cs in all)
            {
                if (cs == null) continue;
                if (IsServerConnection(cs.ConnectionString))
                    return cs.ConnectionString;
            }

            throw new InvalidOperationException("No se encontró una cadena de conexión SQL Server válida.");
        }

        private static bool IsServerConnection(string conn)
        {
            if (string.IsNullOrWhiteSpace(conn)) return false;
            var lower = conn.ToLowerInvariant();
            if (lower.Contains("attachdbfilename") || lower.Contains("app_data") ||
                lower.Contains("aspnetdb.mdf") || lower.Contains("localdb") ||
                lower.Contains("mssqllocaldb"))
                return false;

            return (lower.Contains("data source=") || lower.Contains("server=")) &&
                   !lower.Contains("attachdbfilename");
        }

        private List<int> GetAllAreaIds()
        {
            // Trae el catálogo de áreas desde DBConnection
            var areas = db.GetAreas(); // Devuelve una lista con propiedades IdArea, nombre

            // Si 'areas' es null, usamos Enumerable.Empty<int>()
            // Así no necesitamos referenciar el tipo concreto (Area/Areas)
            return (areas?.Select(a => a.IdArea) ?? Enumerable.Empty<int>())
                .Where(id => id > 0)
                .Distinct()
                .ToList();
        }


        // =========================================================================

        // GET: Historial (carga filtros; sin datos aún)
        public ActionResult IndexCoordinador()
        {
            ViewBag.lAño = ListaAño;
            ViewBag.lPeriodo = ListaPeriodo;
            return View(); // la vista ya tolera Model = null
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult IndexCoordinador(int ida, int idp)
        {
            ViewBag.lAño = ListaAño;
            ViewBag.lPeriodo = ListaPeriodo;

            var usuario = System.Web.HttpContext.Current.Session["Usuario"] as Usuario;
            if (usuario == null)
                return View(); // sesión perdida

            var acumulado = new List<IndexAsesorAlumno>();

            if (usuario.IdPerfil == 1)
            {
                var todo = new List<IndexAsesorAlumno>();

                // 1) Descubrir áreas
                var areas = GetAllAreaIds();

                // 2) Para cada área, buscar uno o más usuarios de esa área
                //    (usa lo que tengas: GetCPA() o una consulta a Usuario1)
                var cpas = db.GetCPA() ?? new List<CPA>(); // CPA: { IdUsuario, IdArea, ... }

                foreach (var areaId in areas)
                {
                    // usuarios “representativos” de esta área
                    var usuariosDeArea = cpas
                        .Where(c => c.IdArea == areaId && !string.IsNullOrWhiteSpace(c.IdUsuario))
                        .Select(c => c.IdUsuario)
                        .Distinct()
                        .Take(5) // no dispares cientos por seguridad (ajusta si hace falta)
                        .ToList();

                    // fallback si no hay registro en CPA (busca en Usuario1 coordinadores de esa área)
                    if (usuariosDeArea.Count == 0)
                    {
                        usuariosDeArea = db.GetUsuarios2() // o el método que tengas
                            .Where(u => u.IdArea == areaId /* && (u.IdPerfil==4 || u.IdPerfil==1014) */)
                            .Select(u => u.Username)
                            .Distinct()
                            .Take(5)
                            .ToList();
                    }

                    // 3) Probar con cada usuario de esa área
                    //    Nota: según cómo esté el SP, usa 4/1014 o conserva 1; lo normal es 4.
                    foreach (var user in usuariosDeArea)
                    {
                        var parte = db.GetHistCPAAsesor(areaId, user, user, 4, ida, idp);
                        if (parte != null && parte.Count > 0)
                        {
                            todo.AddRange(parte);
                            break; // con un usuario que devuelva datos alcanza para esta área
                        }
                    }

                    // si ningún user devolvió, esta área quizá no tiene histórico para ese año/periodo
                }

                // Quitar duplicados (por matrícula o por IdIndex si prefieres)
                Alumnos = todo
                    .GroupBy(x => x.IdUsuario ?? string.Empty)
                    .Select(g => g.First())
                    .ToList();
            }

            else
            {
                // Coordinador: solo su área (como ya lo tenías)
                Alumnos = db.GetHistCPAAsesor(usuario.IdArea, usuario.Username, usuario.Username, usuario.IdPerfil, ida, idp);
            }

            // cargar Etapa para cada registro válido
            foreach (var a in Alumnos)
            {
                if (a.IdIndex > 0)
                    a.Etapa = db.GetEtapa(a.IdIndex);
            }

            return View(Alumnos);
        }
    }
}