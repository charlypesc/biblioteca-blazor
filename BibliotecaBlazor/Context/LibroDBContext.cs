using BibliotecaBlazor.Models;
using Microsoft.EntityFrameworkCore;

namespace BibliotecaBlazor.Context
{
    public class LibroDBContext : DbContext
    {
        public LibroDBContext(DbContextOptions<LibroDBContext> options)
           : base(options)
        {
        }
        public DbSet<Libro> Libros { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //una validacion loca, usualmento esto va separado
            modelBuilder.Entity<Libro>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.NombreLibro).HasMaxLength(50).IsRequired();
                entity.Property(e => e.Autor).HasMaxLength(50).IsRequired();
                entity.Property(e => e.NumPaginas).IsRequired();
                entity.Property(e => e.FechaPublicacion).IsRequired();
            });
        }
    }
}
