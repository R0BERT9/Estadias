using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace EstadiasUTTN.Models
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