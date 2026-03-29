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
    public class HistSegAdminController : BaseController
    {
        // Inyectamos la conexión a través del BaseController
        public HistSegAdminController(DBConnection db) : base(db)
        {
        }

        // Helper para cargar catálogos de búsqueda
        private void CargarCatalogosFiltro()
        {
            ViewBag.lAño = _db.GetAño();
            ViewBag.lPeriodo = _db.GetPeriodo();
        }

        // GET: HistSegAdmin
        public IActionResult Index()
        {
            CargarCatalogosFiltro();
            return View();
        }

        // POST: HistSegAdmin
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(int ida, int idp)
        {
            CargarCatalogosFiltro();

            // Obtenemos los datos de la sesión moderna
            int? idPerfil = HttpContext.Session.GetInt32("IdPerfil");
            int? idAreaSesion = HttpContext.Session.GetInt32("Area");
            string matricula = HttpContext.Session.GetString("Mat");

            if (idPerfil == null)
            {
                return RedirectToAction("Index", "Login");
            }

            List<SeguimientoAdministrativo> resultados = new List<SeguimientoAdministrativo>();

            // 1) Lógica para Administrador MASTER (Perfil 1 o 1014)
            if (idPerfil == 1 || idPerfil == 1014)
            {
                var acumulado = new List<SeguimientoAdministrativo>();
                var todasLasAreas = _db.GetAreas();

                foreach (var area in todasLasAreas)
                {
                    // Llamamos al SP histórico para cada área de la universidad
                    var parte = _db.GetHistSeguimientoAdministrativos(area.IdArea, ida, idp);
                    if (parte != null && parte.Any())
                    {
                        acumulado.AddRange(parte);
                    }
                }

                // 2) Deduplicación por ID de Seguimiento o Matrícula
                resultados = acumulado
                    .GroupBy(x => x.Id_SegimientoAdmin > 0 ? (object)x.Id_SegimientoAdmin : (object)x.Username)
                    .Select(g => g.First())
                    .OrderBy(x => x.Username)
                    .ToList();
            }
            else
            {
                // 3) Lógica para COORDINADOR: solo su área asignada
                int idarea = idAreaSesion ?? 0;
                resultados = _db.GetHistSeguimientoAdministrativos(idarea, ida, idp) ?? new List<SeguimientoAdministrativo>();
            }

            return View(resultados);
        }
    }
}