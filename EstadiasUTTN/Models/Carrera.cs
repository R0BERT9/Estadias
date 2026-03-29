using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace EstadiasUTTN.Models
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