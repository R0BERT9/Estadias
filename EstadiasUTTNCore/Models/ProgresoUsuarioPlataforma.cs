using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace EstadiasUTTNCore.Models
{
    public class ProgresoUsuarioPlataforma
    {
        public int IdCPA { get; set; }
        public int IdAvance { get; set; }
        public int IdSeguimiento { get; set; }
        public int IdUsuario { get; set; }
        public string Username { get; set; }
        public int IdArea { get; set; }
    }
}