using EstadiasUTTNCore.Models;
using EstadiasUTTNCore.ViewModel;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.Json;

namespace EstadiasUTTNCore.Controllers
{
    // [CustomAuthorize(Users = "2")]
    public class SeguimientoAlumnoController : Controller
    {
        private List<Seguimiento> ListaSeguimientos = new List<Seguimiento>();
        private List<Asesor> Asesores = new List<Asesor>();
        private List<Usuario> ListaUsuarios = new List<Usuario>();
        private List<IndexAsesorAlumno> Alumnos = new List<IndexAsesorAlumno>();
        private readonly DBConnection db;

        // Inyectamos la conexión
        public SeguimientoAlumnoController(DBConnection _db)
        {
            db = _db;
        }

        // Mantenemos tu lógica de inicialización centralizada
        private void InitializeData()
        {
            if (HttpContext.Session.GetInt32("Area") == null)
            {
                throw new InvalidOperationException("La sesión no contiene el área del usuario");
            }

            // --- SOLUCIÓN MANUAL SIN EXTENSIONES ---
            var usuarioJson = HttpContext.Session.GetString("Usuario");
            if (string.IsNullOrEmpty(usuarioJson))
            {
                throw new InvalidOperationException("La sesión no contiene información del usuario");
            }

            // Convertimos el texto JSON que guardamos en el Login de vuelta a objeto Usuario
            var usuario = JsonSerializer.Deserialize<Usuario>(usuarioJson);
            // ---------------------------------------

            int idArea = HttpContext.Session.GetInt32("Area") ?? 0;

            if (!Asesores.Any())
                Asesores = db.GetAsesor(idArea);

            if (!ListaUsuarios.Any())
                ListaUsuarios = db.GetUsuarios2(usuario.Username);

            if (!ListaSeguimientos.Any())
                ListaSeguimientos = db.GetSeguimiento2(usuario.Username);

            if (!Alumnos.Any())
                Alumnos = db.GetCPAAsesor(usuario.IdArea, usuario.Username, usuario.Username, usuario.IdPerfil);
        }

        public IActionResult Index()
        {
            try
            {
                InitializeData();
                return View();
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Login", "Account");
            }
        }

