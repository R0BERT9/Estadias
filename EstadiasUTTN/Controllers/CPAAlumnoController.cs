using EstadiasUTTN.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using static EstadiasUTTN.Models.DBConnection;

namespace EstadiasUTTN.Controllers
{
    [CustomAuthorize(Users = "2")]
    public class CPAAlumnoController : Controller
    {
        DBConnection db = new DBConnection();

        List<CPA> ListaCPA = new List<CPA>();
        List<Grado> ListaGrado = new List<Grado>();
        List<Grupo> ListaGrupo = new List<Grupo>();
        List<Turno> ListaTurno = new List<Turno>();
        List<Area> ListaArea = new List<Area>();
        List<Periodos> ListaPeriodo = new List<Periodos>();
        List<Años> ListaAño = new List<Años>();
        List<Usuario> ListaUsuario = new List<Usuario>();
        List<Usuario> ListaUsuario2 = new List<Usuario>();

        public CPAAlumnoController()
        {
            ListaCPA = db.GetCPA();
            ListaGrado = db.GetGrados();
            ListaGrupo = db.GetGrupos();
            ListaTurno = db.GetTurnos();
            ListaArea = db.GetAreas();
            ListaPeriodo = db.GetPeriodo();
            ListaAño = db.GetAño();
            ListaUsuario = db.GetUsuarios2();
            ListaUsuario2 = db.GetUsuarios3();
        }

        // GET: CPA
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult IndexMenu()
        {
            return View();
        }

        //// GET: CPA/Details/5
        //public ActionResult Details(int id)
        //{
        //    return View();
        //}

        // GET: CPA/Create
        public ActionResult Create()
        {
            ViewBag.Grado = ListaGrado;
            ViewBag.Grupo = ListaGrupo;
            ViewBag.Turno = ListaTurno;
            ViewBag.Año = ListaAño;
            ViewBag.Periodo = ListaPeriodo;
            ViewBag.Area = ListaArea;
            ViewBag.Usuario = ListaUsuario[0].Username;
            ViewBag.Usuario2 = ListaUsuario[0].CorreoElectronico;
            ViewBag.NombreCom = ListaUsuario[0].Paterno + " " + ListaUsuario[0].Materno + " " + ListaUsuario[0].Nombre;
            return View();
        }

        [HttpPost]
        public ActionResult Create(CPA cpa)
        {
            if (ModelState.IsValid)
            {
                db.SetCPA2(cpa, 1);
                TempData["Success"] = "Tu carta ha sido solicitada, favor de acudir con tu coordinador de estadías para el seguimiento y entrega, gracias.";
                Session["IdCPA"] = db.GetProgresoUsuarioPlataforma(cpa.IdUsuario).IdCPA;

                var solicitudes = db.getSolicitudesFiltered();
                var solicitud = solicitudes.FirstOrDefault(s => s.Username == cpa.IdUsuario);
                if (solicitud != null)
                {
                    var segAdmins = db.GetSeguimientoAdministrativos(0);
                    var segAdmin = segAdmins.FirstOrDefault(x => x.Matricula == cpa.IdUsuario);
                    if (segAdmin != null)
                    {
                        // CV Español
                        if (!string.IsNullOrEmpty(solicitud.CV_español_ruta))
                        {
                            var newPath = CopySolicitudFileToSegAdmin(solicitud.CV_español_ruta, segAdmin, "cv");
                            if (!string.IsNullOrEmpty(newPath))
                            {
                                db.SetNombreArchivo(segAdmin.Id_SegimientoAdmin, cpa.IdUsuario, "cv", newPath);
                                db.SetSeguimientoAdministrativo(segAdmin.Id_SegimientoAdmin, cpa.IdUsuario, "cv", 0);
                            }
                        }
                        // CV Inglés
                        if (!string.IsNullOrEmpty(solicitud.CV_ingles_ruta))
                        {
                            var newPath = CopySolicitudFileToSegAdmin(solicitud.CV_ingles_ruta, segAdmin, "cvIG");
                            if (!string.IsNullOrEmpty(newPath))
                            {
                                db.SetNombreArchivo(segAdmin.Id_SegimientoAdmin, cpa.IdUsuario, "cvIG", newPath);
                                db.SetSeguimientoAdministrativo(segAdmin.Id_SegimientoAdmin, cpa.IdUsuario, "cvIG", 0);
                            }
                        }
                        // Constancia IMSS
                        if (!string.IsNullOrEmpty(solicitud.Constancia_IMSS_ruta))
                        {
                            var newPath = CopySolicitudFileToSegAdmin(solicitud.Constancia_IMSS_ruta, segAdmin, "sf");
                            if (!string.IsNullOrEmpty(newPath))
                            {
                                db.SetNombreArchivo(segAdmin.Id_SegimientoAdmin, cpa.IdUsuario, "sf", newPath);
                                db.SetSeguimientoAdministrativo(segAdmin.Id_SegimientoAdmin, cpa.IdUsuario, "sf", 0);
                            }
                        }
                    }
                }
                return RedirectToAction("Index", "CPAAlumno");
            }
            return View(cpa);
        }

