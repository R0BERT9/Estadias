using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;

namespace EstadiasUTTN.Models
{
    public class SeguimientoAdministrativo
    {
        [DisplayName("Grado")]
        public string Grado { get; set; }
        [DisplayName("Grupo")]
        public string Grupo { get; set; }
        [DisplayName("Turno")]
        public string Turno { get; set; }
        [DisplayName("Carrera")]
        public string Nombre { get; set; }
        [DisplayName("Matricula")]
        public string Username { get; set; }
        [DisplayName("Apellido Paterno")]
        public string Paterno { get; set; }
        [DisplayName("Apellido Materno")]
        public string Materno { get; set; }
        [DisplayName("Nombre")]
        public string NombreAlumno { get; set; }
        public int Id_SegimientoAdmin { get; set; }
        public string Matricula { get; set; }

        [DisplayName("Curriculum Vitae")]
        public bool cv { get; set; }
        public DateTime cv_fecha { get; set; }
        public string cv_estado { get; set; } // NUEVO

        [DisplayName("Constancia de Seguro Facultativo")]
        public bool sf { get; set; }
        public DateTime sf_fecha { get; set; }
        public string sf_estado { get; set; } // NUEVO

        [DisplayName("Carta de Presentación")]
        public bool cpa { get; set; }
        public DateTime cpa_fecha { get; set; }
        public string cpa_estado { get; set; } // NUEVO

        [DisplayName("Carta de Aceptación")]
        public bool caa { get; set; }
        public DateTime caa_fecha { get; set; }
        public string caa_estado { get; set; } // NUEVO

        [DisplayName("F-PSE-DICA-19 RÚBRICA DE EVALUACIÓN")]
        public bool re { get; set; }
        public DateTime re_fecha { get; set; }
        public string re_estado { get; set; } // NUEVO

        [DisplayName("F-PSE-DICA-17 ESTADÍAS EN EL SECTOR PRODUCTIVO")]
        public bool dic { get; set; }
        public DateTime dic_fecha { get; set; }
        public string dic_estado { get; set; } // NUEVO

        [DisplayName("F-PSE-DICA-18 PROTESTA de LEY")]
        public bool prot { get; set; }
        public DateTime prot_fecha { get; set; }
        public string prot_estado { get; set; } // NUEVO

        [DisplayName("Reporte de Proyecto")]
        public bool rp { get; set; }
        public DateTime rp_fecha { get; set; }
        public string rp_estado { get; set; } // NUEVO

        [DisplayName("Carta de Terminación")]
        public bool cta { get; set; }
        public DateTime cta_fecha { get; set; }
        public string cta_estado { get; set; } // NUEVO

        public string Año { get; set; }
        public string Periodo { get; set; }
        public int IdArea { get; set; }
        public string Area { get; set; }
        public string cv_nombreArchivo { get; set; }
        public string sf_nombreArchivo { get; set; }
        public string cpa_nombreArchivo { get; set; }
        public string caa_nombreArchivo { get; set; }
        public string re_nombreArchivo { get; set; }
        public string dic_nombreArchivo { get; set; }
        public string prot_nombreArchivo { get; set; }
        public string rp_nombreArchivo { get; set; }
        public string cta_nombreArchivo { get; set; }

        [DisplayName("Curriculum Vitae Inglés")]
        public bool cvIG { get; set; }
        public string cvIG_ESTADO { get; set; }
        public string cvIG_nombreArchivo { get; set; }
        public DateTime cvIG_fecha { get; set; }
    }

}


/*
 Grado
    Grupo
    Turno
    Nombre
    Username
    Paterno
    Materno
    NombreAlumno
    Id_SeguimientoAdmin
    Matricula
    cv
    cv_fecha
    sf
    sf_fecha
    cpa
    cpa_fecha
    caa
    caa_fecha
    re
    re_fecha
    dic
    dic_fecha
    prot
    prot_fecha
    rp
    rp_fecha
    cta
    cta_fecha
    Año
    Periodo
    IdArea
    Area
 */