using EstadiasUTTNCore.Models;
using EstadiasUTTNCore.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using Rotativa.AspNetCore; // Cambio a la versión de AspNetCore
using System;
using System.Collections.Generic;
using System.Linq;

namespace EstadiasUTTNCore.Controllers
{
    // Asegúrate de que tu CustomAuthorizeAttribute esté migrado a Microsoft.AspNetCore.Authorization
    // [CustomAuthorize(Users = "1,4,1014")] 
    public class AdministracionController : Controller
    {
        private readonly DBConnection _db;

        // Inyectamos la conexión (Estándar .NET 10)
        public AdministracionController(DBConnection db)
        {
            _db = db;
        }

        // Métodos de apoyo para cargar listas (Mejor rendimiento que cargarlas en el constructor)
        private void CargarCatalogos()
        {
            ViewBag.Area = _db.GetAreas();
            ViewBag.Grado = _db.GetGrados();
            ViewBag.Grupo = _db.GetGrupos();
            ViewBag.Turno = _db.GetTurnos();
            ViewBag.Año = _db.GetAño();
            ViewBag.Periodo = _db.GetPeriodo();
            ViewBag.Usuario = _db.GetUsuarios();
        }

        // GET: Administracion
        public IActionResult Index()
        {
            var listaAdmi = _db.GetADMI();
            ViewBag.Areas = _db.GetAreas();
            return View(listaAdmi);
        }

        // GET: Administracion/Details/5
        public IActionResult Details(int? id)
        {
            if (id == null) return RedirectToAction("Index");

            var listaAdmi = _db.GetADMI();
            var cpa = listaAdmi.FirstOrDefault(x => x.IdCPA == id);

            if (cpa == null) return RedirectToAction("Index");

            var usuarios = _db.GetUsuarios();
            ViewBag.Password = usuarios.FirstOrDefault(x => x.Username == cpa.IdUsuario)?.Contraseña ?? "";

            return View(cpa);
        }

        // GET: Administracion/Edit/5
        public IActionResult Edit(int? id)
        {
            if (id == null) return RedirectToAction("Index");

            var cpa = _db.GetCPA().FirstOrDefault(x => x.IdCPA == id);
            if (cpa == null) return RedirectToAction("Index");

            CargarCatalogos();
            return View(cpa);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(CPA cpa)
        {
            if (ModelState.IsValid)
            {
                _db.SetCPA2(cpa, 2);
                TempData["EditSuccess"] = "La carta de presentación ha sido editada.";
                return RedirectToAction("Index");
            }
            CargarCatalogos();
            return View(cpa);
        }

        // GET: Administracion/Delete/5
        public IActionResult Delete(int? id)
        {
            if (id == null) return RedirectToAction("Index");

            var cpa = _db.GetCPA().FirstOrDefault(x => x.IdCPA == id);
            if (cpa == null) return RedirectToAction("Index");

            return View(cpa);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Delete(int id)
        {
            var cpa = new CPA { IdCPA = id };
            _db.SetCPA2(cpa, 3);
            TempData["DeleteSuccess"] = "La carta de presentación ha sido eliminada.";
            return RedirectToAction("Index");
        }

        // --- SECCIÓN DE PDF (ROTATIVA ASPNETCORE) ---

        public IActionResult PrintPartialViewToPdf(int id)
        {
            var cpadetails = _db.GetADMI().FirstOrDefault(e => e.IdCPA == id);

            if (cpadetails == null) return NotFound();

            // Esta es la sintaxis correcta para .NET 10
            return new Rotativa.AspNetCore.ViewAsPdf("PrintVE", cpadetails)
            {
                PageSize = Rotativa.AspNetCore.Options.Size.Letter,
                PageMargins = new Rotativa.AspNetCore.Options.Margins(0, 0, 0, 0),
                CustomSwitches = "--disable-smart-shrinking" // Opcional: ayuda a que el diseño no se mueva
            };
        }

        // Se simplificaron los otros Print porque apuntaban a la misma vista VE
        public IActionResult PrintPartialViewToPdf2(int id) => PrintPartialViewToPdf(id);
        public IActionResult PrintPartialViewToPdf3(int id) => PrintPartialViewToPdf(id);
        public IActionResult PrintPartialViewToPdf4(int id) => PrintPartialViewToPdf(id);

        // --- SECCIÓN ALUMNOS ---

        public IActionResult IndexAlumno()
        {
            // Nota: El Session["Usuario"] antiguo ahora se maneja vía HttpContext.Session
            int? idUsuarioSession = HttpContext.Session.GetInt32("IdUsuario");

            if (idUsuarioSession == null) return RedirectToAction("Index", "Login");

            var alumnos = _db.GetAvanceAlumno(idUsuarioSession.Value);
            foreach (var a in alumnos)
            {
                a.Etapa = _db.GetEtapa(a.IdIndex);
            }

            return View(alumnos);
        }

        [HttpPost]
        public IActionResult IndexAlumno(int IdIndex, int Etapa)
        {
            _db.SetAsesorAlumnoEtapa(IdIndex, Etapa);
            return RedirectToAction("IndexAlumno");
        }
    }
}