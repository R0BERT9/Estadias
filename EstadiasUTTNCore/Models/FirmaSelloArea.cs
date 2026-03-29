using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace EstadiasUTTNCore.Models
{
    public class FirmaSelloArea
    {
        [Key]
        public int IdFirmaSello { get; set; }   // ya no necesita [Required]

        [Required]
        [DisplayName("Área")]
        public int IdArea { get; set; }

        [DisplayName("Ruta de la firma")]
        [StringLength(255)]
        public string RutaFirma { get; set; }

        [DisplayName("Ruta del sello")]
        [StringLength(255)]
        public string RutaSello { get; set; }

        // Coordenadas y tamaño de la firma
        [DisplayName("Firma - Top")]
        public double FirmaTop { get; set; }

        [DisplayName("Firma - Left")]
        public double FirmaLeft { get; set; }

        [DisplayName("Firma - Altura")]
        public double FirmaHeight { get; set; }

        // Coordenadas y tamaño del sello
        [DisplayName("Sello - Top")]
        public double SelloTop { get; set; }

        [DisplayName("Sello - Left")]
        public double SelloLeft { get; set; }

        [DisplayName("Sello - Altura")]
        public double SelloHeight { get; set; }

        // Auditoría
        [DisplayName("Activo")]
        public bool Activo { get; set; }

        // ⚠️ Quitamos [Required] aquí
        [DisplayName("Última modificación")]
        public DateTime UltimaModificacion { get; set; }

        [DisplayName("Usuario que modificó")]
        [StringLength(50)]
        public string UsuarioModifico { get; set; }
    }

}
