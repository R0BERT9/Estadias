using System;
using System.ComponentModel.DataAnnotations;

namespace EstadiasUTTN.Models
{
    public class ParqueIndustrial
    {
        public int IdParque { get; set; }
        
        [Required]
        [StringLength(200)]
        public string NombreParque { get; set; }
        
        [StringLength(300)]
        public string Direccion { get; set; }
        
        [StringLength(100)]
        public string Colonia { get; set; }
        
        [Required]
        [StringLength(100)]
        public string Ciudad { get; set; }
        
        public bool Activo { get; set; }
        public DateTime FechaCreacion { get; set; }
        
        // Propiedades calculadas para mostrar
        public string UbicacionCompleta => !string.IsNullOrEmpty(Colonia) ? $"{Colonia}, {Ciudad}" : Ciudad;
        public string ParqueConUbicacion => $"{NombreParque} - {UbicacionCompleta}";
    }
}
