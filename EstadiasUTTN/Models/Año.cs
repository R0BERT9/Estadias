using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace EstadiasUTTN.Models
{
    public class Años
    {
        [Key]
        public int IdAño { get; set; }

        [Required]
        [DisplayName("Año")]
        public string Año { get; set; }
    }
}