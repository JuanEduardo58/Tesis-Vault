using System.ComponentModel.DataAnnotations;

namespace SGBTD.Shared.DTOs
{
    public class TesisDto
    {
        public int TesisId { get; set; }
        public string Titulo { get; set; } = string.Empty;
        public string? Resumen { get; set; }
        public int Anio { get; set; }
        public string ArchivoUrl { get; set; } = string.Empty;
        public int Descargas { get; set; }
        public string? AutorNombre { get; set; }
        public string? CategoriaNombre { get; set; }
        public double CalificacionPromedio { get; set; }
    }

    public class CrearTesisDto
    {
        [Required, MaxLength(500)]
        public string Titulo { get; set; } = string.Empty;
        public string? Resumen { get; set; }
        [Required, Range(1900, 2100)]
        public int Anio { get; set; }
        [Required, Url]
        public string ArchivoUrl { get; set; } = string.Empty;
        [Required]
        public int AutorId { get; set; }
        [Required]
        public int CategoriaId { get; set; }
    }

    public class ActualizarTesisDto
    {
        [MaxLength(500)]
        public string? Titulo { get; set; }
        public string? Resumen { get; set; }
        public int? Anio { get; set; }
        public int? CategoriaId { get; set; }
    }
}