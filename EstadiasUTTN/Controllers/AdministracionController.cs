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
        public class AdministracionController : Controller
        {
            DBConnection db = new DBConnection();
            List<CPA> ListaCPA = new List<CPA>();
            List<Administracion> ListaAdmi = new List<Administracion>();
            List<Perfil> ListaPerfil = new List<Perfil>();
            List<Grado> ListaGrado = new List<Grado>();
            List<Grupo> ListaGrupo = new List<Grupo>();
            List<Turno> ListaTurno = new List<Turno>();
            List<Area> ListaArea = new List<Area>();
            List<Años> ListaAño = new List<Años>();
            List<Periodos> ListaPeriodo = new List<Periodos>();
            List<Usuario> ListaUsuario = new List<Usuario>();
            List<IndexAlumno> Alumnos2 = new List<IndexAlumno>();


            public AdministracionController()
            {
                ListaCPA = db.GetCPA();
                ListaAdmi = db.GetADMI();
                ListaPerfil = db.GetPerfiles();
                ListaGrado = db.GetGrados();
                ListaGrupo = db.GetGrupos();
                ListaTurno = db.GetTurnos();
                ListaArea = db.GetAreas();
                ListaUsuario = db.GetUsuarios();
                ListaAño = db.GetAño();
                ListaPeriodo = db.GetPeriodo();
                //Alumnos2 = db.GetAvanceAlumno((int)System.Web.HttpContext.Current.Session["Usuario"]);
            }

            // GET: TI
            public ActionResult Index()
            {
                ViewBag.Areas = ListaArea;

                return View(ListaAdmi);
            }

            // GET: TI/Details/5
            public ActionResult Details(int? id)
            {
                if (id == null)
                    return RedirectToAction("Index");

            Administracion cpa = ListaAdmi.FirstOrDefault(x => x.IdCPA == id);
            ViewBag.Password = ListaUsuario.FirstOrDefault(x => x.Username == cpa.IdUsuario).Contraseña;
                if (cpa != null)
                    return View(cpa);

                return RedirectToAction("Index");
            }


            // GET: TI/Edit/5
            public ActionResult Edit(int? id)
            {
                if (id == null) // Si el id es nulo regresa al index
                    return RedirectToAction("Index");

                // Busca el usuario en la lista y lo recupera por su id
                CPA cpa = ListaCPA.FirstOrDefault(x => x.IdCPA == id);

                ViewBag.Area = ListaArea;
                ViewBag.Grado = ListaGrado;
                ViewBag.Grupo = ListaGrupo;
                ViewBag.Turno = ListaTurno;
                ViewBag.Año = ListaAño;
                ViewBag.Periodo = ListaPeriodo;
                ViewBag.Usuario = ListaUsuario;

                if (cpa != null)
                    return View(cpa);
                // Si no encuentra al usuario regresa al index
                return RedirectToAction("Index");
            }

            // POST: TI/Edit/5
            [HttpPost]
            public ActionResult Edit(CPA cpa)
            {
                ListaArea = db.GetAreas();
                ListaGrado = db.GetGrados();
                ListaGrupo = db.GetGrupos();
                ListaTurno = db.GetTurnos();
                ListaAño = db.GetAño();
                ListaPeriodo = db.GetPeriodo();
                ListaUsuario = db.GetUsuarios();

                if (ModelState.IsValid)
                {
                    db.SetCPA2(cpa, 2);
                    TempData["EditSuccess"] = "La carta de presentación ha sido editado.";
                    return RedirectToAction("Index");
                }
                // Si los datos no son correctos regresa al formulario de Edit
                return View(cpa);
            }

            // GET: TI/Delete/5
            public ActionResult Delete(int? id)
            {
                if (id == null) // Si el id es nulo regresa al index
                    return RedirectToAction("Index");

                CPA cpa = ListaCPA.FirstOrDefault(x => x.IdCPA == id);
                if (cpa != null)
                    return View(cpa);   // Muestra la vista detalles y envia el Perfil

                // Si no encuentra el Perfil regresa al index
                return RedirectToAction("Index");
            }

            // POST: TI/Delete/5
            [HttpPost]
            public ActionResult Delete(int? id, CPA cpa)
            {
                if (id == null) // Si el id es nulo regresa al index
                    return RedirectToAction("Index");

                cpa.IdCPA = (int)id;
                db.SetCPA2(cpa, 3);

                TempData["DeleteSuccess"] = "La carta de presentación ha sido eliminada.";
                // Si no encuentra el usuario regresa al index
                return RedirectToAction("Index");
            }

            public ActionResult Print()
            {
                return View(ListaAdmi);
            }

            public ActionResult PrintPartialViewToPdf(int id)
            {

                Administracion cpadetails = ListaAdmi.FirstOrDefault(e => e.IdCPA == id);
            //var report = new PartialViewAsPdf("~/Views/Administracion/Print.cshtml", cpadetails)
            var report = new PartialViewAsPdf("~/Views/Administracion/PrintVE.cshtml", cpadetails)
            {
                PageSize = Rotativa.Options.Size.Letter,
                    PageMargins = new Rotativa.Options.Margins(0, 0, 0, 0)
                };
            return report;

            }
            public ActionResult Print2()
            {
                return View(ListaAdmi);
            }

            public ActionResult PrintPartialViewToPdf2(int id)
            {

                Administracion cpadetails = ListaAdmi.FirstOrDefault(e => e.IdCPA == id);
            //var report = new PartialViewAsPdf("~/Views/Administracion/Print2.cshtml", cpadetails)
            var report = new PartialViewAsPdf("~/Views/Administracion/PrintVE.cshtml", cpadetails)
            {
                PageSize = Rotativa.Options.Size.Letter,
                    PageMargins = new Rotativa.Options.Margins(0, 0, 0, 0)
                };
            return report;

            }


            public ActionResult Print3()
            {
                return View(ListaAdmi);
            }

            public ActionResult PrintPartialViewToPdf3(int id)
            {

                Administracion cpadetails = ListaAdmi.FirstOrDefault(e => e.IdCPA == id);
            //var report = new PartialViewAsPdf("~/Views/Administracion/Print3.cshtml", cpadetails)
            var report = new PartialViewAsPdf("~/Views/Administracion/PrintVE.cshtml", cpadetails)
            {
                PageSize = Rotativa.Options.Size.Letter,
                    PageMargins = new Rotativa.Options.Margins(0, 0, 0, 0)
                };
            return report;

            }



            public ActionResult Print4()
            {
                return View(ListaAdmi);
            }

            public ActionResult PrintPartialViewToPdf4(int id)
            {

                Administracion cpadetails = ListaAdmi.FirstOrDefault(e => e.IdCPA == id);
            //var report = new PartialViewAsPdf("~/Views/Administracion/Print4.cshtml", cpadetails)
            var report = new PartialViewAsPdf("~/Views/Administracion/PrintVE.cshtml", cpadetails)
            {
                PageSize = Rotativa.Options.Size.Letter,
                    PageMargins = new Rotativa.Options.Margins(0, 0, 0, 0)
                };
            return report;

            }


            public ActionResult IndexAlumno()
            {
                foreach (IndexAlumno a in Alumnos2)
                {
                    a.Etapa = db.GetEtapa(a.IdIndex); // Recuperas el objeto de avance para cada CPA
                }
                // El return muestra la vista de index de Proveedores
                // Entre los parentecis le enviamos la lista de Proveedores

                return View(Alumnos2);
            }

            [HttpPost]
            public ActionResult IndexAlumno(int IdIndex, int Etapa)
            {
                //  A traves de este metodo actualizas la etapa para ese registro o bien lo creas
                db.SetAsesorAlumnoEtapa(IdIndex, Etapa);
                //Alumnos2 = db.GetAvanceAlumno();
                foreach (IndexAlumno a in Alumnos2)
                {

                    a.Etapa = db.GetEtapa(a.IdIndex); // Recuperas el objeto de avance para cada CPA
                }
                return View(Alumnos2);
            }

        }
    }