using EstadiasUTTN.Models;
using EstadiasUTTN.ViewModel;
using Microsoft.Ajax.Utilities;
using System;
using System.Collections.Generic;
using System.Configuration;
using System.Data;
using System.Data.SqlClient;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EstadiasUTTN.Controllers
{

    [CustomAuthorize(Users = "1,4,1014")]
    public class SeguimientoCoordinadorController : Controller
    {
        List<Seguimiento> ListaSeguimientos = new List<Seguimiento>();
        List<Asesor> Asesores = new List<Asesor>();
        List<Usuario> ListaUsuario = new List<Usuario>();
        List<CPA> ListaCPA = new List<CPA>();
        List<IndexSeguimiento> Indexseguimientos = new List<IndexSeguimiento>();
        DBConnection db = new DBConnection();

        public SeguimientoCoordinadorController()
        {
            bool esAdmin = System.Web.HttpContext.Current.Session["IdPerfil"] != null &&
                          Convert.ToInt32(System.Web.HttpContext.Current.Session["IdPerfil"]) == 1;

            if (esAdmin)
            {
                Indexseguimientos = db.GetAllIndexSeguimiento();

                ListaSeguimientos = db.GetAllSeguimiento();
                Asesores = db.GetAllAsesores();
            }
            else
            {
                ListaSeguimientos = db.GetSeguimiento((int)System.Web.HttpContext.Current.Session["Area"]);
                Asesores = db.GetAsesor((int)System.Web.HttpContext.Current.Session["Area"]);
                Indexseguimientos = db.GetIndexSeguimiento((int)System.Web.HttpContext.Current.Session["Area"]);
            }

            ListaUsuario = db.GetAllUsuarios();
            ListaCPA = db.GetCPA();
        }

        public ActionResult Index()
        {
            foreach (Seguimiento a in ListaSeguimientos)
            {
                a.Asesor = Asesores.FirstOrDefault(x => x.IdAsesor == a.IdAsesor);
            }
            return View(ListaSeguimientos);
        }

        public ActionResult Details(int? id)
        {
            if (id == null)
                return RedirectToAction("Registro");

            Seguimiento seg = ListaSeguimientos.FirstOrDefault(x => x.IdSeguimiento == id);
            if (seg != null)
            {
                seg.Asesor = Asesores.FirstOrDefault(x => x.IdAsesor == seg.IdAsesor);
                seg.Usuario = ListaUsuario.FirstOrDefault(u => u.Username == seg.IdUsuario);
                return View(seg);
            }
            return RedirectToAction("Registro");
        }

        public ActionResult Edit(int? id)
        {

            if (id == null)
                return RedirectToAction("Registro");

            Seguimiento seg = ListaSeguimientos.FirstOrDefault(x => x.IdSeguimiento == id);
            ViewBag.Asesor = Asesores;

            if (seg != null)
                return View(seg);
            return RedirectToAction("Registro");
        }

        [HttpPost]
        public ActionResult Edit(Seguimiento seg)
        {
            Asesores = db.GetAsesor();
            if (ModelState.IsValid)
            {
                db.SetSeguimiento1(seg, 2);
                return RedirectToAction("Registro");
            }
            return View(seg);
        }

        public ActionResult Delete(int? id)
        {
            if (id == null)
                return RedirectToAction("Registro");

            Seguimiento seg = ListaSeguimientos.FirstOrDefault(x => x.IdSeguimiento == id);
            if (seg != null)

                return View(seg);
            return RedirectToAction("Registro");
        }

        [HttpPost]
        public ActionResult Delete(int? id, Seguimiento seguimiento)
        {
            if (id == null)
                return RedirectToAction("Registro");
            seguimiento = ListaSeguimientos.FirstOrDefault(x => x.IdSeguimiento == id);
            db.SetSeguimiento1(seguimiento, 3);
            TempData["DeleteSuccess"] = "El seguimiento acádemico ha sido eliminado.";
            return RedirectToAction("Registro");
        }

        public ActionResult Registro(string nombre, string grado, string grupo, int? idCarrera)
        {
            var listaFiltrada = Indexseguimientos;

            // usuarios y carreras
            var usuarios = db.GetAllUsuarios();
            var carreras = db.GetAreas();

            // admins  filtrar por carrera
            bool esAdmin = System.Web.HttpContext.Current.Session["IdPerfil"] != null &&
                           Convert.ToInt32(System.Web.HttpContext.Current.Session["IdPerfil"]) == 1;

            if (esAdmin && idCarrera.HasValue)
            {
                var usuariosDeCarrera = ListaCPA
                    .Where(u => u.IdArea == idCarrera.Value)
                    .Select(u => u.IdUsuario)
                    .ToList();

                listaFiltrada = listaFiltrada
                    .Where(x => usuariosDeCarrera.Contains(x.IdUsuario))
                    .ToList();
            }

            // nombre
            if (!string.IsNullOrEmpty(nombre))
            {
                listaFiltrada = listaFiltrada
                    .Where(x => x.Nombre != null && x.Nombre.ToLower().Contains(nombre.ToLower()))
                    .ToList();
            }

            // grado
            if (!string.IsNullOrEmpty(grado))
            {
                listaFiltrada = listaFiltrada
                    .Where(x => x.Grado != null && x.Grado == grado)
                    .ToList();
            }

            // grupo
            if (!string.IsNullOrEmpty(grupo))
            {
                listaFiltrada = listaFiltrada
                    .Where(x => x.Grupo != null && x.Grupo == grupo)
                    .ToList();
            }

            ViewBag.Grados = Indexseguimientos
                .Where(x => !string.IsNullOrEmpty(x.Grado))
                .Select(x => x.Grado)
                .Distinct()
                .ToList();

            ViewBag.Grupos = Indexseguimientos
                .Where(x => !string.IsNullOrEmpty(x.Grupo))
                .Select(x => x.Grupo)
                .Distinct()
                .ToList();

            // admin filtro de carreras 
            ViewBag.Carreras = esAdmin ? carreras : null;
            ViewBag.Usuarios = usuarios;
            ViewBag.TodasLasCarreras = carreras;

            // etapas
            ViewBag.Etapas = new List<Etapas>();
            foreach (IndexSeguimiento a in listaFiltrada)
            {
                ViewBag.Etapas.Add(db.GetEtapa(db.GetIdCPA_Mat(a.IdUsuario)));
            }

            return View(listaFiltrada);
        }

        public ActionResult ObtenerDatosRegistro(string nombre, string grado, string grupo, int? idCarrera)
        {
            var listaFiltrada = Indexseguimientos;
            bool esAdmin = Session["IdPerfil"] != null && Convert.ToInt32(Session["IdPerfil"]) == 1;

            // filtros
            if (esAdmin && idCarrera.HasValue)
            {
                var usuariosDeCarrera = ListaCPA
                    .Where(u => u.IdArea == idCarrera.Value)
                    .Select(u => u.IdUsuario)
                    .ToList();

                listaFiltrada = listaFiltrada
                    .Where(x => usuariosDeCarrera.Contains(x.IdUsuario))
                    .ToList();
            }

            if (!string.IsNullOrEmpty(nombre))
            {
                listaFiltrada = listaFiltrada
                    .Where(x => x.Nombre != null && x.Nombre.ToLower().Contains(nombre.ToLower()))
                    .ToList();
            }

            if (!string.IsNullOrEmpty(grado))
            {
                listaFiltrada = listaFiltrada
                    .Where(x => x.Grado != null && x.Grado == grado)
                    .ToList();
            }

            if (!string.IsNullOrEmpty(grupo))
            {
                listaFiltrada = listaFiltrada
                    .Where(x => x.Grupo != null && x.Grupo == grupo)
                    .ToList();
            }

            // etapas 
            var etapas = new List<Etapas>();
            foreach (IndexSeguimiento a in listaFiltrada)
            {
                etapas.Add(db.GetEtapa(db.GetIdCPA_Mat(a.IdUsuario)));
            }

            var datosCompletos = listaFiltrada.Select((item, index) => new {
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
                Etapa = etapas[index].Etapa1
            }).ToList();

            return Json(datosCompletos, JsonRequestBehavior.AllowGet);
        }

        private string ObtenerNombreCarrera(string idUsuario)
        {
            var usuario = ListaCPA.FirstOrDefault(u => u.IdUsuario == idUsuario);
            if (usuario != null)
            {
                var carrera = db.GetAreas().FirstOrDefault(c => c.IdArea == usuario.IdArea);
                return carrera != null ? carrera.nombre : "Sin carrera asignada";
            }
            return "Usuario no encontrado";
        }


        public ActionResult RegistroIMG(string nombre, string grado, string grupo)
        {
            int idarea = (int)System.Web.HttpContext.Current.Session["Area"];

            List<IndexSeguimiento> lista = db.GetIndexSeguimientoConFoto(idarea);

            if (!string.IsNullOrEmpty(nombre))
                lista = lista.Where(x => x.Nombre.ToLower().Contains(nombre.ToLower())).ToList();

            if (!string.IsNullOrEmpty(grado))
                lista = lista.Where(x => x.Grado == grado).ToList();

            if (!string.IsNullOrEmpty(grupo))
                lista = lista.Where(x => x.Grupo == grupo).ToList();

            ViewBag.Grados = lista.Select(x => x.Grado).Distinct().ToList();
            ViewBag.Grupos = lista.Select(x => x.Grupo).Distinct().ToList();

            return View(lista);
        }

        //public ActionResult IndexCoordinadorIMG()
        //{
        //    int idarea = (int)Session["Area"];
        //    string idu = Session["Usuario"].ToString();
        //    string idusuario = Session["Username"].ToString();
        //    int tipo = 9;

        //    List<IndexAsesorAlumno> lista = db.GetCPAAsesorIMG(idarea, idu, idusuario, tipo);
        //    return View(lista);
        //}
    }
}