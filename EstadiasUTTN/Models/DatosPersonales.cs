using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EstadiasUTTN.Models
{
    [Table("DatosPersonales")]
    public class DatosPersonales
    {
        [Key]
        public int Id { get; set; }

        [StringLength(50)]
        public string Matricula { get; set; }

        [StringLength(15)]
        public string Celular { get; set; }

        [StringLength(15)]
        public string Telefono { get; set; }

        public int? IdColonia { get; set; }

        public int? IdCiudad { get; set; }

        // Otras propiedades que puedas necesitar de la tabla DatosPersonales
        [StringLength(100)]
        public string Nombre { get; set; }

        [StringLength(100)]
        public string PrimerApellido { get; set; }

        [StringLength(100)]
        public string SegundoApellido { get; set; }
    }
}
