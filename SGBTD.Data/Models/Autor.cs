using System.ComponentModel.DataAnnotations;

namespace SGBTD.Data.Models
{
    public class Autor
    {
        [Key]
        public int AutorId { get; set; }

        [Required, StringLength(100)]
        public string Nombre { get; set; } = string.Empty;

        [Required, StringLength(100)]
        public string Apellido { get; set; } = string.Empty;

        // Fix: Explicitly specify the property names to avoid ambiguity
        public string NombreCompleto => $"{this.Nombre} {this.Apellido}";

        [EmailAddress]
        public string? Email { get; set; }

        public string? Institucion { get; set; }

        public ICollection<Tesis> Tesis { get; set; } = new List<Tesis>();
    }
}