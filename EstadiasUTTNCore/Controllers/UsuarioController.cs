using EstadiasUTTNCore.Models;
using EstadiasUTTNCore.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Rendering;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EstadiasUTTNCore.Controllers
{
    public class UsuarioController : Controller
    {
        private readonly DBConnection db;

        // Propiedades para simplificar el acceso a catálogos
        private List<Perfil> ListaPerfiles => db.GetPerfiles() ?? new List<Perfil>();
        private List<Carrera> ListaCarreras => db.GetCarrera() ?? new List<Carrera>();

        public UsuarioController(DBConnection _db)
        {
            db = _db;
        }

        public IActionResult Index()
        {
            ViewBag.SuccessMessage = TempData["SuccessMessage"];
            ViewBag.ErrorMessage = TempData["ErrorMessage"];
            return View();
        }

        [HttpPost]
        public IActionResult GetUsuariosData()
        {
            try
            {
                var draw = Request.Form["draw"].FirstOrDefault();
                var start = Request.Form["start"].FirstOrDefault();
                var length = Request.Form["length"].FirstOrDefault();

                var sortColumnIndex = Request.Form["order[0][column]"].FirstOrDefault();
                var sortDirection = Request.Form["order[0][dir]"].FirstOrDefault(); // "asc" o "desc"
                var searchValue = Request.Form["search[value]"].FirstOrDefault();

                int pageSize = length != null ? Convert.ToInt32(length) : 0;
                int skip = start != null ? Convert.ToInt32(start) : 0;

                var listaUsuarios = db.GetUsuarios();
                var listaPerfiles = db.GetPerfiles();
                var listaCarreras = db.GetCarrera();

                var usuariosQuery = (from u in listaUsuarios
                                     join p in listaPerfiles on u.IdPerfil equals p.IdPerfil
                                     join c in listaCarreras on u.IdArea equals c.IdArea
                                     select new UsuarioViewModel
                                     {
                                         IdUsuario = u.IdUsuario,
                                         NombreCompleto = $"{u.Nombre} {u.Paterno} {u.Materno}",
                                         Username = u.Username,
                                         CorreoElectronico = u.CorreoElectronico,
                                         Perfil = p.perfil,
                                         Carrera = c.Area
                                     }).AsQueryable();

                int recordsTotal = usuariosQuery.Count();

                if (!string.IsNullOrEmpty(searchValue))
                {
                    string lowerSearchValue = searchValue.ToLower();
                    usuariosQuery = usuariosQuery.Where(u =>
                        u.NombreCompleto.ToLower().Contains(lowerSearchValue) ||
                        u.Username.ToLower().Contains(lowerSearchValue) ||
                        u.CorreoElectronico.ToLower().Contains(lowerSearchValue) ||
                        u.Perfil.ToLower().Contains(lowerSearchValue) ||
                        u.Carrera.ToLower().Contains(lowerSearchValue)
                    );
                }

                int recordsFiltered = usuariosQuery.Count();

                // SOLUCIÓN AL ERROR DE ORDERBY: Switch manual para ordenamiento estable
                if (!string.IsNullOrEmpty(sortColumnIndex))
                {
                    usuariosQuery = sortColumnIndex switch
                    {
                        "0" => sortDirection == "asc" ? usuariosQuery.OrderBy(u => u.IdUsuario) : usuariosQuery.OrderByDescending(u => u.IdUsuario),
                        "1" => sortDirection == "asc" ? usuariosQuery.OrderBy(u => u.NombreCompleto) : usuariosQuery.OrderByDescending(u => u.NombreCompleto),
                        "2" => sortDirection == "asc" ? usuariosQuery.OrderBy(u => u.Username) : usuariosQuery.OrderByDescending(u => u.Username),
                        "3" => sortDirection == "asc" ? usuariosQuery.OrderBy(u => u.CorreoElectronico) : usuariosQuery.OrderByDescending(u => u.CorreoElectronico),
                        "4" => sortDirection == "asc" ? usuariosQuery.OrderBy(u => u.Perfil) : usuariosQuery.OrderByDescending(u => u.Perfil),
                        "5" => sortDirection == "asc" ? usuariosQuery.OrderBy(u => u.Carrera) : usuariosQuery.OrderByDescending(u => u.Carrera),
                        _ => usuariosQuery.OrderBy(u => u.IdUsuario)
                    };
                }
                else
                {
                    usuariosQuery = usuariosQuery.OrderBy(u => u.IdUsuario);
                }

                var data = usuariosQuery.Skip(skip).Take(pageSize).ToList();

                return Json(new
                {
                    draw = draw,
                    recordsFiltered = recordsFiltered,
                    recordsTotal = recordsTotal,
                    data = data
                });
            }
            catch (Exception ex)
            {
                return BadRequest("Error: " + ex.Message);
            }
        }

        public IActionResult Details(int id)
        {
            Usuario usuario = db.GetUsuarioById(id);
            if (usuario == null)
            {
                TempData["ErrorMessage"] = "El usuario no fue encontrado.";
                return RedirectToAction(nameof(Index));
            }
            return View(usuario);
        }

        public IActionResult Create()
        {
            ViewBag.Perfil = ListaPerfiles;
            ViewBag.Carreras = ListaCarreras;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create(Usuario usuario)
        {
            usuario.Estado = true;
            if (string.IsNullOrEmpty(usuario.Contraseña))
            {
                ModelState.AddModelError("Contraseña", "El campo Contraseña es obligatorio.");
            }

            if (usuario.IdPerfil == 2 && !string.IsNullOrEmpty(usuario.Username))
            {
                try
                {
                    string microsoftId = db.GetMicrosoftIdentifierByMatricula(usuario.Username);
                    if (!string.IsNullOrEmpty(microsoftId)) usuario.MicrosoftIdentifier = microsoftId;
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Vínculo Microsoft fallido: " + ex.Message;
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    db.SetUsuarios(usuario, 1);
                    TempData["SuccessMessage"] = $"Usuario '{usuario.Nombre}' creado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error al crear: " + ex.Message;
                }
            }

            ViewBag.Perfil = ListaPerfiles;
            ViewBag.Carreras = ListaCarreras;
            return View(usuario);
        }

        [HttpPost]
        public JsonResult VincularMicrosoftIdentifier(int id)
        {
            try
            {
                Usuario usuario = db.GetUsuarioById(id);
                if (usuario == null) return Json(new { success = false, message = "No encontrado." });
                string microsoftId = db.GetMicrosoftIdentifierByMatricula(usuario.Username);
                if (string.IsNullOrEmpty(microsoftId)) return Json(new { success = false, message = "Sin ID Microsoft." });

                usuario.MicrosoftIdentifier = microsoftId;
                db.SetUsuarios(usuario, 2);
                return Json(new { success = true, message = "Vinculado.", newIdentifier = microsoftId });
            }
            catch (Exception ex) { return Json(new { success = false, message = ex.Message }); }
        }

        public IActionResult Edit(int id)
        {
            Usuario usuario = db.GetUsuarioById(id);
            if (usuario == null)
            {
                TempData["ErrorMessage"] = "Usuario no encontrado.";
                return RedirectToAction(nameof(Index));
            }
            ViewBag.PerfilesList = new SelectList(ListaPerfiles, "IdPerfil", "perfil", usuario.IdPerfil);
            ViewBag.CarrerasList = new SelectList(ListaCarreras, "IdArea", "Area", usuario.IdArea);
            return View(usuario);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(Usuario usuarioDelFormulario)
        {
            try
            {
                ModelState.Remove("Contraseña");
                ModelState.Remove("confContraseña");

                if (ModelState.IsValid)
                {
                    Usuario usuarioEnDB = db.GetUsuarioById(usuarioDelFormulario.IdUsuario);
                    if (usuarioEnDB == null) return RedirectToAction(nameof(Index));

                    usuarioEnDB.IdPerfil = usuarioDelFormulario.IdPerfil;
                    usuarioEnDB.Nombre = usuarioDelFormulario.Nombre;
                    usuarioEnDB.Paterno = usuarioDelFormulario.Paterno;
                    usuarioEnDB.Materno = usuarioDelFormulario.Materno;
                    usuarioEnDB.Username = usuarioDelFormulario.Username;
                    usuarioEnDB.CorreoElectronico = usuarioDelFormulario.CorreoElectronico;
                    usuarioEnDB.MicrosoftIdentifier = usuarioDelFormulario.MicrosoftIdentifier;
                    usuarioEnDB.IdArea = usuarioDelFormulario.IdArea;

                    if (!string.IsNullOrEmpty(usuarioDelFormulario.Contraseña))
                        usuarioEnDB.Contraseña = usuarioDelFormulario.Contraseña;

                    db.SetUsuarios(usuarioEnDB, 2);
                    TempData["SuccessMessage"] = "Usuario actualizado correctamente.";
                    return RedirectToAction(nameof(Index));
                }
            }
            catch (Exception ex) { TempData["ErrorMessage"] = ex.Message; }

            ViewBag.PerfilesList = new SelectList(ListaPerfiles, "IdPerfil", "perfil", usuarioDelFormulario.IdPerfil);
            return View(usuarioDelFormulario);
        }

        [HttpPost]
        public JsonResult BuscarAlumnoEnGestion(string matricula)
        {
            var existente = db.GetUsuarios().FirstOrDefault(u => u.Username.Equals(matricula, StringComparison.OrdinalIgnoreCase));
            if (existente != null) return Json(new { success = false, message = "Ya existe en la plataforma." });
            var alumno = db.GetAlumnoByMatricula(matricula);
            return Json(alumno != null ? new { success = true, data = alumno } : new { success = false, message = "No encontrado." });
        }

        public IActionResult Delete(int id)
        {
            Usuario usuario = db.GetUsuarioById(id);
            if (usuario == null) return RedirectToAction(nameof(Index));
            return View(usuario);
        }

        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            try
            {
                db.SetUsuarios(new Usuario { IdUsuario = id }, 3);
                TempData["SuccessMessage"] = "Usuario eliminado.";
            }
            catch (Exception ex) { TempData["ErrorMessage"] = ex.Message; }
            return RedirectToAction(nameof(Index));
        }

        public IActionResult Alumnos(string searchName, int? areaId)
        {
            int idPerfil = HttpContext.Session.GetInt32("IdPerfil") ?? 0;
            int idUsuario = HttpContext.Session.GetInt32("IdUsuario") ?? 0;
            var listaCompletaUsuarios = db.GetUsuarios();
            IEnumerable<Usuario> alumnos;

            if (idPerfil == 1) // Master
            {
                alumnos = listaCompletaUsuarios.Where(u => u.IdPerfil == 2);
                if (areaId.HasValue) alumnos = alumnos.Where(u => u.IdArea == areaId.Value);
                ViewBag.CarrerasSelect = new SelectList(ListaCarreras, "IdArea", "Area", areaId);
                ViewBag.AreaId = areaId;
            }
            else // Coordinador
            {
                var coordinador = listaCompletaUsuarios.FirstOrDefault(c => c.IdUsuario == idUsuario);
                if (coordinador == null) return RedirectToAction("Login", "Login");
                alumnos = listaCompletaUsuarios.Where(u => u.IdPerfil == 2 && u.IdArea == coordinador.IdArea);
            }

            if (!string.IsNullOrEmpty(searchName))
            {
                string q = searchName.ToLower();
                alumnos = alumnos.Where(a => (a.Nombre ?? "").ToLower().Contains(q) || (a.Paterno ?? "").ToLower().Contains(q) || (a.Username ?? "").ToLower().Contains(q));
            }

            ViewBag.AreaDict = ListaCarreras.ToDictionary(c => c.IdArea, c => c.Area);
            return View("IndexCoordinador", alumnos.ToList());
        }
    }
}