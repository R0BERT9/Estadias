using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Web;

namespace EstadiasUTTNCore.Models
{
    public class VincSegAdmin
    {
        [DisplayName("Grado")]
        public string Grado { get; set; }
        [DisplayName("Grupo")]
        public string Grupo { get; set; }
        [DisplayName("Turno")]
        public string Turno { get; set; }
        [DisplayName("Area")]
        public string Area { get; set; }
        [DisplayName("Matricula")]
        public string Username { get; set; }
        [DisplayName("Apellido Paterno")]
        public string Paterno { get; set; }
        [DisplayName("Apellido Materno")]
        public string Materno { get; set; }
        [DisplayName("Nombre")]
        public string Nombre { get; set; }
        public int Id_SegimientoAdmin { get; set; }
        [DisplayName("Matrícula")]
        public string Matricula { get; set; }
        [DisplayName("Curriculum Vitae")]
        public bool cv { get; set; }
        public DateTime cv_fecha { get; set; }
        [DisplayName("Curriculum Vitae Ingles")]
        public bool cvIG { get; set; }
        public DateTime cvIG_fecha { get; set; }

        [DisplayName("Seguro Facultativo")]
        public bool sf { get; set; }
        public DateTime sf_fecha { get; set; }
        [DisplayName("Carta de Presentación")]
        public bool cpa { get; set; }
        public DateTime cpa_fecha { get; set; }
        [DisplayName("Carta de Aceptación")]
        public bool caa { get; set; }
        public DateTime caa_fecha { get; set; }
        [DisplayName("F-PSE-DICA-19 RÚBRICA DE EVALUACIÓN")]
        public bool re { get; set; }
        public DateTime re_fecha { get; set; }
        [DisplayName("F-PSE-DICA-17 DICTAMEN")]
        public bool dic { get; set; }
        public DateTime dic_fecha { get; set; }
        [DisplayName("F-PSE-DICA-18 PROTESTA de LEY")]
        public bool prot { get; set; }
        public DateTime prot_fecha { get; set; }
        [DisplayName("Reporte de Proyecto")]
        public bool rp { get; set; }
        public DateTime rp_fecha { get; set; }
        [DisplayName("Carta de Terminación")]
        public bool cta { get; set; }
        public DateTime cta_fecha { get; set; }
        public string Año { get; set; }
        public string Periodo { get; set; }
        public int IdCarrera { get; set; }
        public string Carrera { get; set; }
        public int IdArea { get; set; }
        public int IdTurno { get; set; }
        public int IdGrado { get; set; }
        public int IdGrupo { get; set; }
    }
}