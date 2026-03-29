using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace EstadiasUTTNCore.Models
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