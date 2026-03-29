using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace EstadiasUTTNCore.Models
{
    public class Periodos
    {
        [Key]
         public int IdPeriodo { get; set; }

         [Required]
         [DisplayName("Periodo Escolar")]
         public string Periodo { get; set; }
}
}