using EstadiasUTTNCore.Models;
using System;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;
using System.Linq;

namespace EstadiasUTTNCore.Models.GestionUsuarios
{
    public partial class usuarios_model_db : DbContext
    {
        public usuarios_model_db(DbContextOptions<usuarios_model_db> options)
            : base(options)
        {
        }

        public virtual DbSet<Administradore> Administradores { get; set; }
        public virtual DbSet<Alumno> Alumnos { get; set; }
        public virtual DbSet<CarreraGestion> CarreraGestion { get; set; }
        public virtual DbSet<Docente> Docentes { get; set; }
        public virtual DbSet<Sesion> Sesiones { get; set; }
        public virtual DbSet<Usuario> Usuarios { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder) // Cambiado: ModelBuilder
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<CarreraGestion>()
                .HasMany(e => e.Alumnos)
                .WithOne(e => e.CarreraGestion)
                .HasForeignKey(e => e.IdCarrera)
                .OnDelete(DeleteBehavior.Restrict); 
        }
    }
}
