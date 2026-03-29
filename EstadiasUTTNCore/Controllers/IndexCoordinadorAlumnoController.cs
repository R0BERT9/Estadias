using ClosedXML.Excel;
using EstadiasUTTNCore.Models;
using EstadiasUTTNCore.ViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;

namespace EstadiasUTTNCore.Controllers
{
    // [CustomAuthorize(Users = "1,4,1014")]
    public class IndexCoordinadorAlumnoController : BaseController
    {
        public IndexCoordinadorAlumnoController(DBConnection db) : base(db)
        {
        }

        // ==== Helpers de rol/área usando sesión moderna ====
        private bool IsMaster()
        {
            int? perfil = HttpContext.Session.GetInt32("IdPerfil");
            return perfil == 1 || perfil == 1014;
        }

        private IEnumerable<int> GetAllAreaIds()
        {
            var cpas = _db.GetCPA() ?? new List<CPA>();
            return cpas.Select(x => x.IdArea).Distinct().OrderBy(x => x).ToList();
        }

        private Dictionary<string, string> BuildCarreraMap()
        {
            var cpas = _db.GetCPA() ?? new List<CPA>();
            var areas = _db.GetAreas() ?? new List<Area>();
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

        // ==== Carga de Alumnos (Sin static para evitar cruce de datos) ====
        private List<IndexAsesorAlumno> LoadAlumnos(bool esImg)
        {
            string matricula = HttpContext.Session.GetString("Mat");
            int? idArea = HttpContext.Session.GetInt32("Area");
            int? idPerfil = HttpContext.Session.GetInt32("IdPerfil");

            List<IndexAsesorAlumno> listaFinal = new List<IndexAsesorAlumno>();

            if (!IsMaster())
            {
                listaFinal = esImg
                    ? _db.GetCPAAsesorIMG(idArea ?? 0, matricula, matricula, idPerfil ?? 4)
                    : _db.GetCPAAsesor(idArea ?? 0, matricula, matricula, idPerfil ?? 4);
            }
            else
            {
                var all = new List<IndexAsesorAlumno>();
                foreach (var areaId in GetAllAreaIds())
                {
                    var parte = esImg
                        ? _db.GetCPAAsesorIMG(areaId, string.Empty, string.Empty, 1)
                        : _db.GetCPAAsesor(areaId, string.Empty, string.Empty, 1);
                    if (parte != null) all.AddRange(parte);
                }
                listaFinal = all.GroupBy(x => x.IdUsuario ?? string.Empty, StringComparer.OrdinalIgnoreCase)
                                .Select(g => g.First()).ToList();
            }

            foreach (var a in listaFinal) if (a.IdIndex > 0) a.Etapa = _db.GetEtapa(a.IdIndex);
            return listaFinal;
        }

        private void PrepararViewBag()
        {
            bool master = IsMaster();
            ViewBag.EsAdmin = master;
            if (master)
            {
                var map = BuildCarreraMap();
                ViewBag.CarreraPorUsuario = map;
                ViewBag.ListaAreas = map.Values.Where(s => !string.IsNullOrWhiteSpace(s))
                                         .Distinct().OrderBy(s => s).ToList();
            }
        }

        // ==== Acciones ====

        public IActionResult IndexCoordinador()
        {
            PrepararViewBag();
            return View(LoadAlumnos(false));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult IndexCoordinador(int IdIndex, int Etapa)
        {
            _db.SetAsesorAlumnoEtapa(IdIndex, Etapa);
            PrepararViewBag();
            return View(LoadAlumnos(false));
        }

        public IActionResult IndexCoordinadorIMG()
        {
            PrepararViewBag();
            return View(LoadAlumnos(true));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult IndexCoordinadorIMG(int IdIndex, int Etapa)
        {
            _db.SetAsesorAlumnoEtapa(IdIndex, Etapa);
            PrepararViewBag();
            return View(LoadAlumnos(true));
        }

        public IActionResult EliminarRevisionOrtografica(int IdIndex)
        {
            _db.EliminarEtapa(IdIndex, 6);
            var referer = Request.Headers["Referer"].ToString();
            if (referer.Contains("IndexCoordinadorIMG")) return RedirectToAction(nameof(IndexCoordinadorIMG));
            return RedirectToAction(nameof(IndexCoordinador));
        }

        // ==== Exportar a Excel (ClosedXML compatible con .NET 10) ====
        public IActionResult ExportarAlumnosExcel()
        {
            var alumnos = LoadAlumnos(false);

            using (var workbook = new XLWorkbook())
            {
                var ws = workbook.Worksheets.Add("Alumnos");
                string[] headers = { "Matrícula", "Nombre", "Grado", "Grupo", "Turno", "Nombre Asesor", "Anteproyecto", "25%", "50%", "75%", "100%", "Revisión Ortográfica" };

                for (int i = 0; i < headers.Length; i++)
                {
                    var cell = ws.Cell(1, i + 1);
                    cell.Value = headers[i];
                    cell.Style.Font.Bold = true;
                    cell.Style.Fill.BackgroundColor = XLColor.LightGray;
                }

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
                        var cell = ws.Cell(row, 6 + etapa);
                        bool validado = item.Etapa != null && item.Etapa.Progreso >= etapa;
                        if (validado)
                        {
                            DateTime? f = etapa switch
                            {
                                1 => item.Etapa.Etapa1Fecha,
                                2 => item.Etapa.Etapa2Fecha,
                                3 => item.Etapa.Etapa3Fecha,
                                4 => item.Etapa.Etapa4Fecha,
                                5 => item.Etapa.Etapa5Fecha,
                                _ => null
                            };
                            cell.Value = f?.ToString("dd/MM/yyyy HH:mm") ?? "Validado";
                            cell.Style.Fill.BackgroundColor = XLColor.LightGreen;
                        }
                        else
                        {
                            cell.Value = "No Validado";
                            cell.Style.Fill.BackgroundColor = XLColor.LightCoral;
                        }
                    }

                    // Revisión Ortográfica (Etapa 6)
                    var celdaOrt = ws.Cell(row, 12);
                    if (item.Etapa != null && item.Etapa.Progreso >= 6)
                    {
                        celdaOrt.Value = "Validado"; // O extraer fecha vía reflection si existe la propiedad
                        celdaOrt.Style.Fill.BackgroundColor = XLColor.LightGreen;
                    }
                    else
                    {
                        celdaOrt.Value = "No Validado";
                        celdaOrt.Style.Fill.BackgroundColor = XLColor.LightCoral;
                    }
                    row++;
                }

                ws.Columns().AdjustToContents();
                using (var stream = new MemoryStream())
                {
                    workbook.SaveAs(stream);
                    return File(stream.ToArray(), "application/vnd.openxmlformats-officedocument.spreadsheetml.sheet", "Seguimiento_Avance.xlsx");
                }
            }
        }
    }
}