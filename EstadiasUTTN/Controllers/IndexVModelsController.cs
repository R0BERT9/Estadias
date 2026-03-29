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
    [CustomAuthorize(Users = "1")]
    public class IndexVModelsController : Controller
    {
        DBConnection db = new DBConnection();
        List<CPA> ListaCPA = new List<CPA>();
        List<IndexVM> ListaCPAIndex = new List<IndexVM>();
        List<CPADetails> ListaDetails = new List<CPADetails>();
        List<Perfil> ListaPerfil = new List<Perfil>();
        List<Grado> ListaGrado = new List<Grado>();
        List<Grupo> ListaGrupo = new List<Grupo>();
        List<Turno> ListaTurno = new List<Turno>();
        List<Area> ListaArea = new List<Area>();
        List<Usuario> ListaUsuario = new List<Usuario>();

        public IndexVModelsController()
        {
            ListaCPA = db.GetCPA();
            ListaCPAIndex = db.GetIndex();
            ListaPerfil = db.GetPerfiles();
            ListaGrado = db.GetGrados();
            ListaGrupo = db.GetGrupos();
            ListaTurno = db.GetTurnos();
            ListaArea = db.GetAreas();
            ListaUsuario = db.GetUsuarios();
        }

        // GET: IndexVModels - Vista principal sin datos (los datos se cargarán por AJAX)
        public ActionResult Index()
        {
            // Obtener todas las áreas para el dropdown de filtrado
            var areas = ListaCPAIndex.Select(x => x.area).Distinct().OrderBy(x => x).ToList();
            ViewBag.Areas = new SelectList(areas);

            return View();
        }

        [HttpPost]
        public ActionResult ObtenerDatos(string areaFiltro = "", int draw = 1, int start = 0, int length = 20)
        {
            // Filtrar por área si se seleccionó alguna
            var resultados = ListaCPAIndex;
            if (!string.IsNullOrEmpty(areaFiltro))
            {
                resultados = ListaCPAIndex.Where(x => x.area == areaFiltro).ToList();
            }

            // Total de registros antes de filtrar
            int totalRecords = resultados.Count;

            // Aplicar paginación
            var paginatedData = resultados.Skip(start).Take(length).ToList();

            // Crear objeto de respuesta para DataTables
            var response = new
            {
                draw = draw,                   // Identificador enviado por DataTables
                recordsTotal = totalRecords,   // Total de registros sin filtro
                recordsFiltered = totalRecords, // Total de registros después de filtrar
                data = paginatedData           // Datos paginados
            };

            return Json(response);
        }

        public ActionResult Details(int? id)
        {
            if (id == null)
                return RedirectToAction("Index");

            IndexVM cpa = ListaCPAIndex.FirstOrDefault(x => x.IdCPA == id);
            if (cpa != null)
                return View(cpa);

            return RedirectToAction("Index");
        }

        public ActionResult ConvertToPDF()
        {
            var a = new ActionAsPdf("Print") { FileName = "Carta_De_Presentacion.pdf" };
            a.Cookies = Request.Cookies.AllKeys.ToDictionary(k => k, k => Request.Cookies[k].Value);
            a.FormsAuthenticationCookieName = System.Web.Security.FormsAuthentication.FormsCookieName;
            a.CustomSwitches = "--load-error-handling ignore";
            return a;
        }

        public ActionResult Print()
        {
            return View(ListaCPAIndex);
        }

        // GET: IndexVModels/Edit/5
        public ActionResult Edit(int? id)
        {
            if (id == null)
                return RedirectToAction("Index");

            IndexVM cpa = ListaCPAIndex.FirstOrDefault(x => x.IdCPA == id);
            if (cpa == null)
                return RedirectToAction("Index");

            // Cargar datos para los dropdown lists
            ViewBag.Area = ListaArea;
            ViewBag.Grado = ListaGrado;
            ViewBag.Grupo = ListaGrupo;
            ViewBag.Turno = ListaTurno;

            return View(cpa);
        }

        // POST: IndexVModels/Edit/5
        [HttpPost]
        [ValidateAntiForgeryToken]
        public ActionResult Edit(CPA cpa)
        {
            if (ModelState.IsValid)
            {
                try
                {
                    // Actualizar el CPA en la base de datos
                    db.UpdateCPA(cpa);
                    return RedirectToAction("Index");
                }
                catch
                {
                    // Manejar errores
                    // Cargar datos para los dropdown lists en caso de error
                    ViewBag.Area = ListaArea;
                    ViewBag.Grado = ListaGrado;
                    ViewBag.Grupo = ListaGrupo;
                    ViewBag.Turno = ListaTurno;
                    return View(cpa);
                }
            }

            // Si el modelo no es válido, recarga los dropdown lists
            ViewBag.Area = ListaArea;
            ViewBag.Grado = ListaGrado;
            ViewBag.Grupo = ListaGrupo;
            ViewBag.Turno = ListaTurno;
            return View(cpa);
        }

        // GET: IndexVModels/Delete/5
        public ActionResult Delete(int? id)
        {
            if (id == null)
                return RedirectToAction("Index");

            // Usar ListaCPAIndex en lugar de ListaCPA para obtener un objeto IndexVM
            IndexVM cpa = ListaCPAIndex.FirstOrDefault(x => x.IdCPA == id);
            if (cpa == null)
                return RedirectToAction("Index");

            return View(cpa);
        }

        // POST: IndexVModels/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public ActionResult DeleteConfirmed(int id)
        {
            try
            {
                // Eliminar el CPA de la base de datos
                db.DeleteCPA(id);
                return RedirectToAction("Index");
            }
            catch (Exception ex)
            {
                // Manejar errores
                ModelState.AddModelError("", "Error al eliminar: " + ex.Message);

                // Recuperar el objeto para mostrar nuevamente la vista
                IndexVM cpa = ListaCPAIndex.FirstOrDefault(x => x.IdCPA == id);
                return View(cpa);
            }
        }

        public ActionResult PrintPartialViewToPdf(int id)
        {
            IndexVM cpa = ListaCPAIndex.FirstOrDefault(e => e.IdCPA == id);
            var report = new PartialViewAsPdf("~/Views/IndexVmodels/Print.cshtml", cpa);
            return report;
        }
    }
}