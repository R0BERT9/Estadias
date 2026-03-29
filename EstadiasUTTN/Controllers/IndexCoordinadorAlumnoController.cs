using ClosedXML.Excel;
using EstadiasUTTN.Models;
using EstadiasUTTN.ViewModel;
using OfficeOpenXml;
using OfficeOpenXml.Style;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EstadiasUTTN.Controllers
{
    [CustomAuthorize(Users = "1,4,1014")]
    public class IndexCoordinadorAlumnoController : Controller
    {
        // Mantén la lista estática si ya existe en otros lados,
        // pero la rellenamos SIEMPRE por petición para evitar caché viejo.
        static List<IndexAsesorAlumno> Alumnos = new List<IndexAsesorAlumno>();
        DBConnection db = new DBConnection();

        // ==== Helpers de rol/área ====
        private Usuario GetUser() => System.Web.HttpContext.Current.Session["Usuario"] as Usuario;

        private bool IsMaster(Usuario u) => (u != null) && (u.IdPerfil == 1 || u.IdPerfil == 1014);

        private IEnumerable<int> GetAllAreaIds()
        {
            // Usamos la misma fuente que el sistema: CPA (tiene IdArea por alumno)
            var cpas = db.GetCPA() ?? new List<CPA>();
            return cpas.Select(x => x.IdArea).Distinct().OrderBy(x => x).ToList();
        }

        // NUEVO: Mapa matrícula -> nombre de área/carrera
        private Dictionary<string, string> BuildCarreraMap()
        {
            var cpas = db.GetCPA() ?? new List<CPA>();   // IdUsuario, IdArea
            var areas = db.GetAreas() ?? new List<Area>();  // IdArea, nombre

            var areaById = areas.ToDictionary(a => a.IdArea, a => a.nombre);
            var map = new Dictionary<string, string>(StringComparer.OrdinalIgnoreCase);

            foreach (var c in cpas)
            {
                if (string.IsNullOrWhiteSpace(c.IdUsuario)) continue;
                if (!map.ContainsKey(c.IdUsuario))
                    map[c.IdUsuario] = areaById.TryGetValue(c.IdArea, out var nom) ? nom : "Sin carrera";
            }
            return map;
        }

        // Carga alumnos para la vista TABLA (IndexCoordinador)
        private List<IndexAsesorAlumno> LoadAlumnosTabla(Usuario u)
        {
            if (u == null) return new List<IndexAsesorAlumno>();

            // Coordinador (perfil 4): sólo su área
            if (!IsMaster(u))
            {
                var list = db.GetCPAAsesor(u.IdArea, u.Username, u.Username, u.IdPerfil) ?? new List<IndexAsesorAlumno>();
                // Rehidrata etapa
                foreach (var a in list) if (a.IdIndex > 0) a.Etapa = db.GetEtapa(a.IdIndex);
                return list;
            }

            // Master: agregar TODOS por cada área (sin depender de idArea=0)
            var all = new List<IndexAsesorAlumno>();
            foreach (var areaId in GetAllAreaIds())
            {
                var parte = db.GetCPAAsesor(areaId, string.Empty, string.Empty, /*forzamos perfil*/ 1);
                if (parte != null && parte.Count > 0) all.AddRange(parte);
            }
            // Dedupe por matrícula (o usa IdIndex si lo prefieres)
            var merged = all
                .GroupBy(x => x.IdUsuario ?? string.Empty, StringComparer.OrdinalIgnoreCase)
                .Select(g => g.First())
                .ToList();

            foreach (var a in merged) if (a.IdIndex > 0) a.Etapa = db.GetEtapa(a.IdIndex);
            return merged;
        }

        // Carga alumnos para la vista IMG (IndexCoordinadorIMG)
        private List<IndexAsesorAlumno> LoadAlumnosIMG(Usuario u)
        {
            if (u == null) return new List<IndexAsesorAlumno>();

            if (!IsMaster(u))
            {
                var list = db.GetCPAAsesorIMG(u.IdArea, u.Username, u.Username, u.IdPerfil) ?? new List<IndexAsesorAlumno>();
                foreach (var a in list) if (a.IdIndex > 0) a.Etapa = db.GetEtapa(a.IdIndex);
                return list;
            }

            var all = new List<IndexAsesorAlumno>();
            foreach (var areaId in GetAllAreaIds())
            {
                var parte = db.GetCPAAsesorIMG(areaId, string.Empty, string.Empty, 1);
                if (parte != null && parte.Count > 0) all.AddRange(parte);
            }
            var merged = all
                .GroupBy(x => x.IdUsuario ?? string.Empty, StringComparer.OrdinalIgnoreCase)
                .Select(g => g.First())
                .ToList();

            foreach (var a in merged) if (a.IdIndex > 0) a.Etapa = db.GetEtapa(a.IdIndex);
            return merged;
        }

        // ⚠️ Evita tocar la sesión en el constructor: a veces no está lista.
        public IndexCoordinadorAlumnoController() { }

        // ==== Acciones ====

        // GET: tabla
        public ActionResult IndexCoordinador()
        {
            var usuario = GetUser();
            Alumnos = LoadAlumnosTabla(usuario);

            // NUEVO: pasar flags/lookup a la vista
            bool esMaster = IsMaster(usuario);
            ViewBag.EsAdmin = esMaster;
            if (esMaster)
                ViewBag.CarreraPorUsuario = BuildCarreraMap();

            if (ViewBag.EsAdmin == true)
            {
                var carreraDict = ViewBag.CarreraPorUsuario as Dictionary<string, string>;
                if (carreraDict != null)
                {
                    ViewBag.ListaAreas = carreraDict.Values
                        .Where(s => !string.IsNullOrWhiteSpace(s))
                        .Distinct()
                        .OrderBy(s => s)
                        .ToList();
                }
            }

            return View(Alumnos);
        }

        [HttpPost]
        public ActionResult IndexCoordinador(int IdIndex, int Etapa)
        {
            db.SetAsesorAlumnoEtapa(IdIndex, Etapa);

            var usuario = GetUser();
            Alumnos = LoadAlumnosTabla(usuario);

            // NUEVO: pasar flags/lookup a la vista
            bool esMaster = IsMaster(usuario);
            ViewBag.EsAdmin = esMaster;
            if (esMaster)
                ViewBag.CarreraPorUsuario = BuildCarreraMap();

            if (ViewBag.EsAdmin == true)
            {
                var carreraDict = ViewBag.CarreraPorUsuario as Dictionary<string, string>;
                if (carreraDict != null)
                {
                    ViewBag.ListaAreas = carreraDict.Values
                        .Where(s => !string.IsNullOrWhiteSpace(s))
                        .Distinct()
                        .OrderBy(s => s)
                        .ToList();
                }
            }

            return View(Alumnos);
        }

        // GET: IMG
        public ActionResult IndexCoordinadorIMG()
        {
            var usuario = GetUser();
            Alumnos = LoadAlumnosIMG(usuario);

            // NUEVO: pasar flags/lookup a la vista
            bool esMaster = IsMaster(usuario);
            ViewBag.EsAdmin = esMaster;
            if (esMaster)
                ViewBag.CarreraPorUsuario = BuildCarreraMap();

            if (ViewBag.EsAdmin == true)
            {
                var carreraDict = ViewBag.CarreraPorUsuario as Dictionary<string, string>;
                if (carreraDict != null)
                {
                    ViewBag.ListaAreas = carreraDict.Values
                        .Where(s => !string.IsNullOrWhiteSpace(s))
                        .Distinct()
                        .OrderBy(s => s)
                        .ToList();
                }
            }

            return View(Alumnos);
        }

        [HttpPost]
        public ActionResult IndexCoordinadorIMG(int IdIndex, int Etapa)
        {
            db.SetAsesorAlumnoEtapa(IdIndex, Etapa);

            var usuario = GetUser();
            Alumnos = LoadAlumnosIMG(usuario);

            // NUEVO: pasar flags/lookup a la vista
            bool esMaster = IsMaster(usuario);
            ViewBag.EsAdmin = esMaster;
            if (esMaster)
                ViewBag.CarreraPorUsuario = BuildCarreraMap();

            if (ViewBag.EsAdmin == true)
            {
                var carreraDict = ViewBag.CarreraPorUsuario as Dictionary<string, string>;
                if (carreraDict != null)
                {
                    ViewBag.ListaAreas = carreraDict.Values
                        .Where(s => !string.IsNullOrWhiteSpace(s))
                        .Distinct()
                        .OrderBy(s => s)
                        .ToList();
                }
            }

            return View(Alumnos);
        }

        public ActionResult EliminarRevisionOrtografica(int IdIndex)
        {
            db.EliminarEtapa(IdIndex, 6);

            string referer = Request.UrlReferrer?.AbsolutePath ?? "";
            if (referer.Contains("IndexCoordinadorIMG"))
                return RedirectToAction("IndexCoordinadorIMG");

            return RedirectToAction("IndexCoordinador");
        }

        // ==== Export (del compañero) SIN CAMBIOS ====
        public FileResult ExportarAlumnosExcel()
        {
            var usuario = System.Web.HttpContext.Current.Session["Usuario"] as Usuario;
            var alumnos = db.GetCPAAsesor(usuario.IdArea, usuario.Username, usuario.Username, usuario.IdPerfil);
            foreach (var a in alumnos)
                a.Etapa = db.GetEtapa(a.IdIndex);

            using (var workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("Alumnos");
                ws.Cell(1, 1).Value = "Matrícula";
                ws.Cell(1, 2).Value = "Nombre";
                ws.Cell(1, 3).Value = "Grado";
                ws.Cell(1, 4).Value = "Grupo";
                ws.Cell(1, 5).Value = "Turno";
                ws.Cell(1, 6).Value = "Nombre Asesor";
                ws.Cell(1, 7).Value = "Anteproyecto";
                ws.Cell(1, 8).Value = "25%";
                ws.Cell(1, 9).Value = "50%";
                ws.Cell(1, 10).Value = "75%";
                ws.Cell(1, 11).Value = "100%";
                ws.Cell(1, 12).Value = "Revisión Ortográfica";

                var headerRange = ws.Range(1, 1, 1, 12);
                headerRange.Style.Font.Bold = true;
                headerRange.Style.Font.FontSize = 14;
                headerRange.Style.Fill.BackgroundColor = XLColor.LightGray;

                int row = 2;
                foreach (var item in alumnos)
                {
                    ws.Cell(row, 1).Value = item.IdUsuario;
                    ws.Cell(row, 2).Value = item.Nombre;
                    ws.Cell(row, 3).Value = item.Grado;
                    ws.Cell(row, 4).Value = item.Grupo;
                    ws.Cell(row, 5).Value = item.Turno;
                    ws.Cell(row, 6).Value = $"{item.NombreAsesor} {item.Paterno} {item.Materno}";

                    for (int etapa = 1; etapa <= 5; etapa++)
                    {
                        var col = 6 + etapa;
                        bool validado = item.Etapa != null && item.Etapa.Progreso >= etapa;
                        var cell = ws.Cell(row, col);
                        if (validado)
                        {
                            DateTime? fecha = null;
                            switch (etapa)
                            {
                                case 1: fecha = item.Etapa.Etapa1Fecha; break;
                                case 2: fecha = item.Etapa.Etapa2Fecha; break;
                                case 3: fecha = item.Etapa.Etapa3Fecha; break;
                                case 4: fecha = item.Etapa.Etapa4Fecha; break;
                                case 5: fecha = item.Etapa.Etapa5Fecha; break;
                            }
                            cell.Value = fecha.HasValue ? fecha.Value.ToString("dd/MM/yyyy HH:mm") : "";
                            cell.Style.Fill.BackgroundColor = XLColor.LightGreen;
                        }
                        else
                        {
                            cell.Value = "No Validado";
                            cell.Style.Fill.BackgroundColor = XLColor.LightCoral;
                        }
                    }

                    // Revisión Ortografica
                    var celdaValidacion = ws.Cell(row, 12);
                    if (item.Etapa != null && item.Etapa.Progreso >= 6)
                    {
                        string fechaOrtografica = "";
                        if (item.Etapa.GetType().GetProperty("Etapa6Fecha") != null)
                        {
                            var fechaObj = item.Etapa.GetType().GetProperty("Etapa6Fecha").GetValue(item.Etapa, null);
                            if (fechaObj is DateTime fechaValida)
                            {
                                fechaOrtografica = fechaValida.ToString("dd/MM/yyyy HH:mm");
                            }
                        }
                        celdaValidacion.Value = string.IsNullOrEmpty(fechaOrtografica) ? "Validado" : fechaOrtografica;
                        celdaValidacion.Style.Fill.BackgroundColor = XLColor.LightGreen;
                    }
                    else
                    {
                        celdaValidacion.Value = "No Validado";
                        celdaValidacion.Style.Fill.BackgroundColor = XLColor.LightCoral;
                    }
                    row++;
                }

                ws.Columns().AdjustToContents();

                using (var stream = new System.IO.MemoryStream())
                {
                    workbook.SaveAs(stream);
                    stream.Position = 0;
                    string fileName = "Seguimiento al Avance.xlsx";
                    string contentType = "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet";
                    return File(stream.ToArray(), contentType, fileName);
                }
            }
        }
    }
}