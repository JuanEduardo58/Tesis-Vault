namespace SGBTD.Data.Models
{
    public class Resena
    {
        public int ResenaId { get; set; }
        public int TesisId { get; set; }
        public Tesis? Tesis { get; set; }
        public string UsuarioId { get; set; } = string.Empty;
        public int Calificacion { get; set; }
        public string? Comentario { get; set; }
    }
}