using System.ComponentModel.DataAnnotations;

namespace SGBTD.Data.Models
{
    public class Tesis
    {
        [Key]
        public int TesisId { get; set; }

        [Required, StringLength(255)]
        public string Titulo { get; set; } = string.Empty;

        public string? Resumen { get; set; }

        public int Anio { get; set; }

        public string ArchivoUrl { get; set; } = string.Empty;

        public int Descargas { get; set; }

        public int AutorId { get; set; }
        public Autor? Autor { get; set; }

        public int CategoriaId { get; set; }
        public Categoria? Categoria { get; set; }

        public ICollection<Resena>? Resenas { get; set; }
    }
}