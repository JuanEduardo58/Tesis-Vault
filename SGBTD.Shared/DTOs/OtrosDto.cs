using System.ComponentModel.DataAnnotations;

namespace SGBTD.Shared.DTOs
{
    // ─── AUTOR ────────────────────────────────────────────────
    public class AutorDto
    {
        public int AutorId { get; set; }
        // Removed duplicate definition of CrearPrestamoDto to fix CS0101 error
        public string Nombre { get; set; } = string.Empty;
        public string Apellido { get; set; } = string.Empty;
        public string NombreCompleto => $"{Nombre} {Apellido}";
        public string? Email { get; set; }
        public string? Institucion { get; set; }
        public string? ORCID { get; set; }
        public DateTime FechaRegistro { get; set; }
        public int NumeroTesis { get; set; }
    }

    public class CrearAutorDto
    {
        [Required, MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required, MaxLength(100)]
        public string Apellido { get; set; } = string.Empty;

        [EmailAddress, MaxLength(200)]
        public string? Email { get; set; }

        [MaxLength(200)]
        public string? Institucion { get; set; }

        [MaxLength(20)]
        public string? ORCID { get; set; }
    }

    // ─── CATEGORÍA ────────────────────────────────────────────
    public class CategoriaDto
    {
        public int CategoriaId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public string ColorHex { get; set; } = "#4472C4";
        public int NumeroTesis { get; set; }
    }

    public class CrearCategoriaDto
    {
        [Required, MaxLength(100)]
        public string Nombre { get; set; } = string.Empty;
        public string? Descripcion { get; set; }
        public string ColorHex { get; set; } = "#4472C4";
    }

     // ─── RESEÑA ───────────────────────────────────────────────
    public class ResenaDto
    {
        public int ResenaId { get; set; }
        public int TesisId { get; set; }
        public string TesisTitulo { get; set; } = string.Empty;
        public int UsuarioId { get; set; }
        public string? Texto { get; set; }
        public int Calificacion { get; set; }
        public DateTime FechaPublicacion { get; set; }
    }

    public class CrearResenaDto
    {
        [Required]
        public int TesisId { get; set; }

        [Required]
        public int UsuarioId { get; set; }

        [MaxLength(2000)]
        public string? Texto { get; set; }

        [Required, Range(1, 5)]
        public int Calificacion { get; set; }
    }

    // ─── DASHBOARD ────────────────────────────────────────────
    public class DashboardDto
    {
        public int TotalTesis { get; set; }
        public int TotalAutores { get; set; }
        public int TotalCategorias { get; set; }
        public int PrestamosActivos { get; set; }
        public int PrestamosVencidos { get; set; }
        public int PrestamosDevueltos { get; set; }
        public int TotalDescargas { get; set; }
        public double CalificacionPromedio { get; set; }
        public int TotalResenas { get; set; }
        public List<CategoriaEstadisticaDto> EstadisticasPorCategoria { get; set; } = new();
        public List<TesisDto> TopTesisMasDescargadas { get; set; } = new();
    }

    public class CategoriaEstadisticaDto
    {
        public string Nombre { get; set; } = string.Empty;
        public string ColorHex { get; set; } = string.Empty;
        public int NumeroTesis { get; set; }
        public int TotalDescargas { get; set; }
        public double CalificacionPromedio { get; set; }
    }
}
