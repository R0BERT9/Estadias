using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EstadiasUTTNCore.Models.GestionUsuarios
{


    public partial class CarreraGestion
    {
        //[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2214:DoNotCallOverridableMethodsInConstructors")]
        public CarreraGestion()
        {
            // Inicializamos la colección para evitar errores de referencia nula
            Alumnos = new HashSet<Alumno>();
        }

        [Key]
        public int IdCarrera { get; set; }

        [Required]
        public string NombreCarrera { get; set; }

        public bool Habilitado { get; set; }
//[System.Diagnostics.CodeAnalysis.SuppressMessage("Microsoft.Usage", "CA2227:CollectionPropertiesShouldBeReadOnly")]
        public virtual ICollection<Alumno> Alumnos { get; set; }
    }
}
