using EstadiasUTTN.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Dynamic.Core;
using System.Web.Mvc;

namespace EstadiasUTTN.Controllers
{
    public class UsuarioController : Controller
    {
        private DBConnection db = new DBConnection();
        private List<Perfil> ListaPerfiles;
        private List<Carrera> ListaCarreras;

        public UsuarioController()
        {
            ListaPerfiles = db.GetPerfiles() ?? new List<Perfil>();
            ListaCarreras = db.GetCarrera() ?? new List<Carrera>();
        }

        public ActionResult Index()
        {
            ViewBag.SuccessMessage = TempData["SuccessMessage"];
            ViewBag.ErrorMessage = TempData["ErrorMessage"];
            return View();
        }

        [HttpPost]
        public ActionResult GetUsuariosData()
        {
            try
            {
                var draw = Request.Form.GetValues("draw").FirstOrDefault();
                var start = Request.Form.GetValues("start").FirstOrDefault();
                var length = Request.Form.GetValues("length").FirstOrDefault();
                var sortColumn = Request.Form.GetValues("columns[" + Request.Form.GetValues("order[0][column]").FirstOrDefault() + "][name]").FirstOrDefault();
                var sortDirection = Request.Form.GetValues("order[0][dir]").FirstOrDefault();
                var searchValue = Request.Form.GetValues("search[value]").FirstOrDefault();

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
                                         NombreCompleto = u.Nombre + " " + u.Paterno + " " + u.Materno,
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

                if (!(string.IsNullOrEmpty(sortColumn) && string.IsNullOrEmpty(sortDirection)))
                {
                    usuariosQuery = usuariosQuery.OrderBy(sortColumn + " " + sortDirection);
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
                return new HttpStatusCodeResult(System.Net.HttpStatusCode.BadRequest, "Error: " + ex.Message);
            }
        }

        public ActionResult Details(int id)
        {
            Usuario usuario = db.GetUsuarioById(id);
            if (usuario == null)
            {
                TempData["ErrorMessage"] = "El usuario no fue encontrado.";
                return RedirectToAction("Index");
            }
            return View(usuario);
        }

        public ActionResult Create()
        {
            ViewBag.Perfil = ListaPerfiles;
            ViewBag.Carreras = ListaCarreras;
            return View();
        }

        [HttpPost]
        public ActionResult Create(Usuario usuario)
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
                    if (!string.IsNullOrEmpty(microsoftId))
                    {
                        usuario.MicrosoftIdentifier = microsoftId;
                    }
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Usuario creado, pero no se pudo vincular el Microsoft Identifier: " + ex.Message;
                }
            }

            if (ModelState.IsValid)
            {
                try
                {
                    var resultado = db.SetUsuarios(usuario, 1);
                    TempData["SuccessMessage"] = $"Usuario '{usuario.Nombre} {usuario.Paterno}' creado exitosamente.";
                    return RedirectToAction("Index");
                }
                catch (Exception ex)
                {
                    TempData["ErrorMessage"] = "Error al crear el usuario: " + ex.Message;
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
                if (usuario == null)
                {
                    return Json(new { success = false, message = "Usuario no encontrado." });
                }

                string microsoftId = db.GetMicrosoftIdentifierByMatricula(usuario.Username);

                if (string.IsNullOrEmpty(microsoftId))
                {
                    return Json(new { success = false, message = "No se encontró un Microsoft Identifier para la matrícula " + usuario.Username });
                }

                usuario.MicrosoftIdentifier = microsoftId;
                db.SetUsuarios(usuario, 2);

                return Json(new { success = true, message = "Identificador vinculado correctamente.", newIdentifier = microsoftId });
            }
            catch (Exception ex)
            {
                return Json(new { success = false, message = "Error en el servidor: " + ex.Message });
            }
        }

        public ActionResult Edit(int id)
        {
            Usuario usuario = db.GetUsuarioById(id);

            if (usuario == null)
            {
                TempData["ErrorMessage"] = "El usuario que intentas editar no fue encontrado.";
                return RedirectToAction("Index");
            }

            ViewBag.PerfilesList = new SelectList(ListaPerfiles, "IdPerfil", "perfil", usuario.IdPerfil);
            return View(usuario);
        }

