using EstadiasUTTN.Models;
using EstadiasUTTN.ViewModel;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace EstadiasUTTN.Controllers
{
    [CustomAuthorize(Users = "1")]
    public class AvancesController : Controller
    {
        static List<IndexValidacion> ListaAlumnos = new List<IndexValidacion>();
        //static List<Avances> ListaAlumnos = new List<Avances>();
        static List<CPA> ListaCPAS = new List<CPA>();
        static List<Grado> ListaGrados = new List<Grado>();
        static List<Grupo> ListaGrupos = new List<Grupo>();
        static List<Area> ListaAreas = new List<Area>();

        DBConnection db = new DBConnection();

        public AvancesController()
        {
            ListaCPAS = db.GetCPA();
            ListaAlumnos = db.GetIndexValidacion();
            ListaGrados = db.GetGrados();
            ListaGrupos = db.GetGrupos();
            ListaAreas = db.GetAreas();
        }
    }
}
