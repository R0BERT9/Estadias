using EstadiasUTTNCore.Models;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace EstadiasUTTNCore.ViewModel
{
    public class IndexAlumno
    {
        public int IdIndex { get; set; }
        public string Nombre { get; set; }

        public string Grado { get; set; }

        public string Grupo { get; set; }

        public string Turno { get; set; }

        [DisplayName("Matricula")]
        public string IdUsuario { get; set; }

        public string NombreAsesor { get; set; }

        public string Paterno { get; set; }


        public string Materno { get; set; }

        [NotMapped]
        public Etapas Etapa { get; set; }




    }
}