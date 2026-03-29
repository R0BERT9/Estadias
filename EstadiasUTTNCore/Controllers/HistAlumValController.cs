using EstadiasUTTNCore.Models;
using EstadiasUTTNCore.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EstadiasUTTNCore.Controllers
{
    // [CustomAuthorize(Users = "1,4,1014")] // Migrar a políticas de ASP.NET Core después
    public class HistAlumValController : BaseController
    {
        // Inyectamos la conexión a través del BaseController
        public HistAlumValController(DBConnection db) : base(db)
        {
        }

        // Helper para cargar años y periodos (Catálogos)
        private void CargarCatalogosBusqueda()
        {
            ViewBag.lAño = _db.GetAño();
            ViewBag.lPeriodo = _db.GetPeriodo();
        }

        // GET: HistAlumVal/Busqueda
        public IActionResult Busqueda()
        {
            CargarCatalogosBusqueda();
            return View();
        }

        // POST: HistAlumVal/Busqueda
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Busqueda(int ida, int idp)
        {
            CargarCatalogosBusqueda();

            // 1. Detectar si es Admin (Perfil 1 o 1014) usando la sesión de .NET 10
            int? idPerfil = HttpContext.Session.GetInt32("IdPerfil");
            bool esAdmin = (idPerfil == 1 || idPerfil == 1014);

            List<IndexValidacion> listaResultados = new List<IndexValidacion>();

            if (esAdmin)
            {
                // 2. Master: Obtenemos todas las áreas y juntamos los históricos
                var todasLasAreas = _db.GetAreas();
                var all = new List<IndexValidacion>();

                foreach (var area in todasLasAreas)
                {
                    // Asumimos que tu modelo Area tiene la propiedad IdArea
                    var parte = _db.GetHistIndexValidacion(area.IdArea, ida, idp);
                    if (parte != null)
                    {
                        all.AddRange(parte);
                    }
                }

                // 3. Deduplicar por matrícula para evitar repetidos en el reporte global
                listaResultados = all
                    .GroupBy(x => x.Matricula ?? string.Empty)
                    .Select(g => g.First())
                    .OrderBy(x => x.Matricula)
                    .ToList();
            }
            else
            {
                // 4. Coordinador: Solo su propia área desde la sesión
                int idarea = HttpContext.Session.GetInt32("Area") ?? 0;
                listaResultados = _db.GetHistIndexValidacion(idarea, ida, idp) ?? new List<IndexValidacion>();
            }

            return View(listaResultados);
        }
    }
}