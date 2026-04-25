namespace SGBTD.Data.Models
{
    public enum EstadoPrestamo { Activo, Devuelto, Vencido }

    public class PrestamoDigital
    {
        public int PrestamoId { get; set; }
        public int TesisId { get; set; }
        public Tesis? Tesis { get; set; }
        public string UsuarioId { get; set; } = string.Empty;
        public DateTime FechaInicio { get; set; }
        public DateTime FechaVencimiento { get; set; }
        public EstadoPrestamo Estado { get; set; }
    }
}