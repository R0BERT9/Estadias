using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace EstadiasUTTNCore.Models
{
    public class Grupo
    {
        [Key]
        [DisplayName("ID")]
        public int IdGrupo { get; set; }

        [Required]
        [DisplayName("Grupo")]
        public string grupo { get; set; }
    }
}