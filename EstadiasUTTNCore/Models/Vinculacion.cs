using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Web;

namespace EstadiasUTTNCore.Models
{
    public class Vinculacion
    {
        [DisplayName("Matrícula")]
        public string Username { get; set; }
        [DisplayName("Nombre")]
        public string Nombre { get; set; }
        [DisplayName("Apellido Paterno")]
        public string Paterno { get; set; }
        [DisplayName("Apellido Materno")]
        public string Materno { get; set; }
        [DisplayName("Carrera")]
        public string Carrera { get; set; }
        [DisplayName("Grado")]
        public string Grado { get; set; }
        [DisplayName("Grupo")]
        public string Grupo { get; set; }
        [DisplayName("Turno")]
        public string Turno { get; set; }
        [DisplayName("Período")]
        public string Periodo { get; set; }
        [DisplayName("Año")]
        public string Año { get; set; }
        [DisplayName("NSS")]
        public string NSS { get; set; }
        [DisplayName("CURP")]
        public string CURP { get; set; }
        [DisplayName("Celular")]
        public string Celular { get; set; }
        [DisplayName("Teléfono")]
        public string Telefono { get; set; }
        [DisplayName("Correo Electrónico")]
        public string CorreoElectronico { get; set; }
        [DisplayName("Empresa")]
        public string NombreEmpresa { get; set; }
        [DisplayName("Nombre Empresario")]
        public string NombreEmpresario { get; set; }
        [DisplayName("Puesto Empresario")]
        public string PuestoEmpresario { get; set; }
        [DisplayName("Id Carrera")]
        public int IdCarrera { get; set; }
        [DisplayName("Id Área")]
        public int IdArea { get; set; }
        [DisplayName("Id Turno")]
        public int IdTurno { get; set; }
        [DisplayName("Id Grado")]
        public int IdGrado { get; set; }
        [DisplayName("Id Grupo")]
        public int IdGrupo { get; set; }
        [DisplayName("Id Año")]
        public int IdAño { get; set; }
        [DisplayName("Id Período")]
        public int IdPeriodo { get; set; }
        [DisplayName("Id Usuario")]
        public int IdUsuario { get; set; }
        [NotMapped]
        [DisplayName("Nombre Completo")]
        public string NombreCompleto { get { return $"{Nombre} {Paterno} {Materno}"; } set { } }
    }
}