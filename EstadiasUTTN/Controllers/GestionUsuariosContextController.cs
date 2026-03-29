using System.Data.Entity;
using System.Data.Entity.ModelConfiguration.Conventions;
using ProyectoIntegracion.Models.GestionUsuarios;

namespace ProyectoIntegracion.Models.GestionUsuarios
{
    public class GestionUsuariosContext : DbContext
    {
        // Usa la cadena ya definida en Web.config
        public GestionUsuariosContext() : base("name=usuarios_model_db")
        {
            // Evita inicializadores/migraciones automáticas
            Database.SetInitializer<GestionUsuariosContext>(null);
            Configuration.LazyLoadingEnabled = false;
            Configuration.ProxyCreationEnabled = false;
        }

        public virtual DbSet<Alumno> Alumnos { get; set; }
        // No agregues DbSet<CarreraGestion> si no lo necesitas.

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            // Evitar pluralización automática
            modelBuilder.Conventions.Remove<PluralizingTableNameConvention>();

            // La clase Alumno ya tiene [Table("Alumnos")]
            // Ignorar el tipo CarreraGestion para no mapear tabla extra
            modelBuilder.Ignore<CarreraGestion>();

            base.OnModelCreating(modelBuilder);
        }
    }
}