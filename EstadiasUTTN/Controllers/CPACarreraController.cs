using EstadiasUTTN.Controllers;
using EstadiasUTTN.Models;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Web;
using System.Web.Mvc;
using EstadiasUTTN.Models;
using EstadiasUTTN.ViewModel;
using Rotativa;

namespace EstadiasUTTN.Controllers
{
    [CustomAuthorize(Users = "1,4,1014")]
    public class CPACarreraController : Controller
    {
        DBConnection db = new DBConnection();

        // Catálogos
        List<CPA> ListaCPA = new List<CPA>();
        List<Perfil> ListaPerfil = new List<Perfil>();
        List<Grado> ListaGrado = new List<Grado>();
        List<Grupo> ListaGrupo = new List<Grupo>();
        List<Turno> ListaTurno = new List<Turno>();
        List<Area> ListaArea = new List<Area>();            // Area1
        List<Años> ListaAño = new List<Años>();
        List<Periodos> ListaPeriodo = new List<Periodos>();
        List<Usuario> ListaUsuario = new List<Usuario>();
        List<IndexAlumno> Alumnos2 = new List<IndexAlumno>();
        List<Carrera> ListaCarreras = new List<Carrera>();  // Tabla Carrera (IdArea, Area, CarreraAlumno, ...)

        public CPACarreraController()
        {
            // Catálogos estables
            ListaCPA = db.GetCPA();
            ListaPerfil = db.GetPerfiles();
            ListaGrado = db.GetGrados();
            ListaGrupo = db.GetGrupos();
            ListaTurno = db.GetTurnos();

            // Mostramos Area1.Carrera en el grid, pero el combo lo deduplicamos con Carrera.Area
            ListaArea = db.GetAreas();         // Area1
            ListaCarreras = db.GetCarrera();   // Carrera

            ListaUsuario = db.GetUsuarios();
            ListaAño = db.GetAño();
            ListaPeriodo = db.GetPeriodo();
        }

        // ---------------- utilidades ----------------
        private static string NormalizeKey(string s)
        {
            if (string.IsNullOrWhiteSpace(s)) return "";
            var formD = s.Trim().Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder(formD.Length);
            foreach (var ch in formD)
            {
                var uc = CharUnicodeInfo.GetUnicodeCategory(ch);
                if (uc != UnicodeCategory.NonSpacingMark) sb.Append(ch);
            }
            return sb.ToString().ToUpperInvariant();
        }

        private bool IsAdmin()
        {
            int idPerfil = (Session["IdPerfil"] != null) ? Convert.ToInt32(Session["IdPerfil"]) : 0;
            return (idPerfil == 1 || idPerfil == 1014);
        }

        /// Mapa: clave normalizada del nombre de área (tabla Carrera.Area) -> lista de IdArea
        private Dictionary<string, List<int>> BuildCarreraMap()
        {
            return (ListaCarreras ?? new List<Carrera>())
                .Where(c => !string.IsNullOrWhiteSpace(c.Area))
                .GroupBy(c => NormalizeKey(c.Area))
                .ToDictionary(
                    g => g.Key,
                    g => g.Select(x => x.IdArea).Distinct().ToList()
                );
        }

        /// Combo para el select (texto mostrado = Carrera.Area)
        private List<SelectListItem> BuildCarreraCombo(Dictionary<string, List<int>> carreraMap)
        {
            var items = new List<SelectListItem>();

            foreach (var kv in carreraMap.OrderBy(k => k.Key))
            {
                var repIdArea = kv.Value.First();
                var display = ListaCarreras.FirstOrDefault(c => c.IdArea == repIdArea)?.Area ?? "";
                items.Add(new SelectListItem { Value = repIdArea.ToString(), Text = display });
            }
            return items;
        }

        /// Carga CPAs para un conjunto de IdArea y deduplica por IdCPA
        private List<CPACarrera> LoadCPAs(IEnumerable<int> areaIds)
        {
            var all = new List<CPACarrera>();
            foreach (var id in (areaIds ?? Enumerable.Empty<int>()).Distinct())
            {
                var chunk = db.GetCPACarrera(id);
                if (chunk != null) all.AddRange(chunk);
            }
            return all
                .GroupBy(x => x.IdCPA)
                .Select(g => g.First())
                .OrderBy(x => x.Nombre)
                .ToList();
        }

        /// Para Admin/Master: todas las áreas; para coordinador: solo su área
        private List<CPACarrera> BuildCPAsForCurrentUser()
        {
            if (IsAdmin())
            {
                var areaIds = (ListaArea ?? new List<Area>()).Select(a => a.IdArea).Distinct();
                return LoadCPAs(areaIds);
            }
            else
            {
                int idarea = (Session["Area"] != null) ? Convert.ToInt32(Session["Area"]) : 0;
                return LoadCPAs(new[] { idarea });
            }
        }

