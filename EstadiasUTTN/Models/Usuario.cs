using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace EstadiasUTTN.Models
{
    public class Usuario
    {
        [Key]
        [Required]
        [DisplayName("ID")]
        public int IdUsuario { get; set; }

        [DisplayName("Perfil")]
        public int IdPerfil { get; set; }
        [ForeignKey("IdPerfil")]
        public Perfil Perfil { get; set; }

        [Required]
        [DisplayName("Nombre")]
        public string Nombre { get; set; }

        [Required]
        [DisplayName("Apellido paterno")]
        public string Paterno { get; set; }

        [Required]
        [DisplayName("Apellido materno")]
        public string Materno { get; set; }

        [Required]
        [DisplayName("Matrícula")]
        public string Username { get; set; }

        [DisplayName("Contraseña")]
        [DataType(DataType.Password)]
        public string Contraseña { get; set; }

        [NotMapped]
        [DisplayName("Contraseña")]
        public string Contrasena
        {
            get => Contraseña;
            set => Contraseña = value;
        }

        [NotMapped]
        [DisplayName("Confirmar Contraseña")]
        [DataType(DataType.Password)]
        [Compare("Contraseña", ErrorMessage = "Las contraseñas no coinciden, favor de volver a intentar.")]
        public string confContraseña { get; set; }

        [Required]
        [DisplayName("Correo institucional")]
        public string CorreoElectronico { get; set; }

        [Required]
        [DisplayName("Area")]
        public int IdArea { get; set; }

        [ScaffoldColumn(false)]
        [DefaultValue(true)]
        public bool Estado { get; set; }

        [ScaffoldColumn(false)]
        public string MicrosoftIdentifier { get; set; }

        [ForeignKey("IdArea")]
        public Carrera Carrera { get; set; }
    }
}