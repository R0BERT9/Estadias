using EstadiasUTTNCore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Microsoft.EntityFrameworkCore;
using EstadiasUTTNCore.Models.GestionUsuarios;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EstadiasUTTNCore.Controllers
{
    // [CustomAuthorize(Users = "1,4,1014")] // Comentar hasta migrar seguridad
    public class AsesoresController : Controller
    {
        private readonly DBConnection _db;
        private readonly IConfiguration _config;

        public AsesoresController(DBConnection db, IConfiguration config)
        {
            _db = db;
            _config = config;
        }

        // Helper para crear el contexto de usuarios bajo demanda
        private usuarios_model_db GetUsuariosContext()
        {
            var optionsBuilder = new DbContextOptionsBuilder<usuarios_model_db>();
            optionsBuilder.UseSqlServer(_config.GetConnectionString("usuarios_model_db"));
            return new usuarios_model_db(optionsBuilder.Options);
        }

        public IActionResult Index(string search = null)
        {
            int? rol = HttpContext.Session.GetInt32("IdPerfil");
            int? areaSesion = HttpContext.Session.GetInt32("Area");

            List<Asesor> listaAsesores;

            if (rol == 1) // Admin ve todos
            {
                listaAsesores = _db.GetAsesor();
            }
            else if (areaSesion.HasValue) // Otros ven por área
            {
                listaAsesores = _db.GetAsesor(areaSesion.Value);
            }
            else
            {
                listaAsesores = new List<Asesor>();
            }

            if (!string.IsNullOrEmpty(search))
            {
                listaAsesores = listaAsesores
                    .Where(a => a.Nombre.Contains(search, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            ViewBag.Carreras = _db.GetCarrera();
            ViewBag.Search = search;
            return View(listaAsesores);
        }

        public IActionResult Create()
        {
            ViewBag.Carreras = _db.GetCarrera();
            ViewBag.PerfilSesion = HttpContext.Session.GetInt32("IdPerfil");
            ViewBag.AreaSesion = HttpContext.Session.GetInt32("Area");

            using (var dbu = GetUsuariosContext())
            {
                ViewBag.CorreosDocentes = dbu.Docentes
                    .Where(d => d.Autorizado && d.Habilitado)
                    .OrderBy(d => d.CorreoElectronico)
                    .Select(d => d.CorreoElectronico)
                    .ToList();
            }
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Asesor asesor)
        {
            int? areaSesion = HttpContext.Session.GetInt32("Area");
            int? perfilSesion = HttpContext.Session.GetInt32("IdPerfil");

            if (perfilSesion == 4 && areaSesion.HasValue)
            {
                asesor.IdArea = areaSesion.Value;
            }

            using (var dbu = GetUsuariosContext())
            {
                var docente = dbu.Docentes
                    .FirstOrDefault(d => d.CorreoElectronico == asesor.CorreoElectronico && d.Autorizado && d.Habilitado);

                if (docente == null)
                {
                    ModelState.AddModelError("", "No se encontró un docente autorizado y habilitado con ese correo.");
                }
                else
                {
                    // Validar duplicados en la BD de Estadías
                    var existe = _db.GetAsesor().Any(a =>
                        a.CorreoElectronico?.Trim().ToLower() == asesor.CorreoElectronico?.Trim().ToLower() &&
                        a.IdArea == asesor.IdArea);

                    if (existe)
                    {
                        ModelState.AddModelError("", "Ya existe un asesor con ese correo en esta área.");
                    }
                    else if (ModelState.IsValid)
                    {
                        if (_db.SetAsesor(asesor, 1) == 1) return RedirectToAction(nameof(Index));
                        ModelState.AddModelError("", "Error al guardar en la base de datos.");
                    }
                }

                // Recargar combos si falla
                ViewBag.Carreras = _db.GetCarrera();
                ViewBag.CorreosDocentes = dbu.Docentes.Where(d => d.Autorizado && d.Habilitado).Select(d => d.CorreoElectronico).ToList();
            }
            return View(asesor);
        }

        public IActionResult Edit(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            var asesor = _db.GetAsesor().FirstOrDefault(x => x.IdAsesor == id);
            if (asesor == null) return RedirectToAction(nameof(Index));

            ViewBag.Carreras = _db.GetCarrera();
            return View(asesor);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Asesor asesor)
        {
            if (ModelState.IsValid)
            {
                _db.SetAsesor(asesor, 2);
                return RedirectToAction(nameof(Index));
            }
            ViewBag.Carreras = _db.GetCarrera();
            return View(asesor);
        }

        public IActionResult Delete(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));
            var asesor = _db.GetAsesor().FirstOrDefault(x => x.IdAsesor == id);
            return asesor != null ? View(asesor) : RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var asesor = _db.GetAsesor().FirstOrDefault(x => x.IdAsesor == id);
            if (asesor != null)
            {
                _db.SetAsesor(asesor, 3); // Eliminar
                if (!string.IsNullOrEmpty(asesor.CorreoElectronico))
                {
                    _db.DeshabilitarUsuarioPorAsesor(asesor.CorreoElectronico, 3, asesor.IdArea);
                }
                TempData["DeleteSuccess"] = "El asesor académico ha sido eliminado.";
            }
            return RedirectToAction(nameof(Index));
        }

        [HttpGet]
        public JsonResult BuscarDocentePorCorreo(string correo)
        {
            using (var dbu = GetUsuariosContext())
            {
                var docente = dbu.Docentes
                    .FirstOrDefault(d => d.CorreoElectronico == correo && d.Autorizado && d.Habilitado);

                if (docente != null)
                {
                    return Json(new
                    {
                        success = true,
                        nombre = docente.Nombre,
                        paterno = docente.ApellidoPaterno,
                        materno = docente.ApellidoMaterno,
                        telefono = docente.NumeroEmpleado,
                        microsoftIdentifier = docente.MicrosoftIdentifier // EF Core ya lo trae, no necesitas SQL manual
                    });
                }
                return Json(new { success = false });
            }
        }
    }
}