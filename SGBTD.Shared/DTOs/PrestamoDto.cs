namespace SGBTD.Shared.DTOs
{
    public class PrestamoDto
    {
        public int PrestamoId { get; set; }
        public int TesisId { get; set; }
        public string? TesisTitulo { get; set; }
        public string UsuarioId { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public string Estado { get; set; } = "Activo";
        public int DiasRestantes => (FechaVencimiento - DateTime.Now).Days;
    }

    public class CrearPrestamoDto
    {
        public int TesisId { get; set; }
        public string UsuarioId { get; set; } = string.Empty;
    }
}