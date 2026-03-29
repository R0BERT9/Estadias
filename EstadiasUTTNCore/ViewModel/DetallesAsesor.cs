using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace EstadiasUTTNCore.ViewModel
{
    public class DetallesAsesor
    {

        public int Id { get; set; }
        public string Nombre { get; set; }

        [DisplayName("Carrera")]
        public string Area { get; set; }

        public string Grado { get; set; }

        public string Grupo { get; set; }

        public string Turno { get; set; }

        [DisplayName("Matricula")]
        public string IdUsuario { get; set; }

        public string NombreAsesor { get; set; }

        public string Objetivo { get; set; }

        [DisplayName("Descripción")]
        public string Descripcion { get; set; }


        [DisplayName("Nombre del Proyecto")]
        public string Proyecto { get; set; }

    }
}