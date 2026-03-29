using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace EstadiasUTTNCore.Models
{
    public class Estado
    {
        [Key]
        public int IdEstado { get; set; }
        [StringLength(50)]
        public string NombreEstado { get; set; }
    }
}