using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace EstadiasUTTN.Models
{
    public class Seguimiento
    {
        [Key]
        [DisplayName("#")]
        public int IdSeguimiento { get; set; }

        [Required]
        [DisplayName("Nombre del alumno")]
        public string Nombre { get; set; }

        [Required]
        [DisplayName("Asesor Academico")]
        public int IdAsesor { get; set; }
        [ForeignKey("IdAsesor")]
        public Asesor Asesor { get; set; }


        [Required]
        [DisplayName("Matrícula")]
        public string IdUsuario { get; set; }
        [ForeignKey("IdAsesor")]
        public Usuario Usuario { get; set; }


        [Required]
        [DisplayName("Correo Electrónico")]
        [DataType(DataType.EmailAddress)]
        public string CorreoElectronicoAsesor { get; set; }

        [Required]
        [DisplayName("Teléfono Celular")]
        [StringLength(10, MinimumLength = 10)]
        [Phone(ErrorMessage = "Numero de Telefono Invalido")]
        public string TelefonoAsesor { get; set; }

        [Required]
        [DisplayName("Fecha Registro")]
        [DataType(DataType.DateTime)]
        [DisplayFormat(DataFormatString = "{0:yyyy-MM-dd}", ApplyFormatInEditMode = true)]
        public DateTime FechaRegistro { get; set; }

        [Required]
        [DisplayName("Nombre Completo")]
        public string AsesorEmpresarial { get; set; }

        [Required]
        [DataType(DataType.EmailAddress, ErrorMessage = "Correo Electronico Inválido")]
        [DisplayName("Correo Electrónico")]
        public string CorreoElectronicoEmpresario { get; set; }

        [Required]
        [DisplayName("Teléfono Celular")]
        [StringLength(10, MinimumLength = 10)]
        [Phone(ErrorMessage = "Numero de Telefono Invalido")]
        public string TelefonoEmpresario { get; set; }

        [Required]
        [DisplayName("Nombre del proyecto")]
        [DataType(DataType.MultilineText)]

        public string Proyecto { get; set; }

        [Required]
        [DisplayName("Objetivo")]
        [DataType(DataType.MultilineText)]
        public string Objetivo { get; set; }

        [Required]
        [DisplayName("Descripción")]
        [DataType(DataType.MultilineText)]
        public string Descripcion { get; set; }


    }
}