using EstadiasUTTN.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EstadiasUTTN.Controllers
{
    [CustomAuthorize(Users = "1")]
    public class PerfilController : Controller
    {
        DBConnection db = new DBConnection();
        static List<Perfil> ListaPerfiles = new List<Perfil>();

        public PerfilController()
        {
            ListaPerfiles = db.GetPerfiles();
        }

        // GET: Perfil
        public ActionResult Index()
        {
            return View(ListaPerfiles);
        }

        // GET: Perfil/Details/5
        public ActionResult Details(int id)
        {
            var perfil = ListaPerfiles.FirstOrDefault(p => p.IdPerfil == id);

            if (perfil == null)
                return RedirectToAction("Index");

            return View(perfil);
        }


        // GET: Perfil/Create
        public ActionResult Create()
        {
            return View();
        }

        // POST: Perfil/Create
        [HttpPost]
        public ActionResult Create(Perfil perfil)
        {
            if (ModelState.IsValid)
            {
                db.SetPerfil(perfil);
                return RedirectToAction("Index");

            }
            return View(perfil);
        }

        // GET: Perfil/Edit/5
        public ActionResult Edit(int id)
        {
            return View();
        }

        // POST: Perfil/Edit/5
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

        // GET: Perfil/Delete/5
        public ActionResult Delete(int id)
        {
            return View();
        }

        // POST: Perfil/Delete/5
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