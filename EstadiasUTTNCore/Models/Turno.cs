using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace EstadiasUTTNCore.Models
{
    public class Turno
    {
        [Key]
        [Required]
        [DisplayName("ID")]
        public int IdTurno { get; set; }

        [Required]
        [DisplayName("Turno")]
        public string turno { get; set; }
    }
}