        [HttpPost]
        public ActionResult Edit(Usuario usuarioDelFormulario)
        {
            try
            {
                ModelState.Remove("Contraseña");
                ModelState.Remove("confContraseña");

                if (ModelState.IsValid)
                {
                    Usuario usuarioEnDB = db.GetUsuarioById(usuarioDelFormulario.IdUsuario);
                    if (usuarioEnDB == null)
                    {
                        TempData["ErrorMessage"] = "No se encontró el usuario que intentas actualizar.";
                        return RedirectToAction("Index");
                    }

                    usuarioEnDB.IdPerfil = usuarioDelFormulario.IdPerfil;
                    usuarioEnDB.Nombre = usuarioDelFormulario.Nombre;
                    usuarioEnDB.Paterno = usuarioDelFormulario.Paterno;
                    usuarioEnDB.Materno = usuarioDelFormulario.Materno;
                    usuarioEnDB.Username = usuarioDelFormulario.Username;
                    usuarioEnDB.CorreoElectronico = usuarioDelFormulario.CorreoElectronico;
                    usuarioEnDB.MicrosoftIdentifier = usuarioDelFormulario.MicrosoftIdentifier;
                    usuarioEnDB.IdArea = usuarioDelFormulario.IdArea;

                    if (!string.IsNullOrEmpty(usuarioDelFormulario.Contraseña))
                    {
                        usuarioEnDB.Contraseña = usuarioDelFormulario.Contraseña;
                    }

                    db.SetUsuarios(usuarioEnDB, 2);
                    TempData["SuccessMessage"] = "Usuario actualizado correctamente.";
                    return RedirectToAction("Index");
                }
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Ocurrió un error al actualizar el usuario: " + ex.Message;
            }

            ViewBag.PerfilesList = new SelectList(ListaPerfiles, "IdPerfil", "perfil", usuarioDelFormulario.IdPerfil);
            return View(usuarioDelFormulario);
        }

        [HttpPost]
        public JsonResult BuscarAlumnoEnGestion(string matricula)
        {
            var usuarioExistente = db.GetUsuarios().FirstOrDefault(u => u.Username.Equals(matricula, StringComparison.OrdinalIgnoreCase));
            if (usuarioExistente != null)
            {
                return Json(new { success = false, message = "Error: Un usuario con esta matrícula ya existe en la plataforma de Estadias." });
            }

            var alumno = db.GetAlumnoByMatricula(matricula);

            if (alumno != null)
            {
                return Json(new { success = true, data = alumno });
            }
            else
            {
                return Json(new { success = false, message = "No se encontró ningún alumno con esa matrícula en la base de datos de Gestión de Usuarios." });
            }
        }

        public ActionResult Delete(int id)
        {
            Usuario usuario = db.GetUsuarioById(id);
            if (usuario == null)
            {
                TempData["ErrorMessage"] = "El usuario que intentas eliminar no fue encontrado.";
                return RedirectToAction("Index");
            }
            return View(usuario);
        }

        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                Usuario usuario = new Usuario { IdUsuario = id };
                db.SetUsuarios(usuario, 3);
                TempData["SuccessMessage"] = "Usuario eliminado correctamente.";
            }
            catch (Exception ex)
            {
                TempData["ErrorMessage"] = "Error al eliminar el usuario: " + ex.Message;
            }
            return RedirectToAction("Index");
        }

        public ActionResult Alumnos(string searchName, int? areaId)
        {
            int idPerfil = Session["IdPerfil"] != null ? Convert.ToInt32(Session["IdPerfil"]) : 0;
            int idUsuario = Session["IdUsuario"] != null ? Convert.ToInt32(Session["IdUsuario"]) : 0;

            IEnumerable<Usuario> alumnos;
            var listaCompletaUsuarios = db.GetUsuarios();

            if (idPerfil == 1)
            {
                alumnos = listaCompletaUsuarios.Where(u => u.IdPerfil == 2);
                if (areaId.HasValue)
                {
                    alumnos = alumnos.Where(u => u.IdArea == areaId.Value);
                }
                ViewBag.CarrerasSelect = new SelectList(ListaCarreras ?? new List<Carrera>(), "IdArea", "Area", areaId);
                ViewBag.AreaId = areaId;
            }
            else
            {
                var coordinador = listaCompletaUsuarios.FirstOrDefault(c => c.IdUsuario == idUsuario);
                if (coordinador == null) return RedirectToAction("Login", "Usuario");

                alumnos = listaCompletaUsuarios.Where(u => u.IdPerfil == 2 && u.IdArea == coordinador.IdArea);
                ViewBag.CarrerasSelect = null;
                ViewBag.AreaId = null;
            }

            if (!string.IsNullOrEmpty(searchName))
            {
                string q = searchName.ToLower();
                alumnos = alumnos.Where(a =>
                    (a.Nombre ?? "").ToLower().Contains(q) ||
                    (a.Paterno ?? "").ToLower().Contains(q) ||
                    (a.Materno ?? "").ToLower().Contains(q) ||
                    (a.Username ?? "").ToLower().Contains(q)
                );
            }

            ViewBag.AreaDict = ListaCarreras?.ToDictionary(c => c.IdArea, c => c.Area) ?? new Dictionary<int, string>();
            return View("IndexCoordinador", alumnos.ToList());
        }
    }
}