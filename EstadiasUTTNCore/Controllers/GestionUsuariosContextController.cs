using Microsoft.EntityFrameworkCore;
using EstadiasUTTNCore.Models.GestionUsuarios;

namespace EstadiasUTTNCore.Models.GestionUsuarios
{
    public class GestionUsuariosContext : DbContext
    {
        // En .NET 10, el contexto ya no busca el Web.config por su cuenta.
        // Recibe las opciones (cadena de conexión y motor SQL) desde el controlador o Program.cs
        public GestionUsuariosContext(DbContextOptions<GestionUsuariosContext> options)
            : base(options)
        {
            // En EF Core, LazyLoading y ProxyCreation están desactivados por defecto,
            // lo que mejora el rendimiento en la plataforma de la UTTN.
        }

        // Definición de las tablas de la base de datos de usuarios
        public virtual DbSet<Alumno> Alumnos { get; set; }

        // Es recomendable agregar Docentes si lo usas en las validaciones de Asesores
        public virtual DbSet<Docente> Docentes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // 1. Evitar la pluralización automática (Equivalente a conventions.Remove)
            // En EF Core, definimos el nombre exacto de la tabla para cada entidad.
            modelBuilder.Entity<Alumno>().ToTable("Alumnos");

            if (modelBuilder.Model.FindEntityType(typeof(Docente)) != null)
            {
                modelBuilder.Entity<Docente>().ToTable("Docentes");
            }

            // 2. Ignorar el tipo CarreraGestion para no mapear una tabla extra que no existe
            modelBuilder.Ignore<CarreraGestion>();

            // 3. Configuraciones adicionales de llaves primarias o relaciones si fuera necesario
            base.OnModelCreating(modelBuilder);
        }

        // Nota: El SetInitializer(null) ya no es necesario en EF Core, ya que no intenta 
        // crear la base de datos a menos que se le indique explícitamente.
    }
}