using System.ComponentModel.DataAnnotations;

namespace BibliotecaBlazor.Models
{
    public class Libro
    {
        public int Id { get; set; }

        [Required(ErrorMessage = "El nombre del libro es obligatorio")]
        [MaxLength(50)]
        public string NombreLibro { get; set; } = string.Empty;

        [Required(ErrorMessage = "El autor es obligatorio")]
        [MaxLength(50)]
        public string Autor { get; set; } = string.Empty;

        [Required(ErrorMessage = "El número de páginas es obligatorio")]
        [Range(1, 9999, ErrorMessage = "Ingrese un número válido")]
        public int NumPaginas { get; set; }

        [Required(ErrorMessage = "La fecha de publicación es obligatoria")]
        public DateOnly FechaPublicacion { get; set; }
    }
}
