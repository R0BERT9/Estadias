using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Web;
using EstadiasUTTNCore.ViewModel;

namespace EstadiasUTTNCore.Models
{
    public class Etapas
        {
            [Key]
            public int IdAvance { get; set; }

            [Required]
            public int IdIndex { get; set; }

            [Required]
            [DisplayName("Anteproyecto")]
            public bool Etapa1 { get; set; }

            [Required]
            public DateTime Etapa1Fecha { get; set; }

            [Required]
            [DisplayName("Validar 25%")]
            public bool Etapa2 { get; set; }

            [Required]
            public DateTime Etapa2Fecha { get; set; }

            [Required]
            [DisplayName("Validar 50%")]
            public bool Etapa3 { get; set; }

            [Required]
            public DateTime Etapa3Fecha { get; set; }

            [Required]
            [DisplayName("Validar 75%")]
            public bool Etapa4 { get; set; }

            [Required]
            public DateTime Etapa4Fecha { get; set; }

            [Required]
            [DisplayName("Validar 100%")]
            public bool Etapa5 { get; set; }

            [Required]
            public DateTime Etapa5Fecha { get; set; }

            [Required]
            [DisplayName("Validar 100%")]
            public bool Etapa6 { get; set; }

            [Required]
            public DateTime Etapa6Fecha { get; set; }

            [Required]
            public int Progreso { get; set; }

            // Relaciones// 
            //[ForeignKey("IdCPA")]
            //public CPA CPA { get; set; }

            public Etapas()
            {
                IdAvance = 0;
                IdIndex = 0;
                Etapa1 = false;
                Etapa1Fecha = DateTime.MinValue;
                Etapa2 = false;
                Etapa2Fecha = DateTime.MinValue;
                Etapa3 = false;
                Etapa3Fecha = DateTime.MinValue;
                Etapa4 = false;
                Etapa4Fecha = DateTime.MinValue;
                Etapa5 = false;
                Etapa5Fecha = DateTime.MinValue;
                Etapa6 = false;
                Etapa6Fecha = DateTime.MinValue;
                Progreso = 0;
            }

           public IndexAsesorAlumno IndexAsesorAlumno { get; set; }
    }
   
}
