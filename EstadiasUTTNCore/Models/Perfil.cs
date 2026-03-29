using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace EstadiasUTTNCore.Models
{
    public class Perfil
    {
        [Key]
        [Required]
        [DisplayName("ID")]
        public int IdPerfil { get; set; }

        [Required]
        [DisplayName("Perfil")]
        public string perfil { get; set; }

        [Required]
        [DisplayName("Descripcion")]
        public string Descripcion { get; set; }
    }
}