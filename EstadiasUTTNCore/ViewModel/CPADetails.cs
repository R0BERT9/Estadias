using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace EstadiasUTTNCore.ViewModel
{
    public class CPADetails
    {
        [DisplayName("#")]
        public int IdCPA { get; set; }
        public string Nombre { get; set; }

        [DisplayName("Area")]
        public string area { get; set; }

        [DisplayName("Grado")]
        public string grado { get; set; }

        [DisplayName("Grupo")]
        public string grupo { get; set; }

        [DisplayName("Turno")]
        public string turno { get; set; }
    }
}