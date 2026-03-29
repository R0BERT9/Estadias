using EstadiasUTTN.Models;
using EstadiasUTTN.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EstadiasUTTN.Controllers
{
    [CustomAuthorize(Users = "2")]
    public class SeguimientoAlumnoController : Controller
    {
        private List<Seguimiento> ListaSeguimientos = new List<Seguimiento>();
        private List<Asesor> Asesores = new List<Asesor>();
        private List<Usuario> ListaUsuarios = new List<Usuario>();
        private List<IndexAsesorAlumno> Alumnos = new List<IndexAsesorAlumno>();
        private DBConnection db = new DBConnection();

        public SeguimientoAlumnoController()
        {
            // El constructor no debe hacer llamadas que dependan de la sesión
            // La inicialización se hace en InitializeData()
        }

        private void InitializeData()
        {
            // Valida que la sesión esté disponible
            if (Session["Area"] == null)
            {
                throw new InvalidOperationException("La sesión no contiene el área del usuario");
            }

            if (Session["Usuario"] == null)
            {
                throw new InvalidOperationException("La sesión no contiene información del usuario");
            }

            var usuario = Session["Usuario"] as Usuario;
            if (usuario == null)
            {
                throw new InvalidOperationException("El usuario en sesión no es válido");
            }

            // Inicializa las listas solo si no están ya inicializadas
            if (!Asesores.Any())
            {
                Asesores = db.GetAsesor((int)Session["Area"]);
            }

            if (!ListaUsuarios.Any())
            {
                ListaUsuarios = db.GetUsuarios2();
            }

            if (!ListaSeguimientos.Any())
            {
                ListaSeguimientos = db.GetSeguimiento2(usuario.Username);
            }

            if (!Alumnos.Any())
            {
                Alumnos = db.GetCPAAsesor(usuario.IdArea, usuario.Username, usuario.Username, usuario.IdPerfil);
            }
        }

        public ActionResult Index()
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

        public ActionResult Anteproyecto()
        {
            try
            {
                InitializeData();
                ViewBag.Asesores = Asesores;
                ViewBag.Usuario2 = ListaUsuarios[0].Username;
                ViewBag.NombreCompleto = ListaUsuarios[0].Paterno + " " + ListaUsuarios[0].Materno + " " + ListaUsuarios[0].Nombre;
                return View();
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Login", "Account");
            }
        }

        [HttpPost]
        public ActionResult Anteproyecto(Seguimiento seg)
        {
            try
            {
                InitializeData();

                if (ModelState.IsValid)
                {
                    seg.FechaRegistro = DateTime.Now;
                    // El stored procedure ahora crea automáticamente el registro en SeguimientoAdministrativo
                    db.SetSeguimiento1(seg, 1);
                    TempData["Success"] = "Tu anteproyecto ha sido guardado, favor de comunicarte con tu asesor acádemico para el correcto seguimiento, gracias.";
                    Session["IdSeguimiento"] = db.GetProgresoUsuarioPlataforma(seg.IdUsuario).IdSeguimiento;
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

        public ActionResult Progreso()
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
        public ActionResult Progreso(int IdIndex, int Etapa)
        {
            try
            {
                InitializeData();
                db.SetAsesorAlumnoEtapa(IdIndex, Etapa);
                Alumnos = db.GetCPAAsesor();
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

        public ActionResult EditarAnteproyecto(int? id)
        {
            try
            {
                InitializeData();

                if (id == null)
                    return RedirectToAction("Index");

                Seguimiento seguimiento = ListaSeguimientos.FirstOrDefault(x => x.IdSeguimiento == id);

                // DEBUG: Verificar datos del seguimiento encontrado
                if (seguimiento != null)
                {
                    System.Diagnostics.Debug.WriteLine($"=== EDITAR ANTEPROYECTO GET ===");
                    System.Diagnostics.Debug.WriteLine($"ID encontrado: {seguimiento.IdSeguimiento}");
                    System.Diagnostics.Debug.WriteLine($"Usuario: {seguimiento.IdUsuario}");
                    System.Diagnostics.Debug.WriteLine($"Nombre: {seguimiento.Nombre}");
                    System.Diagnostics.Debug.WriteLine($"Proyecto: {seguimiento.Proyecto?.Substring(0, Math.Min(50, seguimiento.Proyecto?.Length ?? 0))}");
                    System.Diagnostics.Debug.WriteLine($"Asesor: {seguimiento.IdAsesor}");
                }
                else
                {
                    System.Diagnostics.Debug.WriteLine($"=== SEGUIMIENTO NO ENCONTRADO ===");
                    System.Diagnostics.Debug.WriteLine($"ID buscado: {id}");
                    System.Diagnostics.Debug.WriteLine($"Total seguimientos en lista: {ListaSeguimientos.Count}");
                    foreach (var s in ListaSeguimientos)
                    {
                        System.Diagnostics.Debug.WriteLine($"  - ID: {s.IdSeguimiento}");
                    }
                }

                ViewBag.Asesores = Asesores;
                ViewBag.Usuario2 = ListaUsuarios[0].Username;
                ViewBag.NombreCompleto = ListaUsuarios[0].Paterno + " " + ListaUsuarios[0].Materno + " " + ListaUsuarios[0].Nombre;

                if (seguimiento != null)
                    return View(seguimiento);
                return RedirectToAction("Index");
            }
            catch (InvalidOperationException ex)
            {
                TempData["Error"] = ex.Message;
                return RedirectToAction("Login", "Account");
            }
        }

        [HttpPost]
        public ActionResult EditarAnteproyecto(Seguimiento seguimiento)
        {
            try
            {
                System.Diagnostics.Debug.WriteLine($"=== EDITAR ANTEPROYECTO POST ===");
                System.Diagnostics.Debug.WriteLine($"ID recibido: {seguimiento.IdSeguimiento}");
                System.Diagnostics.Debug.WriteLine($"Usuario: {seguimiento.IdUsuario}");
                System.Diagnostics.Debug.WriteLine($"Nombre: {seguimiento.Nombre}");
                System.Diagnostics.Debug.WriteLine($"Asesor: {seguimiento.IdAsesor}");
                System.Diagnostics.Debug.WriteLine($"Proyecto: {seguimiento.Proyecto?.Substring(0, Math.Min(50, seguimiento.Proyecto?.Length ?? 0))}");
                System.Diagnostics.Debug.WriteLine($"Objetivo: {seguimiento.Objetivo?.Substring(0, Math.Min(50, seguimiento.Objetivo?.Length ?? 0))}");

                InitializeData();

                // DEBUG: Verificar ModelState
                System.Diagnostics.Debug.WriteLine($"ModelState.IsValid: {ModelState.IsValid}");
                if (!ModelState.IsValid)
                {
                    System.Diagnostics.Debug.WriteLine("=== ERRORES DE MODELSTATE ===");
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
                    // Busca el seguimiento original para preservar la fecha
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

                    System.Diagnostics.Debug.WriteLine($"=== LLAMANDO SetSeguimiento1 ===");
                    System.Diagnostics.Debug.WriteLine($"Parámetros finales:");
                    System.Diagnostics.Debug.WriteLine($"  IdSeguimiento: {seguimiento.IdSeguimiento}");
                    System.Diagnostics.Debug.WriteLine($"  FechaRegistro: {seguimiento.FechaRegistro}");
                    System.Diagnostics.Debug.WriteLine($"  Operación: 2");

                    // Intentar la actualización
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

                // Si llegamos aquí, algo falló, recargar los datos para la vista
                System.Diagnostics.Debug.WriteLine("=== RECARGANDO VISTA POR ERROR ===");
                ViewBag.Asesores = Asesores;
                ViewBag.Usuario2 = ListaUsuarios[0].Username;
                ViewBag.NombreCompleto = ListaUsuarios[0].Paterno + " " + ListaUsuarios[0].Materno + " " + ListaUsuarios[0].Nombre;

                return View(seguimiento);
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"=== EXCEPCIÓN EN EDITAR ===");
                System.Diagnostics.Debug.WriteLine($"Exception: {ex.Message}");
                System.Diagnostics.Debug.WriteLine($"StackTrace: {ex.StackTrace}");

                TempData["Error"] = "Error al editar el anteproyecto: " + ex.Message;

                ViewBag.Asesores = Asesores;
                ViewBag.Usuario2 = ListaUsuarios[0].Username;
                ViewBag.NombreCompleto = ListaUsuarios[0].Paterno + " " + ListaUsuarios[0].Materno + " " + ListaUsuarios[0].Nombre;

                return View(seguimiento);
            }
        }

        public ActionResult Registro()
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