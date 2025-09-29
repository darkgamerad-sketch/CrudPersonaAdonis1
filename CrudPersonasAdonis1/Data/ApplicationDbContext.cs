using Microsoft.EntityFrameworkCore;
using CrudPersonasAdonis1.Models;

namespace CrudPersonasAdonis1.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // IMPORTANTE: Usar el nombre exacto de la tabla Personas_Adonis1
        public DbSet<Persona> Personas_Adonis1 { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configurar el nombre de la tabla exacto
            modelBuilder.Entity<Persona>().ToTable("Personas_Adonis1");
        }
    }
}