using EstadiasUTTN.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EstadiasUTTN.Controllers
{
    public class VinculacionController : Controller
    {
        List<Vinculacion> listVinculacion = new List<Vinculacion>();
        List<VincSegAdmin> vincSegAdmins = new List<VincSegAdmin>();
        DBConnection db = new DBConnection();
        List<Grupo> grupos;
        List<Carrera> carreras;
        List<Area> areas;
        List<Turno> turnos;
        List<Grado> grados;
        public VinculacionController()
        {
            listVinculacion = db.GetVinculacion();
            vincSegAdmins = db.GetVincSegAdmins();
            grupos = db.GetGrupos();
            carreras = db.GetCarrera();
            areas = db.GetAreas();
            turnos = db.GetTurnos();
            grados = db.GetGrados();
        }
        // GET: Vinculacion
        //public ActionResult Index()
        //{
        //    return View(listVinculacion);
        //}

        //public ActionResult SeguimientoAdministrativo()
        //{
        //    return View(vincSegAdmins);
        //}

        // GET: Vinculacion/Details/5
        public ActionResult Details(int id)
        {
            Vinculacion vinc = listVinculacion.FirstOrDefault(x => x.IdUsuario == id);
            return View(vinc);
        }

        public ActionResult FiltroIndex()
        {
            ViewBag.Grupos = grupos;
            ViewBag.Carreras = carreras;
            ViewBag.Areas = areas;
            ViewBag.Turnos = turnos;
            ViewBag.Grados = grados;
            return View(listVinculacion);
        }
        //public ActionResult FiltroSeguimientoAdmin()
        //{
        //    ViewBag.Grupos = grupos;
        //    ViewBag.Carreras = carreras;
        //    ViewBag.Areas = areas;
        //    ViewBag.Turnos = turnos;
        //    ViewBag.Grados = grados;
        //    return View();
        //}

        [HttpPost]
        public ActionResult FiltroIndex(int? idCarrera = 0, int? idArea = 0, int? idTurno = 0, int? idGrado = 0, int? idGrupo = 0)
        {
            List<Vinculacion> vinculacions;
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
            ViewBag.Grupos = grupos;
            ViewBag.Carreras = carreras;
            ViewBag.Areas = areas;
            ViewBag.Turnos = turnos;
            ViewBag.Grados = grados;
            return View(vinculacions);
        }

        //[HttpPost]
        //public ActionResult FiltroSeguimientoAdmin(int? idCarrera = 0, int? idArea = 0, int? idTurno = 0, int? idGrado = 0, int? idGrupo = 0)
        //{
        //    List<VincSegAdmin> vincSegAdmins;
        //    if (idCarrera != 0)
        //    {
        //        if (idTurno != 0)
        //        {
        //            if (idGrado != 0)
        //            {
        //                if (idGrupo != 0)
        //                {
        //                    vincSegAdmins = db.GetVincSegAdmins(12, idCarrera, idArea, idTurno, idGrado, idGrupo);
        //                }
        //                else
        //                {
        //                    vincSegAdmins = db.GetVincSegAdmins(11, idCarrera, idArea, idTurno, idGrado, idGrupo);
        //                }
        //            }
        //            else
        //            {
        //                vincSegAdmins = db.GetVincSegAdmins(9, idCarrera, idArea, idTurno, idGrado, idGrupo);
        //            }
        //        }
        //        else
        //        {
        //            if (idGrado != 0)
        //            {
        //                if (idGrupo != 0)
        //                {
        //                    vincSegAdmins = db.GetVincSegAdmins(5, idCarrera, idArea, idTurno, idGrado, idGrupo);
        //                }
        //                else
        //                {
        //                    vincSegAdmins = db.GetVincSegAdmins(4, idCarrera, idArea, idTurno, idGrado, idGrupo);
        //                }
        //            }
        //            else
        //            {
        //                vincSegAdmins = db.GetVincSegAdmins(2, idCarrera, idArea, idTurno, idGrado, idGrupo);
        //            }
        //        }
        //    }
        //    else if (idArea != 0)
        //    {
        //        if (idTurno != 0)
        //        {
        //            if (idGrado != 0)
        //            {
        //                if (idGrupo != 0)
        //                {
        //                    vincSegAdmins = db.GetVincSegAdmins(14, idCarrera, idArea, idTurno, idGrado, idGrupo);
        //                }
        //                else
        //                {
        //                    vincSegAdmins = db.GetVincSegAdmins(13, idCarrera, idArea, idTurno, idGrado, idGrupo);
        //                }
        //            }
        //            else
        //            {
        //                vincSegAdmins = db.GetVincSegAdmins(10, idCarrera, idArea, idTurno, idGrado, idGrupo);
        //            }
        //        }
        //        else
        //        {
        //            if (idGrado != 0)
        //            {
        //                if (idGrupo != 0)
        //                {
        //                    vincSegAdmins = db.GetVincSegAdmins(7, idCarrera, idArea, idTurno, idGrado, idGrupo);
        //                }
        //                else
        //                {
        //                    vincSegAdmins = db.GetVincSegAdmins(6, idCarrera, idArea, idTurno, idGrado, idGrupo);
        //                }
        //            }
        //            else
        //            {
        //                vincSegAdmins = db.GetVincSegAdmins(3, idCarrera, idArea, idTurno, idGrado, idGrupo);
        //            }
        //        }
        //    }
        //    else if (idTurno != 0)
        //    {
        //        vincSegAdmins = db.GetVincSegAdmins(8, idCarrera, idArea, idTurno, idGrado, idGrupo);
        //    }
        //    else
        //    {
        //        vincSegAdmins = db.GetVincSegAdmins(1);
        //    }
        //    ViewBag.Grupos = grupos;
        //    ViewBag.Carreras = carreras;
        //    ViewBag.Areas = areas;
        //    ViewBag.Turnos = turnos;
        //    ViewBag.Grados = grados;
        //    return View(vincSegAdmins);
        //}

    }
}