        public ActionResult CreateSinCPA()
        {
            ViewBag.Grado = ListaGrado;
            ViewBag.Grupo = ListaGrupo;
            ViewBag.Turno = ListaTurno;
            ViewBag.Año = ListaAño;
            ViewBag.Periodo = ListaPeriodo;
            ViewBag.Area = ListaArea;
            ViewBag.Usuario = ListaUsuario[0].Username;
            ViewBag.Usuario2 = ListaUsuario[0].CorreoElectronico;
            ViewBag.NombreCom = ListaUsuario[0].Paterno + " " + ListaUsuario[0].Materno + " " + ListaUsuario[0].Nombre;
            return View();
        }

        [HttpPost]
        public ActionResult CreateSinCPA(CPA cpa)
        {
            cpa.NombreEmpresa = "NA";
            cpa.NombreEmpresario = "NA";
            cpa.PuestoEmpresario = "NA";
            cpa.NSS = "NA000000001";
            cpa.CURP = "NA0000000000000001";

            //ModelState.ClearValidationState(nameof(cpa));
            ModelState.Clear();
            if (TryValidateModel(cpa, nameof(cpa)))
            {
                db.SetCPA2(cpa, 1);
                //TempData["Success"] = "Tu carta a sido solicitada, favor de acudir con tu coordinador de estadías para el seguimiento y entrega, gracias.";
                Session["IdCPA"] = db.GetProgresoUsuarioPlataforma(cpa.IdUsuario).IdCPA;
                TempData["Success"] = "Tu información ha sido guardada.";
                return RedirectToAction("Index", "CPAAlumno");
            }
            //if (ModelState.IsValid)
            //{
            //    db.SetCPA2(cpa, 1);
            //    //TempData["Success"] = "Tu carta a sido solicitada, favor de acudir con tu coordinador de estadías para el seguimiento y entrega, gracias.";
            //    Session["IdCPA"] = db.GetProgresoUsuarioPlataforma(cpa.IdUsuario).IdCPA;
            //    return RedirectToAction("Index", "CPAAlumno");
            //}
            return View(cpa);
        }

        public ActionResult Edit()
        {
            ViewBag.Grado = ListaGrado;
            ViewBag.Grupo = ListaGrupo;
            ViewBag.Turno = ListaTurno;
            ViewBag.Año = ListaAño;
            ViewBag.Periodo = ListaPeriodo;
            ViewBag.Area = ListaArea;
            ViewBag.Usuario = ListaUsuario[0].Username;
            ViewBag.Usuario2 = ListaUsuario[0].CorreoElectronico;
            ViewBag.NombreCom = ListaUsuario[0].Paterno + " " + ListaUsuario[0].Materno + " " + ListaUsuario[0].Nombre;

            CPA carta = db.GetCPA().FirstOrDefault(x => x.IdUsuario == ListaUsuario[0].Username);

            return View(carta);
        }

