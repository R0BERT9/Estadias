using EstadiasUTTN.Models;
using EstadiasUTTN.ViewModel;
using Rotativa;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EstadiasUTTN.Controllers
{
    [CustomAuthorize(Users = "1,4,1014")]
    public class HistCPACarreraController : Controller
    {
        DBConnection db = new DBConnection();
        List<CPA> ListaCPA = new List<CPA>();
        List<CPACarrera> ListaCPACarrera = new List<CPACarrera>();
        List<Perfil> ListaPerfil = new List<Perfil>();
        List<Grado> ListaGrado = new List<Grado>();
        List<Grupo> ListaGrupo = new List<Grupo>();
        List<Turno> ListaTurno = new List<Turno>();
        List<Area> ListaArea = new List<Area>();
        List<Años> ListaAño = new List<Años>();
        List<Periodos> ListaPeriodo = new List<Periodos>();
        List<Usuario> ListaUsuario = new List<Usuario>();
        List<IndexAlumno> Alumnos2 = new List<IndexAlumno>();
        List<Carrera> ListaCarreras = new List<Carrera>();
        int idarea;

        public HistCPACarreraController()
        {
            idarea = (int)System.Web.HttpContext.Current.Session["Area"];
            ListaPerfil = db.GetPerfiles();
            ListaGrado = db.GetGrados();
            ListaGrupo = db.GetGrupos();
            ListaTurno = db.GetTurnos();
            ListaArea = db.GetAreas();
            ListaCarreras = db.GetCarrera();
            ListaUsuario = db.GetUsuarios();
            ListaAño = db.GetAño();
            ListaPeriodo = db.GetPeriodo();
        }

        // GET: HistCPACarrera
        public ActionResult Index(int? idareaFiltro)
        {
            ViewBag.lAño = ListaAño;
            ViewBag.lPeriodo = ListaPeriodo;

            // Dropdown: IdArea (valor) / CarreraAlumno (texto)
            ViewBag.lCarreras = (ListaCarreras ?? new List<Carrera>())
                .OrderBy(c => c.Area)
                .ToList();

            ViewBag.selCarrera = idareaFiltro;

            int idPerfil = Session["IdPerfil"] != null ? Convert.ToInt32(Session["IdPerfil"]) : 0;
            bool isAdmin = (idPerfil == 1 || idPerfil == 1014);

            if (isAdmin)
            {
                if (idareaFiltro.HasValue && idareaFiltro.Value > 0)
                {
                    // Un único IdArea (de tabla Carrera) => directo al SP
                    ListaCPACarrera = db.GetHistCPACarrera(idareaFiltro.Value, null, null) ?? new List<CPACarrera>();
                }
                else
                {
                    // Todas las carreras: recorrer IdArea de Carrera
                    var all = new List<CPACarrera>();
                    foreach (var c in ListaCarreras)
                        all.AddRange(db.GetHistCPACarrera(c.IdArea, null, null) ?? new List<CPACarrera>());

                    ListaCPACarrera = all.GroupBy(x => x.IdCPA).Select(g => g.First())
                                         .OrderBy(x => x.Nombre).ToList();
                }
            }
            else
            {
                // Coordinador: su IdArea
                ListaCPACarrera = db.GetHistCPACarrera(idarea, null, null) ?? new List<CPACarrera>();
            }

            return View(ListaCPACarrera);
        }


        [HttpPost]
        public ActionResult Index(int? ida, int? idp, int? idareaFiltro)
        {
            ViewBag.lAño = ListaAño;
            ViewBag.lPeriodo = ListaPeriodo;

            ViewBag.lCarreras = (ListaCarreras ?? new List<Carrera>())
                .OrderBy(c => c.Area)
                .ToList();

            ViewBag.selIda = ida;
            ViewBag.selIdp = idp;
            ViewBag.selCarrera = idareaFiltro;

            Session["IDA"] = ida;
            Session["IDP"] = idp;

            int idPerfil = Session["IdPerfil"] != null ? Convert.ToInt32(Session["IdPerfil"]) : 0;
            bool isAdmin = (idPerfil == 1 || idPerfil == 1014);

            if (isAdmin)
            {
                if (idareaFiltro.HasValue && idareaFiltro.Value > 0)
                {
                    ListaCPACarrera = db.GetHistCPACarrera(idareaFiltro.Value, ida, idp) ?? new List<CPACarrera>();
                }
                else
                {
                    var all = new List<CPACarrera>();
                    foreach (var c in ListaCarreras)
                        all.AddRange(db.GetHistCPACarrera(c.IdArea, ida, idp) ?? new List<CPACarrera>());

                    ListaCPACarrera = all.GroupBy(x => x.IdCPA).Select(g => g.First())
                                         .OrderBy(x => x.Nombre).ToList();
                }
            }
            else
            {
                ListaCPACarrera = db.GetHistCPACarrera(idarea, ida, idp) ?? new List<CPACarrera>();
            }

            return View(ListaCPACarrera);
        }




        // GET: CPACarrera/Details/5
        public ActionResult Details(int? id)
        {
            if (id == null) return RedirectToAction("Index");

            int idaSel = Session["IDA"] != null ? Convert.ToInt32(Session["IDA"]) : 0;
            int idpSel = Session["IDP"] != null ? Convert.ToInt32(Session["IDP"]) : 0;

            int idPerfil = Session["IdPerfil"] != null ? Convert.ToInt32(Session["IdPerfil"]) : 0;
            bool isAdmin = (idPerfil == 1 || idPerfil == 1014);

            // Carga lista base de donde se elegirá el registro
            if (isAdmin)
            {
                var all = new List<CPACarrera>();
                var areaIds = (ListaArea ?? new List<Area>()).Select(a => a.IdArea).Distinct();
                foreach (var aId in areaIds)
                {
                    var chunk = db.GetHistCPACarrera(aId, idaSel, idpSel);
                    if (chunk != null) all.AddRange(chunk);
                }
                ListaCPACarrera = all.GroupBy(x => x.IdCPA).Select(g => g.First()).ToList();
            }
            else
            {
                ListaCPACarrera = db.GetHistCPACarrera(idarea, idaSel, idpSel);
            }

            CPACarrera cpa = ListaCPACarrera?.FirstOrDefault(x => x.IdCPA == id);
            if (cpa == null) return RedirectToAction("Index");

            // Password del alumno
            var user = ListaUsuario.FirstOrDefault(x => x.Username == cpa.IdUsuario);
            ViewBag.Password = user != null ? user.Contraseña : "";

            return View(cpa);
        }


        public ActionResult Print()
        {
            return View(ListaCPACarrera);
        }

        public ActionResult PrintPartialViewToPdf(int id)
        {
            int ida = (int)System.Web.HttpContext.Current.Session["IDA"];
            int idp = (int)System.Web.HttpContext.Current.Session["IDP"];
            ListaCPACarrera = db.GetHistCPACarrera(idarea, ida, idp);
            CPACarrera cpadetails = ListaCPACarrera.FirstOrDefault(e => e.IdCPA == id);
            var report = new PartialViewAsPdf("~/Views/CPACarrera/PrintVE.cshtml", cpadetails)
            {
                PageSize = Rotativa.Options.Size.Letter,
                PageMargins = new Rotativa.Options.Margins(0, 0, 0, 0)
            };
            return report;

        }
        public ActionResult Print2()
        {
            return View(ListaCPACarrera);
        }

        public ActionResult PrintPartialViewToPdf2(int id)
        {
            int ida = (int)System.Web.HttpContext.Current.Session["IDA"];
            int idp = (int)System.Web.HttpContext.Current.Session["IDP"];
            ListaCPACarrera = db.GetHistCPACarrera(idarea, ida, idp);
            CPACarrera cpadetails = ListaCPACarrera.FirstOrDefault(e => e.IdCPA == id);
            var report = new PartialViewAsPdf("~/Views/CPACarrera/PrintVE.cshtml", cpadetails)
            {
                PageSize = Rotativa.Options.Size.Letter,
                PageMargins = new Rotativa.Options.Margins(0, 0, 0, 0)
            };
            return report;

        }


        public ActionResult Print3()
        {
            return View(ListaCPACarrera);
        }

        public ActionResult PrintPartialViewToPdf3(int id)
        {
            int ida = (int)System.Web.HttpContext.Current.Session["IDA"];
            int idp = (int)System.Web.HttpContext.Current.Session["IDP"];
            ListaCPACarrera = db.GetHistCPACarrera(idarea, ida, idp);
            CPACarrera cpadetails = ListaCPACarrera.FirstOrDefault(e => e.IdCPA == id);
            var report = new PartialViewAsPdf("~/Views/CPACarrera/PrintVE.cshtml", cpadetails)
            {
                PageSize = Rotativa.Options.Size.Letter,
                PageMargins = new Rotativa.Options.Margins(0, 0, 0, 0)
            };
            return report;

        }



        public ActionResult Print4()
        {
            return View(ListaCPACarrera);
        }

        public ActionResult PrintPartialViewToPdf4(int id)
        {
            int ida = (int)System.Web.HttpContext.Current.Session["IDA"];
            int idp = (int)System.Web.HttpContext.Current.Session["IDP"];
            ListaCPACarrera = db.GetHistCPACarrera(idarea, ida, idp);
            CPACarrera cpadetails = ListaCPACarrera.FirstOrDefault(e => e.IdCPA == id);
            var report = new PartialViewAsPdf("~/Views/CPACarrera/PrintVE.cshtml", cpadetails)
            {
                PageSize = Rotativa.Options.Size.Letter,
                PageMargins = new Rotativa.Options.Margins(0, 0, 0, 0)
            };
            return report;

        }
    }
}