using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace EstadiasUTTNCore.ViewModel
{
    public class IndexValidacion
    {
        public int Id { get; set; }
        public string Nombre { get; set; }
        public string Matricula { get; set; }

        public string Area { get; set; }

        public string Grado { get; set; }
        public string Grupo { get; set; }
        
        public string Turno { get; set; }

        public string Proyecto { get; set; }
    }
}