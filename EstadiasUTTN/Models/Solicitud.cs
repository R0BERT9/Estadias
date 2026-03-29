using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Security.Policy;
using System.Web;
//TEST
namespace EstadiasUTTN.Models
{
    public class Solicitud
    {

        //Atributos de la tabla base (Solicitud)
        [Key]
        public int IdSolicitud { get; set; }

        [Required]
        public int IdUsuario { get; set; }

        [ForeignKey("IdUsuario")]
        public Usuario Usuario { get; set; } // Relacion con tabla usuario

        [Required]
        public int? IdEstado { get; set; }

        [ForeignKey("IdEstado")]
        public Estado Estado { get; set; } // Relacion con Estado

        [Required]
        public int? IdNivel { get; set; }

        [ForeignKey("IdNivel")]
        public Nivel Nivel { get; set; } // Relacion con Nivel

        [Required]
        public int RequiereAyuda { get; set; }

        [StringLength(300)]
        public string Preferencias { get; set; }

        [Required]
        public DateTime Fecha { get; set; }

        [Required]
        public int IdPeriodo { get; set; }

        [ForeignKey("IdPeriodo")]
        public Periodos Periodos { get; set; } // Relacion con Periodos

        [Required]
        public int IdAño { get; set; }

        [ForeignKey("IdAño")]
        public Años Años { get; set; } // Relacion con Años

        public string CV_español_ruta { get; set; }

        public string CV_ingles_ruta { get; set; }

        [Required]
        public int? IdGrado { get; set; }

        [ForeignKey("IdGrado")]
        public Grado Grado { get; set; } //Relacion con Grado

        public int? IdGrupo { get; set; }

        [ForeignKey("IdGrupo")]
        public Grupo Grupo { get; set; } //Relacion con Grupo

        public int? IdCarrera { get; set; }

        public string Constancia_IMSS_ruta { get; set; }

        public string Observaciones { get; set; }

        //Atributos Extra devueltos por el SP (Valores de las tablas relacionadas)

        public string Nombre { get; set; }

        public string Paterno { get; set; }

        public string Materno { get; set; }

        public string Username { get; set; }

        public string CorreoElectronico { get; set; }

        public string NombreNivel { get; set; }

        public string NombreEstado { get; set; }

        public string NombreGrado { get; set; }

        public string Carrera { get; set; }

        public string Periodo { get; set; }

        public string NombreGrupo { get; set; }

        public int Año { get; set; }

        // Propiedades para los números de teléfono de Test_Tutorias
        public string Celular { get; set; }

        public string Telefono { get; set; }

        // Propiedades para Colonia y Ciudad de Test_Tutorias
        public string NombreColonia { get; set; }

        public string NombreCiudad { get; set; }

        // Propiedad para los parques industriales seleccionados
        public string ParquesSeleccionados { get; set; }

        // Propiedad para las notas de la licenciada
        public string Notas { get; set; }
        //Nuevas propiedades para el estado de los CV y seguro facultativo
        public bool? EstadoCVEspañol { get; set; }
        public bool? EstadoCVIngles { get; set; }
        public bool? EstadoSeguroFacultativo { get; set; }

    }

    // Clases para el reporte detallado
    public class ReporteDetallado
    {
        public List<CarreraReporte> DatosPorCarrera { get; set; }
        public TotalesGenerales TotalesGenerales { get; set; }
        public bool EsParaImprimir { get; set; } = false;
        public bool IncluirFecha { get; set; } = true;
        public DateTime FechaGeneracion { get; set; } = DateTime.Now;
    }

    public class CarreraReporte
    {
        public string NombreCarrera { get; set; }
        public int TotalAlumnos { get; set; }
        public int Colocados { get; set; }
        public int Faltan { get; set; }
        public List<GrupoReporte> GradosYGrupos { get; set; }
    }

    public class GrupoReporte
    {
        public string Grado { get; set; }
        public string Grupo { get; set; }
        public int TotalAlumnos { get; set; }
        public int Colocados { get; set; }
        public int Faltan { get; set; }
        public List<Solicitud> Alumnos { get; set; }
    }

    public class TotalesGenerales
    {
        public int TotalAlumnos { get; set; }
        public int TotalColocados { get; set; }
        public int TotalFaltan { get; set; }
    }
}