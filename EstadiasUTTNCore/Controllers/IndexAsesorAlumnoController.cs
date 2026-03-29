using EstadiasUTTNCore.Models;
using EstadiasUTTNCore.ViewModel;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Http;
using System.Collections.Generic;
using System.Linq;

namespace EstadiasUTTNCore.Controllers
{
    // [CustomAuthorize(Users = "3")] // Migrar a políticas de seguridad posteriormente
    public class IndexAsesorAlumnoController : BaseController
    {
        // Inyectamos la conexión a través del BaseController
        public IndexAsesorAlumnoController(DBConnection db) : base(db)
        {
        }

        // GET: IndexAsesorAlumno
        public IActionResult Index()
        {
            // Obtenemos datos de la sesión moderna
            string matricula = HttpContext.Session.GetString("Mat");
            int? idArea = HttpContext.Session.GetInt32("Area");
            int? idPerfil = HttpContext.Session.GetInt32("IdPerfil");

            if (string.IsNullOrEmpty(matricula)) return RedirectToAction("Index", "Login");

            // Cargamos la lista de alumnos asignados al asesor en tiempo real
            var alumnos = _db.GetCPAAsesor(idArea ?? 0, matricula, matricula, idPerfil ?? 3);

            foreach (var a in alumnos)
            {
                a.Etapa = _db.GetEtapa(a.IdIndex);
            }

            return View(alumnos);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Index(int IdIndex, int Etapa)
        {
            _db.SetAsesorAlumnoEtapa(IdIndex, Etapa);

            // Refrescamos la lista después de actualizar la etapa
            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult EliminarEtapa(int IdIndex, int Etapa)
        {
            // Llamar al procedimiento almacenado para eliminar la etapa
            _db.EliminarEtapa(IdIndex, Etapa);

            return RedirectToAction(nameof(Index));
        }

        public IActionResult Details(int? id)
        {
            if (id == null) return RedirectToAction(nameof(Index));

            // Buscamos los detalles directamente de la base de datos para asegurar datos frescos
            var detallesLista = _db.GetDetallesAsesor();
            var detalles = detallesLista.FirstOrDefault(x => x.Id == id);

            if (detalles != null) return View(detalles);

            return RedirectToAction(nameof(Index));
        }
    }
}