using Microsoft.EntityFrameworkCore;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace EstadiasUTTNCore.Models.Estadias
{
    public class estadias_model_db : DbContext
    {

        public estadias_model_db(DbContextOptions<estadias_model_db> options): base(options) 
        { 
        }


        public DbSet<Usuario1> Usuario1 { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder) 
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

        [StringLength(50)]
        public string Nombre { get; set; }

        [StringLength(50)]
        public string Paterno { get; set; }

        [StringLength(50)]
        public string Materno { get; set; }

        [StringLength(30)]
        public string Username { get; set; }

        [StringLength(30)]
        [Column("Contraseña")]
        public string Contraseña { get; set; }

        [StringLength(50)]
        public string CorreoElectronico { get; set; }

        public int? IdArea { get; set; }

        public bool? Estado { get; set; }

        public string MicrosoftIdentifier { get; set; }
    }
}