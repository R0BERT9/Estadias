using EstadiasUTTNCore.Models;
using EstadiasUTTNCore.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EstadiasUTTNCore.Controllers
{
    // [CustomAuthorize(Users = "1,4,1014")]
    public class SeguimientoCoordinadorController : Controller
    {
        private readonly DBConnection db;

        public SeguimientoCoordinadorController(DBConnection _db)
        {
            db = _db;
        }

        // Helper para centralizar la carga de datos según el rol
        private (List<Seguimiento> seguimientos, List<Asesor> asesores, List<IndexSeguimiento> indexSeg) CargarDatosSeguimiento()
        {
            int idPerfil = HttpContext.Session.GetInt32("IdPerfil") ?? 0;
            int idArea = HttpContext.Session.GetInt32("Area") ?? 0;
            bool esAdmin = idPerfil == 1;

            if (esAdmin)
            {
                return (db.GetAllSeguimiento(), db.GetAllAsesores(), db.GetAllIndexSeguimiento());
            }
            else
            {
                return (db.GetSeguimiento(idArea), db.GetAsesor(idArea), db.GetIndexSeguimiento(idArea));
            }
        }

        // GET: Index
        public IActionResult Index()
        {
            var (seguimientos, asesores, _) = CargarDatosSeguimiento();

            foreach (var a in seguimientos)
            {
                a.Asesor = asesores.FirstOrDefault(x => x.IdAsesor == a.IdAsesor);
            }
            return View(seguimientos);
        }

        public IActionResult Details(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Registro));

            var (seguimientos, asesores, _) = CargarDatosSeguimiento();
            var usuarios = db.GetAllUsuarios();

            var seg = seguimientos.FirstOrDefault(x => x.IdSeguimiento == id);
            if (seg != null)
            {
                seg.Asesor = asesores.FirstOrDefault(x => x.IdAsesor == seg.IdAsesor);
                seg.Usuario = usuarios.FirstOrDefault(u => u.Username == seg.IdUsuario);
                return View(seg);
            }
            return RedirectToAction(nameof(Registro));
        }

        public IActionResult Edit(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Registro));

            var (seguimientos, asesores, _) = CargarDatosSeguimiento();
            var seg = seguimientos.FirstOrDefault(x => x.IdSeguimiento == id);

            ViewBag.Asesor = asesores;
            return seg != null ? View(seg) : RedirectToAction(nameof(Registro));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Seguimiento seg)
        {
            if (ModelState.IsValid)
            {
                db.SetSeguimiento1(seg, 2);
                return RedirectToAction(nameof(Registro));
            }
            ViewBag.Asesor = db.GetAsesor();
            return View(seg);
        }

        public IActionResult Delete(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Registro));

            var (seguimientos, _, _) = CargarDatosSeguimiento();
            var seg = seguimientos.FirstOrDefault(x => x.IdSeguimiento == id);

            return seg != null ? View(seg) : RedirectToAction(nameof(Registro));
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Registro));

            var (seguimientos, _, _) = CargarDatosSeguimiento();
            var seguimiento = seguimientos.FirstOrDefault(x => x.IdSeguimiento == id);

            if (seguimiento != null)
            {
                db.SetSeguimiento1(seguimiento, 3);
                TempData["DeleteSuccess"] = "El seguimiento académico ha sido eliminado.";
            }
            return RedirectToAction(nameof(Registro));
        }

        public IActionResult Registro(string nombre, string grado, string grupo, int? idCarrera)
        {
            int idPerfil = HttpContext.Session.GetInt32("IdPerfil") ?? 0;
            bool esAdmin = idPerfil == 1;

            var (_, _, indexSeg) = CargarDatosSeguimiento();
            var listaFiltrada = indexSeg;
            var cpaList = db.GetCPA();

            // Filtrado por carrera para Admins
            if (esAdmin && idCarrera.HasValue)
            {
                var usuariosDeCarrera = cpaList.Where(u => u.IdArea == idCarrera.Value).Select(u => u.IdUsuario).ToList();
                listaFiltrada = listaFiltrada.Where(x => usuariosDeCarrera.Contains(x.IdUsuario)).ToList();
            }

            // Filtros de texto
            if (!string.IsNullOrEmpty(nombre))
                listaFiltrada = listaFiltrada.Where(x => x.Nombre != null && x.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase)).ToList();

            if (!string.IsNullOrEmpty(grado))
                listaFiltrada = listaFiltrada.Where(x => x.Grado == grado).ToList();

            if (!string.IsNullOrEmpty(grupo))
                listaFiltrada = listaFiltrada.Where(x => x.Grupo == grupo).ToList();

            // Llenar ViewBags para los combos de la vista
            ViewBag.Grados = indexSeg.Where(x => !string.IsNullOrEmpty(x.Grado)).Select(x => x.Grado).Distinct().ToList();
            ViewBag.Grupos = indexSeg.Where(x => !string.IsNullOrEmpty(x.Grupo)).Select(x => x.Grupo).Distinct().ToList();
            ViewBag.Carreras = esAdmin ? db.GetAreas() : null;
            ViewBag.Usuarios = db.GetAllUsuarios();
            ViewBag.TodasLasCarreras = db.GetAreas();

            // Etapas
            var etapasList = new List<Etapas>();
            foreach (var a in listaFiltrada)
            {
                etapasList.Add(db.GetEtapa(db.GetIdCPA_Mat(a.IdUsuario)));
            }
            ViewBag.Etapas = etapasList;

            return View(listaFiltrada);
        }

        [HttpGet]
        public JsonResult ObtenerDatosRegistro(string nombre, string grado, string grupo, int? idCarrera)
        {
            var (_, _, indexSeg) = CargarDatosSeguimiento();
            var listaFiltrada = indexSeg;
            int idPerfil = HttpContext.Session.GetInt32("IdPerfil") ?? 0;
            bool esAdmin = idPerfil == 1;

            if (esAdmin && idCarrera.HasValue)
            {
                var ids = db.GetCPA().Where(u => u.IdArea == idCarrera.Value).Select(u => u.IdUsuario).ToList();
                listaFiltrada = listaFiltrada.Where(x => ids.Contains(x.IdUsuario)).ToList();
            }

            if (!string.IsNullOrEmpty(nombre))
                listaFiltrada = listaFiltrada.Where(x => x.Nombre?.Contains(nombre, StringComparison.OrdinalIgnoreCase) == true).ToList();

            var result = listaFiltrada.Select(item => new {
                item.Id,
                item.IdUsuario,
                item.Nombre,
                item.Grado,
                item.Grupo,
                item.AsesorAcademico,
                item.Paterno,
                item.Materno,
                item.AsesorEmpresarial,
                item.FechaRegistro,
                Carrera = ObtenerNombreCarrera(item.IdUsuario),
                Etapa = db.GetEtapa(db.GetIdCPA_Mat(item.IdUsuario))?.Etapa1
            }).ToList();

            return Json(result);
        }

        private string ObtenerNombreCarrera(string idUsuario)
        {
            var cpa = db.GetCPA().FirstOrDefault(u => u.IdUsuario == idUsuario);
            if (cpa != null)
            {
                var carrera = db.GetAreas().FirstOrDefault(c => c.IdArea == cpa.IdArea);
                return carrera?.nombre ?? "Sin carrera asignada";
            }
            return "Usuario no encontrado";
        }

        public IActionResult RegistroIMG(string nombre, string grado, string grupo)
        {
            int idArea = HttpContext.Session.GetInt32("Area") ?? 0;
            var lista = db.GetIndexSeguimientoConFoto(idArea);

            if (!string.IsNullOrEmpty(nombre))
                lista = lista.Where(x => x.Nombre.Contains(nombre, StringComparison.OrdinalIgnoreCase)).ToList();

            if (!string.IsNullOrEmpty(grado)) lista = lista.Where(x => x.Grado == grado).ToList();
            if (!string.IsNullOrEmpty(grupo)) lista = lista.Where(x => x.Grupo == grupo).ToList();

            ViewBag.Grados = lista.Select(x => x.Grado).Distinct().ToList();
            ViewBag.Grupos = lista.Select(x => x.Grupo).Distinct().ToList();

            return View(lista);
        }
    }
}