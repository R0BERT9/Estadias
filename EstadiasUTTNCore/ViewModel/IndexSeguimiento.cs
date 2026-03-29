using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace EstadiasUTTNCore.ViewModel
{
    public class IndexSeguimiento
    {

        public int Id { get; set; }

        [DisplayName("Nombre del Alumno")]
        public string Nombre { get; set; }

        [DisplayName("Matricula")]
        public string IdUsuario { get; set; }

        [DisplayName("Nombre del Asesor")]
        public string AsesorEmpresarial { get; set; }

        //public string FechaRegistro { get; set; }

        public string AsesorAcademico { get; set; }

        public string Paterno { get; set; }


        public string Materno { get; set; }

        [DisplayName("Fecha Registro")]
        public DateTime FechaRegistro { get; set; }

        public string Grado { get; set; }

        public string Grupo { get; set; }

        public string Foto { get; set; }

    }

}