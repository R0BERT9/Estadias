using System.Data.Entity;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EstadiasUTTN.Models.EstadiasUTTN
{
    public class estadias_usuarios_db : DbContext
    {
        public estadias_usuarios_db() : base("estadias_usuarios_db")
        {
        }

        public DbSet<Usuario1> Usuario1 { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);
        }
    }

    [Table("Usuario1")]
    public class Usuario1
    {
        [Key]
        public int IdUsuario { get; set; }

        public int IdPerfil { get; set; }

        [Required]
        [StringLength(50)]
        public string Nombre { get; set; }

        [Required]
        [StringLength(50)]
        public string Paterno { get; set; }

        [Required]
        [StringLength(50)]
        public string Materno { get; set; }

        [Required]
        [StringLength(30)]
        public string Username { get; set; }

        [Required]
        [StringLength(30)]
        [Column("Contraseña")]
        public string Password { get; set; }

        [Required]
        [StringLength(50)]
        public string CorreoElectronico { get; set; }

        public int? IdArea { get; set; }

        public bool? Estado { get; set; }

        public string MicrosoftIdentifier { get; set; }
    }
}