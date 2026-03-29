using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace EstadiasUTTN.Models
{
    public class Area
    {
        [Key]
        [Required]
        [DisplayName("ID")]
        public int IdArea { get; set; }

        [Required]
        [DisplayName("Area")]
        public string nombre { get; set; }

        [Required][DisplayName("Técnico o Ingeneria")]
        public string Descripcion { get; set; }

        [Required][DisplayName("Area")]
        public string Descripcion2 { get; set; }

        [Required]
        [DisplayName("Nombre del Director de la Carrera")]
        public string Director { get; set; }
        [Required]
        [DisplayName("Ocupación")]
        public string DirectorCarrera { get; set; }

        public string Carrera { get; set; }
    }
}