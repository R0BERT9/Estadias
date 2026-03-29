using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace EstadiasUTTNCore.ViewModel
{
    public class Administracion
    {
        [DisplayName("#")]
        public int IdCPA { get; set; }
        public string Nombre { get; set; }

        [DisplayName("Carrera")]
        public string area { get; set; }

        [DisplayName("Nombre de la empresa ó razón social")]
        public string NombreEmpresa { get; set; }

        [DisplayName("A quien va dirigido")]
        public string NombreEmpresario { get; set; }

        [DisplayName("Puesto a quien va dirigido")]
        public string PuestoEmpresario { get; set; }

        [DisplayName("Grado")]
        public string grado { get; set; }

        [DisplayName("Grupo")]
        public string grupo { get; set; }

        [DisplayName("Turno")]
        public string turno { get; set; }


        [DisplayName("Periodo")]
        public string periodo { get; set; }

        [DisplayName("Año")]
        public string año { get; set; }


        [DisplayName("Matricula")]
        public string IdUsuario { get; set; }

        [DisplayName("Celular")]
        public string Celular { get; set; }

        [DisplayName("Telefono")]
        public string Telefono { get; set; }

        [DisplayName("Seguro Facultativo")]
        public string NSS { get; set; }

        [DisplayName("CURP")]
        public string CURP { get; set; }

        [DisplayName("Correo Electronico")]
        public string CorreoElectronico { get; set; }

        [DisplayName("Area")]
        public string descripcion { get; set; }

        [DisplayName("Area2")]
        public string descripcion2 { get; set; }

        [DisplayName("Director")]
        public string DirectorNombre { get; set; }

        [DisplayName("Director")]
        public string DirectorCarrera { get; set; }
    }
}