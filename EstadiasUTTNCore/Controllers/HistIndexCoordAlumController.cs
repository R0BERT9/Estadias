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
    public class HistIndexCoordAlumController : BaseController
    {
        public HistIndexCoordAlumController(DBConnection db) : base(db)
        {
        }

        private void CargarCatalogosFiltro()
        {
            ViewBag.lAño = _db.GetAño();
            ViewBag.lPeriodo = _db.GetPeriodo();
        }

        // GET: HistIndexCoordAlum/IndexCoordinador
        public IActionResult IndexCoordinador()
        {
            CargarCatalogosFiltro();
            return View(); // La vista tolera Model nulo
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult IndexCoordinador(int ida, int idp)
        {
            CargarCatalogosFiltro();

            // Obtener el usuario de la sesión moderna
            // Nota: En .NET 10 podrías tener un objeto complejo o solo los IDs
            string matricula = HttpContext.Session.GetString("Mat");
            int? idPerfil = HttpContext.Session.GetInt32("IdPerfil");
            int? idAreaSesion = HttpContext.Session.GetInt32("Area");

            if (string.IsNullOrEmpty(matricula) || idPerfil == null)
            {
                return RedirectToAction("Index", "Login");
            }

            List<IndexAsesorAlumno> alumnos = new List<IndexAsesorAlumno>();

            if (idPerfil == 1) // Modo Administrador / Master
            {
                var todo = new List<IndexAsesorAlumno>();
                var areas = _db.GetAreas();
                var cpas = _db.GetCPA() ?? new List<CPA>();

                foreach (var area in areas)
                {
                    // Buscamos usuarios representativos de esta área para disparar el SP histórico
                    var usuariosDeArea = cpas
                        .Where(c => c.IdArea == area.IdArea && !string.IsNullOrWhiteSpace(c.IdUsuario))
                        .Select(c => c.IdUsuario)
                        .Distinct()
                        .Take(3) // Reducido para mayor performance en el servidor de la UTTN
                        .ToList();

                    if (!usuariosDeArea.Any())
                    {
                        usuariosDeArea = _db.GetUsuarios2(null) // Ajustado al método de tu DBConnection
                            .Where(u => u.IdArea == area.IdArea)
                            .Select(u => u.Username)
                            .Distinct()
                            .Take(3)
                            .ToList();
                    }

                    foreach (var user in usuariosDeArea)
                    {
                        // Llamada al SP histórico: areaId, user, user, perfil, año, periodo
                        var parte = _db.GetHistCPAAsesor(area.IdArea, user, user, 4, ida, idp);
                        if (parte != null && parte.Any())
                        {
                            todo.AddRange(parte);
                            break; // Con una respuesta exitosa pasamos a la siguiente área
                        }
                    }
                }

                alumnos = todo
                    .GroupBy(x => x.IdUsuario ?? string.Empty)
                    .Select(g => g.First())
                    .OrderBy(x => x.Nombre)
                    .ToList();
            }
            else // Modo Coordinador
            {
                alumnos = _db.GetHistCPAAsesor(idAreaSesion ?? 0, matricula, matricula, idPerfil.Value, ida, idp)
                          ?? new List<IndexAsesorAlumno>();
            }

            // Cargar la Etapa actual para cada registro del histórico
            foreach (var a in alumnos)
            {
                if (a.IdIndex > 0)
                {
                    a.Etapa = _db.GetEtapa(a.IdIndex);
                }
            }

            return View(alumnos);
        }
    }
}