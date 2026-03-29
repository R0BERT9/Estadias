using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace EstadiasUTTN.Models
{
    public class CPA
    {
        [Key]
        [DisplayName("ID")]
        public int IdCPA { get; set; }

        [Required] [DisplayName("Nombre o nombres del alumno")]
        public string Nombre { get; set; }


        [DisplayName("Area")]
        public int IdArea { get; set; }
        [ForeignKey("IdArea")]
        public Area Area { get; set; }


        [Required] [DisplayName("Nombre de la empresa ó razón social")]
        public string NombreEmpresa { get; set; }

        [Required] [DisplayName("A quien va dirigido")]
        public string NombreEmpresario { get; set; }

        [Required] [DisplayName("Puesto de la persona a quien se dirige")]
        public string PuestoEmpresario { get; set; }


        [DisplayName("Grado")]
        public int IdGrado { get; set; }
        [ForeignKey("IdGrado")]
        public Grado Grado { get; set; }


        [DisplayName("Grupo")]
        public int IdGrupo { get; set; }
        [ForeignKey("IdGrupo")]
        public Grupo Grupo { get; set; }


        [DisplayName("Turno")]
        public int IdTurno { get; set; }
        [ForeignKey("IdTurno")]
        public Turno Turno { get; set; }


        [DisplayName("Periodo")]
        public int IdPeriodo { get; set; }
        [ForeignKey("IdPeriodo")]
        public Periodos Periodo { get; set; }


        [DisplayName("Año")]
        public int IdAño { get; set; }
        [ForeignKey("IdAño")]
        public Años Año { get; set; }


        [DisplayName("Matricula")]
        public string IdUsuario { get; set; }
        //[ForeignKey("IdUsuario")]
        //public Usuario Usuario { get; set; }

        [Required][DisplayName("Número de telefono celular")]
        [StringLength(10,MinimumLength = 10)]
        public string Celular { get; set; }

        [Required][DisplayName("Número de telefono de casa")]
        public string Telefono { get; set; }

        [Required][DisplayName("Numero de seguro facultativo")]
        [StringLength(11, MinimumLength = 11)]
        public string NSS { get; set; }

        [Required][DisplayName("CURP")]
        [StringLength(18, MinimumLength = 18)]
        public string CURP { get; set; }

        [Required][DisplayName("Correo institucional")]
        public string CorreoElectronico { get; set; }

        [NotMapped]
        public Avances Avance { get; set; }


        public Asesor Asesor { get; set; }
    }
}