        [HttpPost]
        public ActionResult Edit(CPA cpa)
        {
            var original = db.GetCPA().FirstOrDefault(x => x.IdCPA == cpa.IdCPA);
            if (original == null)
            {
                ModelState.AddModelError("", "No se encontró el registro a editar.");
                return View(cpa);
            }

            string usuarioActual = ListaUsuario[0].Username;
            if (!string.Equals(original.IdUsuario, usuarioActual, StringComparison.OrdinalIgnoreCase))
            {
                ModelState.AddModelError("", "No tienes permiso para editar este registro.");
                return View(cpa);
            }

            cpa.IdUsuario = original.IdUsuario;
            cpa.IdPeriodo = original.IdPeriodo;
            cpa.IdAño = original.IdAño;

            if (ModelState.IsValid)
            {
                db.SetCPA2(cpa, 2);
                TempData["Success"] = "Tu carta ha sido editada";
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Grado = ListaGrado;
            ViewBag.Grupo = ListaGrupo;
            ViewBag.Turno = ListaTurno;
            ViewBag.Año = ListaAño;
            ViewBag.Periodo = ListaPeriodo;
            ViewBag.Area = ListaArea;
            ViewBag.Usuario = ListaUsuario[0].Username;
            ViewBag.Usuario2 = ListaUsuario[0].CorreoElectronico;
            ViewBag.NombreCom = ListaUsuario[0].Paterno + " " + ListaUsuario[0].Materno + " " + ListaUsuario[0].Nombre;

            return View(cpa);
        }

        public ActionResult EditSinCPA()
        {
            ViewBag.Grado = ListaGrado;
            ViewBag.Grupo = ListaGrupo;
            ViewBag.Turno = ListaTurno;
            ViewBag.Año = ListaAño;
            ViewBag.Periodo = ListaPeriodo;
            ViewBag.Area = ListaArea;
            ViewBag.Usuario = ListaUsuario[0].Username;
            ViewBag.Usuario2 = ListaUsuario[0].CorreoElectronico;
            ViewBag.NombreCom = ListaUsuario[0].Paterno + " " + ListaUsuario[0].Materno + " " + ListaUsuario[0].Nombre;

            CPA carta = db.GetCPA().FirstOrDefault(x => x.IdUsuario == ListaUsuario[0].Username);

            return View(carta);
        }

        [HttpPost]
        public ActionResult EditSinCPA(CPA cpa)
        {
            cpa.NombreEmpresa = "NA";
            cpa.NombreEmpresario = "NA";
            cpa.PuestoEmpresario = "NA";
            cpa.NSS = "NA000000001";
            cpa.CURP = "NA0000000000000001";

            ModelState.Clear();
            if (TryValidateModel(cpa, nameof(cpa)))
            {
                db.SetCPA2(cpa, 2);
                TempData["Success"] = "Tu Información general ha sido editada.";
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Grado = ListaGrado;
            ViewBag.Grupo = ListaGrupo;
            ViewBag.Turno = ListaTurno;
            ViewBag.Año = ListaAño;
            ViewBag.Periodo = ListaPeriodo;
            ViewBag.Area = ListaArea;
            ViewBag.Usuario = ListaUsuario[0].Username;
            ViewBag.Usuario2 = ListaUsuario[0].CorreoElectronico;
            ViewBag.NombreCom = ListaUsuario[0].Paterno + " " + ListaUsuario[0].Materno + " " + ListaUsuario[0].Nombre;

            return View(cpa);
        }

        private string CopySolicitudFileToSegAdmin(string sourceRelativePath, EstadiasUTTN.Models.SeguimientoAdministrativo segAdmin, string tipo)
        {
            if (string.IsNullOrEmpty(sourceRelativePath))
                return null;

            string sourcePath = Server.MapPath("~/" + sourceRelativePath.Replace("\\", "/"));
            if (!System.IO.File.Exists(sourcePath))
                return null;

            string generacionFolder = string.IsNullOrWhiteSpace(segAdmin.Año) ? "SinGeneracion" : segAdmin.Año.Replace(" ", "_");
            string carreraFolder = string.IsNullOrWhiteSpace(segAdmin.Nombre) ? "SinCarrera" : segAdmin.Nombre.Replace(" ", "_");
            string gradoFolder = string.IsNullOrWhiteSpace(segAdmin.Grado) ? "SinGrado" : segAdmin.Grado.Replace(" ", "_");
            string carpetaBase = Server.MapPath("~/Media/DocumentosAlumnos/");
            string[] carpetas = new[] { generacionFolder, carreraFolder, gradoFolder, segAdmin.Matricula };
            string rutaActual = carpetaBase;
            foreach (var carpeta in carpetas)
            {
                rutaActual = System.IO.Path.Combine(rutaActual, carpeta);
                if (!System.IO.Directory.Exists(rutaActual))
                    System.IO.Directory.CreateDirectory(rutaActual);
            }
            string fecha = DateTime.Now.ToString("yyyyMMdd_HHmmss");
            string nombreArchivo = $"{tipo.ToUpper()}_{fecha}{System.IO.Path.GetExtension(sourcePath)}";
            string destinoPath = System.IO.Path.Combine(rutaActual, nombreArchivo);

            System.IO.File.Copy(sourcePath, destinoPath, true);

            return nombreArchivo;
        }
    }
}