using Microsoft.EntityFrameworkCore;
using SGBTD.Data.Models;

namespace SGBTD.Data
{
    public class BibliotecaDbContext : DbContext
    {
        public BibliotecaDbContext(DbContextOptions<BibliotecaDbContext> options) : base(options) { }

        public DbSet<Tesis> Tesis { get; set; }
        public DbSet<Autor> Autores { get; set; }
        public DbSet<Categoria> Categorias { get; set; }
        public DbSet<PrestamoDigital> Prestamos { get; set; }
        public DbSet<Resena> Resenas { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuración de precisión para calificaciones si fuera necesario
            modelBuilder.Entity<Resena>()
                .Property(r => r.Calificacion)
                .HasColumnType("decimal(3,2)");
        }
    }
}