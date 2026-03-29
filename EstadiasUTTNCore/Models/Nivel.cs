using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace EstadiasUTTNCore.Models
{
    public class Nivel
    {
        [Key]
        public int IdNivel { get; set; }

        [StringLength(50)]
        public string NombreNivel { get; set; }
    }
}