        public IActionResult Anteproyecto()
        {
            try
            {
                InitializeData();
                ViewBag.Asesores = Asesores;
                ViewBag.Usuario2 = ListaUsuarios[0].Username;
                ViewBag.NombreCompleto = $"{ListaUsuarios[0].Paterno} {ListaUsuarios[0].Materno} {ListaUsuarios[0].Nombre}";
                return View();
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Login", "Account");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Anteproyecto(Seguimiento seg)
        {
            try
            {
                InitializeData();
                if (ModelState.IsValid)
                {
                    seg.FechaRegistro = DateTime.Now;
                    db.SetSeguimiento1(seg, 1);
                    TempData["Success"] = "Tu anteproyecto ha sido guardado...";

                    var progreso = db.GetProgresoUsuarioPlataforma(seg.IdUsuario);
                    HttpContext.Session.SetInt32("IdSeguimiento", progreso.IdSeguimiento);

                    return RedirectToAction("Registro");
                }
                return View(seg);
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Login", "Account");
            }
        }

        public IActionResult Progreso()
        {
            try
            {
                InitializeData();
                foreach (IndexAsesorAlumno a in Alumnos)
                {
                    a.Etapa = db.GetEtapa(a.IdIndex);
                }
                return View(Alumnos);
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Login", "Account");
            }
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Progreso(int IdIndex, int Etapa)
        {
            try
            {
                InitializeData();
                db.SetAsesorAlumnoEtapa(IdIndex, Etapa);

                // Recarga manual para no depender de extensiones
                var userJson = HttpContext.Session.GetString("Usuario");
                var user = JsonSerializer.Deserialize<Usuario>(userJson);

                Alumnos = db.GetCPAAsesor(user.IdArea, user.Username, user.Username, user.IdPerfil);
                foreach (IndexAsesorAlumno a in Alumnos) { a.Etapa = db.GetEtapa(a.IdIndex); }
                return View(Alumnos);
            }
            catch (InvalidOperationException ex) { TempData["Error"] = ex.Message; return RedirectToAction("Login", "Account"); }
        }

        public IActionResult EditarAnteproyecto(int? id)
        {
            try
            {
                InitializeData();
                if (id == null) return RedirectToAction("Index");

                Seguimiento seguimiento = ListaSeguimientos.FirstOrDefault(x => x.IdSeguimiento == id);

                // --- TUS DEBUG DE SIEMPRE ---
                if (seguimiento != null)
                {
                    System.Diagnostics.Debug.WriteLine($"=== EDITAR ANTEPROYECTO GET ===");
                    System.Diagnostics.Debug.WriteLine($"ID encontrado: {seguimiento.IdSeguimiento}");
                    System.Diagnostics.Debug.WriteLine($"Usuario: {seguimiento.IdUsuario}");
                    System.Diagnostics.Debug.WriteLine($"Nombre: {seguimiento.Nombre}");
                }

                ViewBag.Asesores = Asesores;
                ViewBag.Usuario2 = ListaUsuarios[0].Username;
                ViewBag.NombreCompleto = $"{ListaUsuarios[0].Paterno} {ListaUsuarios[0].Materno} {ListaUsuarios[0].Nombre}";

                return (seguimiento != null) ? View(seguimiento) : RedirectToAction("Index");
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Login", "Account");
            }
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EditarAnteproyecto(Seguimiento seguimiento)
        {
            try
            {
                // === MANTENEMOS TODOS TUS DEBUG POST ===
                System.Diagnostics.Debug.WriteLine($"=== EDITAR ANTEPROYECTO POST ===");
                System.Diagnostics.Debug.WriteLine($"ID recibido: {seguimiento.IdSeguimiento}");
                System.Diagnostics.Debug.WriteLine($"Proyecto: {seguimiento.Proyecto}");

                InitializeData();

                System.Diagnostics.Debug.WriteLine($"ModelState.IsValid: {ModelState.IsValid}");
                if (!ModelState.IsValid)
                {
                    foreach (var modelState in ModelState)
                    {
                        foreach (var error in modelState.Value.Errors)
                        {
                            System.Diagnostics.Debug.WriteLine($"Campo: {modelState.Key}, Error: {error.ErrorMessage}");
                        }
                    }
                }

                if (ModelState.IsValid)
                {
                    // Lógica para preservar la fecha original
                    var seguimientoOriginal = ListaSeguimientos.FirstOrDefault(x => x.IdSeguimiento == seguimiento.IdSeguimiento);
                    if (seguimientoOriginal != null)
                    {
                        seguimiento.FechaRegistro = seguimientoOriginal.FechaRegistro;
                        System.Diagnostics.Debug.WriteLine($"Fecha original encontrada: {seguimientoOriginal.FechaRegistro}");
                    }
                    else
                    {
                        seguimiento.FechaRegistro = DateTime.Now;
                        System.Diagnostics.Debug.WriteLine("No se encontró seguimiento original, usando fecha actual");
                    }

                    int resultado = db.SetSeguimiento1(seguimiento, 2);
                    System.Diagnostics.Debug.WriteLine($"Resultado de SetSeguimiento1: {resultado}");

                    if (resultado == 1)
                    {
                        System.Diagnostics.Debug.WriteLine("=== ACTUALIZACIÓN EXITOSA ===");
                        TempData["EditSuccess"] = "El anteproyecto ha sido editado.";
                        return RedirectToAction("Registro");
                    }
                    else
                    {
                        System.Diagnostics.Debug.WriteLine("=== ACTUALIZACIÓN FALLÓ ===");
                        TempData["Error"] = "No se pudo actualizar el anteproyecto.";
                    }
                }

                // Rehidratar si hay error
                ViewBag.Asesores = Asesores;
                ViewBag.Usuario2 = ListaUsuarios[0].Username;
                ViewBag.NombreCompleto = $"{ListaUsuarios[0].Paterno} {ListaUsuarios[0].Materno} {ListaUsuarios[0].Nombre}";

                return View(seguimiento);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"=== EXCEPCIÓN EN EDITAR === {ex.Message}");
                TempData["Error"] = "Error al editar el anteproyecto: " + ex.Message;

                // Rehidratar ViewBags en el catch también
                InitializeData();
                ViewBag.Asesores = Asesores;
                ViewBag.Usuario2 = ListaUsuarios[0].Username;
                ViewBag.NombreCompleto = $"{ListaUsuarios[0].Paterno} {ListaUsuarios[0].Materno} {ListaUsuarios[0].Nombre}";

                return View(seguimiento);
            }
        }

        public IActionResult Registro()
        {
            try
            {
                InitializeData();
                foreach (Seguimiento a in ListaSeguimientos)
                {
                    a.Asesor = Asesores.FirstOrDefault(x => x.IdAsesor == a.IdAsesor);
                }
                return View(ListaSeguimientos);
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Login", "Account");
            }
        }
    }
}