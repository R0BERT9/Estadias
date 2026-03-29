using EstadiasUTTNCore.Models;
using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections.Generic;
using System.Linq;

namespace EstadiasUTTNCore.Controllers
{
    public class VinculacionController : Controller
    {
        private readonly DBConnection db;

        // Migración: Inyección de dependencias
        public VinculacionController(DBConnection _db)
        {
            db = _db;
        }

        // Helper para cargar todos los catálogos de filtros
        private void CargarCatalogosFiltros()
        {
            ViewBag.Grupos = db.GetGrupos();
            ViewBag.Carreras = db.GetCarrera();
            ViewBag.Areas = db.GetAreas();
            ViewBag.Turnos = db.GetTurnos();
            ViewBag.Grados = db.GetGrados();
        }

        // GET: Vinculacion/Details/5
        public IActionResult Details(int id)
        {
            var listVinculacion = db.GetVinculacion();
            Vinculacion vinc = listVinculacion.FirstOrDefault(x => x.IdUsuario == id);

            if (vinc == null) return NotFound();
            return View(vinc);
        }

        // GET: Vinculacion/FiltroIndex
        public IActionResult FiltroIndex()
        {
            CargarCatalogosFiltros();
            var listVinculacion = db.GetVinculacion();
            return View(listVinculacion);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult FiltroIndex(int? idCarrera = 0, int? idArea = 0, int? idTurno = 0, int? idGrado = 0, int? idGrupo = 0)
        {
            List<Vinculacion> vinculacions;

            // Mantenemos tu lógica original de filtrado por niveles (IDs de operación)
            if (idCarrera != 0)
            {
                if (idTurno != 0)
                {
                    if (idGrado != 0)
                    {
                        if (idGrupo != 0)
                        {
                            vinculacions = db.GetVinculacion(12, idCarrera, idArea, idTurno, idGrado, idGrupo);
                        }
                        else
                        {
                            vinculacions = db.GetVinculacion(11, idCarrera, idArea, idTurno, idGrado, idGrupo);
                        }
                    }
                    else
                    {
                        vinculacions = db.GetVinculacion(9, idCarrera, idArea, idTurno, idGrado, idGrupo);
                    }
                }
                else
                {
                    if (idGrado != 0)
                    {
                        if (idGrupo != 0)
                        {
                            vinculacions = db.GetVinculacion(5, idCarrera, idArea, idTurno, idGrado, idGrupo);
                        }
                        else
                        {
                            vinculacions = db.GetVinculacion(4, idCarrera, idArea, idTurno, idGrado, idGrupo);
                        }
                    }
                    else
                    {
                        vinculacions = db.GetVinculacion(2, idCarrera, idArea, idTurno, idGrado, idGrupo);
                    }
                }
            }
            else if (idArea != 0)
            {
                if (idTurno != 0)
                {
                    if (idGrado != 0)
                    {
                        if (idGrupo != 0)
                        {
                            vinculacions = db.GetVinculacion(14, idCarrera, idArea, idTurno, idGrado, idGrupo);
                        }
                        else
                        {
                            vinculacions = db.GetVinculacion(13, idCarrera, idArea, idTurno, idGrado, idGrupo);
                        }
                    }
                    else
                    {
                        vinculacions = db.GetVinculacion(10, idCarrera, idArea, idTurno, idGrado, idGrupo);
                    }
                }
                else
                {
                    if (idGrado != 0)
                    {
                        if (idGrupo != 0)
                        {
                            vinculacions = db.GetVinculacion(7, idCarrera, idArea, idTurno, idGrado, idGrupo);
                        }
                        else
                        {
                            vinculacions = db.GetVinculacion(6, idCarrera, idArea, idTurno, idGrado, idGrupo);
                        }
                    }
                    else
                    {
                        vinculacions = db.GetVinculacion(3, idCarrera, idArea, idTurno, idGrado, idGrupo);
                    }
                }
            }
            else if (idTurno != 0)
            {
                vinculacions = db.GetVinculacion(8, idCarrera, idArea, idTurno, idGrado, idGrupo);
            }
            else
            {
                vinculacions = db.GetVinculacion(1);
            }

            CargarCatalogosFiltros();
            return View(vinculacions);
        }
    }
}