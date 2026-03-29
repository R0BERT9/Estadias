using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using System.Linq;

namespace EstadiasUTTNCore.Models
{
    public class Avances
    {
        [Key]
        public int IdAvance { get; set; }

        [Required]
        public int IdCPA { get; set; }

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
        public int Progreso { get; set; }

        // Relaciones// 
        //[ForeignKey("IdCPA")]
        //public CPA CPA { get; set; }

        //public Avances()
        //{
        //IdAvance = 0;
        //IdCPA = 0;
        //Etapa1 = false;
        //Etapa1Fecha = DateTime.MinValue;
        //Etapa2 = false;
        //Etapa2Fecha = DateTime.MinValue;
        //Etapa3 = false;
        // Etapa3Fecha = DateTime.MinValue;
        //Etapa4 = false;
        //Etapa4Fecha = DateTime.MinValue;
        //Etapa5 = false;
        // Etapa5Fecha = DateTime.MinValue;
        //Progreso = 0;
        //}
        public Avances()
        {
            // Nota: En .NET, los int y bool ya se inicializan en 0 y false por defecto.
            // He mantenido las fechas para asegurar consistencia con el proyecto original.
            Etapa1Fecha = DateTime.MinValue;
            Etapa2Fecha = DateTime.MinValue;
            Etapa3Fecha = DateTime.MinValue;
            Etapa4Fecha = DateTime.MinValue;
            Etapa5Fecha = DateTime.MinValue;
        }

        public CPA CPA { get; set; }

        public Grupo Grupo { get; set; }
        public Grado Grado { get; set; }

        public Area Area { get; set; }
    }
}