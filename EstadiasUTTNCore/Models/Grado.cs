using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace EstadiasUTTNCore.Models
{
    public class Grado
    {
        [Key]
        [Required]
        [DisplayName("ID")]
        public int IdGrado { get; set; }

        [Required]
        [DisplayName("Grado")]
        public string grado { get; set; }
    }
}