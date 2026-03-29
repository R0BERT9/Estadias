using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
// ELIMINADO: using System.Web; (No existe en .NET 10)

namespace EstadiasUTTNCore.Models
{
    public class Carrera
    {
        [Key]
        public int IdArea { get; set; }

        [Required]
        [DisplayName("Area")]
        public string Area { get; set; }
    }
}