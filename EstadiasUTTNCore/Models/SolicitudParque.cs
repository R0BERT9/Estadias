using System;
using System.ComponentModel.DataAnnotations;

namespace EstadiasUTTNCore.Models
{
    public class SolicitudParque
    {
        public int IdSolicitudParque { get; set; }
        
        [Required]
        public int IdSolicitud { get; set; }
        
        [Required]
        public int IdParque { get; set; }
        
        public int Prioridad { get; set; }
        public DateTime FechaCreacion { get; set; }
        
        // Propiedades de navegación
        public string NombreParque { get; set; }
        public string UbicacionParque { get; set; }
    }
}
