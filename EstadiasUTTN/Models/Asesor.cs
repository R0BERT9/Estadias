using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace EstadiasUTTN.Models
{
    public class Asesor
    {
        [Key]
        //[DisplayName("#")]
        public int IdAsesor { get; set; }

        [Required]
        [DisplayName("Nombre o Nombres del Asesor")]
        public string Nombre { get; set; }

        [Required]
        [DisplayName("Apellido Paterno")]
        public string Paterno { get; set; }

        [Required]
        [DisplayName("Apellido Materno")]
        public string Materno { get; set; }

        [Required]
        [DisplayName("Teléfono Celular")]
        [StringLength(10, MinimumLength = 10)]
        [Phone(ErrorMessage = "Numero de Telefono Invalido")]
        public string Telefono { get; set; }

        [Required]
        [DisplayName("Correo Electrónico")]
        [DataType(DataType.EmailAddress, ErrorMessage = "Correo Electronico invalido")]
        public string CorreoElectronico { get; set; }



        [Required]
        [DisplayName("Nombre de Usuario")]
        public string Username { get; set; }

        [Required]
        [DisplayName("Contraseña")]

        public string Password1 { get; set; }

        [DisplayName("Selecciona tu Área")]
        public int IdArea { get; set; }

        [ForeignKey("Area")]
        public Carrera Carrera { get; set; }

        public CPA CPA { get; set; }

        public string MicrosoftIdentifier { get; set; }
    }
}