        // ---------------- Index con filtro por área (GET) ----------------
        public ActionResult Index(int? idareaFiltro)
        {
            // Armar combo desde la tabla Carrera (campo Area)
            var carreraMap = BuildCarreraMap();
            ViewBag.lCarreras = BuildCarreraCombo(carreraMap);
            ViewBag.selCarrera = idareaFiltro;

            List<CPACarrera> modelo;

            if (IsAdmin())
            {
                if (idareaFiltro.HasValue && idareaFiltro.Value > 0)
                {
                    // Buscar el nombre de área (tabla Carrera) del IdArea seleccionado
                    var filaCarrera = ListaCarreras.FirstOrDefault(c => c.IdArea == idareaFiltro.Value);
                    var key = NormalizeKey(filaCarrera?.Area);

                    // Todas las IdArea que comparten esa denominación de área
                    var ids = carreraMap.ContainsKey(key) ? carreraMap[key]
                                                          : new List<int> { idareaFiltro.Value };

                    modelo = LoadCPAs(ids);
                }
                else
                {
                    // Sin filtro → todas las áreas
                    var allIds = (ListaArea ?? new List<Area>()).Select(a => a.IdArea).Distinct();
                    modelo = LoadCPAs(allIds);
                }
            }
            else
            {
                int idarea = Convert.ToInt32(Session["Area"] ?? 0);
                modelo = LoadCPAs(new[] { idarea });
            }

            return View(modelo);
        }

        // ---------------- Resto de acciones ----------------
        public ActionResult Details(int? id)
        {
            if (id == null) return RedirectToAction("Index");

            var lista = BuildCPAsForCurrentUser();
            CPACarrera cpa = lista.FirstOrDefault(x => x.IdCPA == id);
            if (cpa == null) return RedirectToAction("Index");

            var usuario = ListaUsuario.FirstOrDefault(x => x.Username == cpa.IdUsuario);
            ViewBag.Password = usuario != null ? usuario.Contraseña : "";
            return View(cpa);
        }

        public ActionResult Edit(int? id)
        {
            if (id == null) return RedirectToAction("Index");

            CPA cpa = ListaCPA.FirstOrDefault(x => x.IdCPA == id);
            ViewBag.Area = ListaArea;
            ViewBag.Grado = ListaGrado;
            ViewBag.Grupo = ListaGrupo;
            ViewBag.Turno = ListaTurno;
            ViewBag.Año = ListaAño;
            ViewBag.Periodo = ListaPeriodo;
            ViewBag.Usuario = ListaUsuario;

            if (cpa != null) return View(cpa);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult Edit(CPA cpa)
        {
            if (ModelState.IsValid)
            {
                db.SetCPA2(cpa, 2);
                TempData["EditSuccess"] = "La carta de presentación ha sido editado.";
                return RedirectToAction("Index");
            }
            return View(cpa);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null) return RedirectToAction("Index");

            CPA cpa = ListaCPA.FirstOrDefault(x => x.IdCPA == id);
            if (cpa != null) return View(cpa);
            return RedirectToAction("Index");
        }

        [HttpPost]
        public ActionResult Delete(int? id, CPA cpa)
        {
            if (id == null) return RedirectToAction("Index");
            cpa.IdCPA = (int)id;
            db.SetCPA2(cpa, 3);
            TempData["DeleteSuccess"] = "La carta de presentación ha sido eliminada.";
            return RedirectToAction("Index");
        }

        public ActionResult Print() => View(BuildCPAsForCurrentUser());

        private ActionResult BuildPdf(int id)
        {
            var lista = BuildCPAsForCurrentUser();
            CPACarrera cpadetails = lista.FirstOrDefault(e => e.IdCPA == id);
            if (cpadetails == null) return RedirectToAction("Index");

            // Obtener configuración de firma/sello según el área del usuario logueado
            var firmaSello = GetFirmaSelloBySesionArea();
            ViewBag.FirmaSelloArea = firmaSello;

            var report = new PartialViewAsPdf("~/Views/CPACarrera/PrintVE.cshtml", cpadetails)
            {
                PageSize = Rotativa.Options.Size.Letter,
                PageMargins = new Rotativa.Options.Margins(0, 0, 0, 0)
            };
            Response.Headers.Add("Content-Disposition", $"inline; filename=\"{cpadetails.Nombre}.pdf\"");
            return report;
        }


        public ActionResult PrintPartialViewToPdf(int id) => BuildPdf(id);
        public ActionResult Print2() => View(BuildCPAsForCurrentUser());
        public ActionResult PrintPartialViewToPdf2(int id) => BuildPdf(id);
        public ActionResult Print3() => View(BuildCPAsForCurrentUser());
        public ActionResult PrintPartialViewToPdf3(int id) => BuildPdf(id);
        public ActionResult Print4() => View(BuildCPAsForCurrentUser());
        public ActionResult PrintPartialViewToPdf4(int id) => BuildPdf(id);

        // IndexAlumno
        public ActionResult IndexAlumno()
        {
            foreach (IndexAlumno a in Alumnos2)
                a.Etapa = db.GetEtapa(a.IdIndex);
            return View(Alumnos2);
        }

        [HttpPost]
        public ActionResult IndexAlumno(int IdIndex, int Etapa)
        {
            db.SetAsesorAlumnoEtapa(IdIndex, Etapa);
            foreach (IndexAlumno a in Alumnos2)
                a.Etapa = db.GetEtapa(a.IdIndex);
            return View(Alumnos2);
        }

        private FirmaSelloArea GetFirmaSelloBySesionArea()
        {
            int idAreaSesion = 0;

            try
            {
                if (Session["Area"] != null)
                {
                    int.TryParse(Session["Area"].ToString(), out idAreaSesion);
                }
            }
            catch
            {
                idAreaSesion = 0;
            }

            if (idAreaSesion <= 0) return null;

            var lista = db.GetFirmasSellosArea() ?? new List<FirmaSelloArea>();
            // Tomamos la configuración activa de esa área
            return lista.FirstOrDefault(f => f.IdArea == idAreaSesion && f.Activo);
        }

    }


}