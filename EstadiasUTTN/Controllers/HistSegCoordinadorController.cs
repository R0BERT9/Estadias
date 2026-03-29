using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;
using EstadiasUTTN.Models;
using EstadiasUTTN.ViewModel;

namespace EstadiasUTTN.Controllers
{
    [CustomAuthorize(Users = "1,4,1014")]
    public class HistSegCoordinadorController : Controller
    {
        List<Seguimiento> ListaSeguimientos = new List<Seguimiento>();
        List<Asesor> Asesores = new List<Asesor>();
        List<Usuario> ListaUsuario = new List<Usuario>();
        List<IndexSeguimiento> Indexseguimientos = new List<IndexSeguimiento>();
        List<Años> ListaAño = new List<Años>();
        List<Periodos> ListaPeriodo = new List<Periodos>();
        DBConnection db = new DBConnection();

        // ⭐ Helper para saber si es Master/Admin
        private bool EsAdmin()
        {
            return System.Web.HttpContext.Current.Session["IdPerfil"] != null &&
                   Convert.ToInt32(System.Web.HttpContext.Current.Session["IdPerfil"]) == 1;
            // Ajusta el 1 si tu Master es otro IdPerfil
        }

        public HistSegCoordinadorController()
        {
            ListaAño = db.GetAño();
            ListaPeriodo = db.GetPeriodo();

            // ⭐ Igual que en SeguimientoCoordinadorController:
            // si es admin, cargamos todos los asesores
            bool esAdmin = System.Web.HttpContext.Current.Session["IdPerfil"] != null &&
                           Convert.ToInt32(System.Web.HttpContext.Current.Session["IdPerfil"]) == 1;

            if (esAdmin)
            {
                // estos métodos ya los usas en SeguimientoCoordinadorController
                Asesores = db.GetAllAsesores();
                ListaUsuario = db.GetAllUsuarios();
            }
            else
            {
                Asesores = db.GetAsesor((int)System.Web.HttpContext.Current.Session["Area"]);
                ListaUsuario = db.GetUsuarios2();
            }
        }

        // GET: HistSegCoordinador
        public ActionResult Index()
        {
            ViewBag.lAño = ListaAño;
            ViewBag.lPeriodo = ListaPeriodo;
            return View();
        }

        [HttpPost]
        public ActionResult Index(int? ida, int? idp)
        {
            ViewBag.lAño = ListaAño;
            ViewBag.lPeriodo = ListaPeriodo;
            ViewBag.selIda = ida;
            ViewBag.selIdp = idp;

            Session["IDA"] = ida;
            Session["IDP"] = idp;

            // ⭐ Si es admin, traemos todas las áreas, si no, solo su área
            if (EsAdmin())
            {
                ListaSeguimientos = db.GetHistSeguimientoTodasLasAreas(ida, idp);
            }
            else
            {
                int idArea = (int)System.Web.HttpContext.Current.Session["Area"];
                ListaSeguimientos = db.GetHistSeguimiento(idArea, ida, idp);
            }

            foreach (Seguimiento a in ListaSeguimientos)
            {
                a.Asesor = Asesores.FirstOrDefault(x => x.IdAsesor == a.IdAsesor);
            }

            return View(ListaSeguimientos);
        }

        public ActionResult Registro()
        {
            ViewBag.lAño = ListaAño;
            ViewBag.lPeriodo = ListaPeriodo;
            return View(new List<IndexSeguimiento>());
        }

        [HttpPost]
        public ActionResult Registro(int? ida, int? idp)
        {
            ViewBag.lAño = ListaAño;
            ViewBag.lPeriodo = ListaPeriodo;
            ViewBag.selIda = ida;
            ViewBag.selIdp = idp;

            Session["IDA"] = ida;
            Session["IDP"] = idp;

            // ⭐ 1) Traemos los seguimientos según sea admin o no
            List<Seguimiento> seguimientos;

            if (EsAdmin())
            {
                seguimientos = db.GetHistSeguimientoTodasLasAreas(ida, idp);
            }
            else
            {
                int idArea = (int)System.Web.HttpContext.Current.Session["Area"];
                seguimientos = db.GetHistSeguimiento(idArea, ida, idp);
            }

            // 2) A cada seguimiento le asignamos su Asesor (igual que en Index)
            foreach (Seguimiento s in seguimientos)
            {
                s.Asesor = Asesores.FirstOrDefault(x => x.IdAsesor == s.IdAsesor);
            }

            // 3) Mapeamos Seguimiento -> IndexSeguimiento
            Indexseguimientos = seguimientos.Select(s => new IndexSeguimiento
            {
                Id = s.IdSeguimiento,
                IdUsuario = s.IdUsuario,         // matrícula
                Nombre = s.Nombre,            // nombre del alumno
                AsesorAcademico = s.Asesor?.Nombre,
                Paterno = s.Asesor?.Paterno,
                Materno = s.Asesor?.Materno,
                AsesorEmpresarial = s.AsesorEmpresarial,
                FechaRegistro = s.FechaRegistro
            }).ToList();

            ViewBag.Cantidad = Indexseguimientos.Count;

            // 4) Cargamos las etapas
            ViewBag.Etapas = new List<Etapas>();
            foreach (var a in Indexseguimientos)
            {
                ViewBag.Etapas.Add(
                    db.GetEtapa(
                        db.GetHistIdCPA_Mat(a.IdUsuario, ida ?? 0, idp ?? 0)
                    )
                );
            }

            // Para el link de Details
            ViewBag.IDA = ida;
            ViewBag.IDP = idp;

            return View(Indexseguimientos);
        }

        public ActionResult Details(int? id)
        {
            if (id == null)
                return RedirectToAction("Registro");

            int ida = (int)System.Web.HttpContext.Current.Session["IDA"];
            int idp = (int)System.Web.HttpContext.Current.Session["IDP"];

            // ⭐ Volvemos a aplicar la misma lógica admin / coordinador
            if (EsAdmin())
            {
                ListaSeguimientos = db.GetHistSeguimientoTodasLasAreas(ida, idp);
            }
            else
            {
                int idArea = (int)System.Web.HttpContext.Current.Session["Area"];
                ListaSeguimientos = db.GetHistSeguimiento(idArea, ida, idp);
            }

            Seguimiento seg = ListaSeguimientos.FirstOrDefault(x => x.IdSeguimiento == id);
            if (seg != null)
            {
                seg.Asesor = Asesores.FirstOrDefault(x => x.IdAsesor == seg.IdAsesor);
                return View(seg);
            }
            return RedirectToAction("Registro");
        }

        // GET: HistSegCoordinador/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: HistSegCoordinador/Create
        [HttpPost]
        public ActionResult Create(FormCollection collection)
        {
            try
            {
                // TODO: Add insert logic here
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: HistSegCoordinador/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: HistSegCoordinador/Edit/5
        [HttpPost]
        public ActionResult Edit(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add update logic here
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }

        // GET: HistSegCoordinador/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: HistSegCoordinador/Delete/5
        [HttpPost]
        public ActionResult Delete(int id, FormCollection collection)
        {
            try
            {
                // TODO: Add delete logic here
                return RedirectToAction("Index");
            }
            catch
            {
                return View();
            }
        }
    }
}