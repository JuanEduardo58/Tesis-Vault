namespace SGBTD.Data.Models
{
    public class Categoria
    {
        public int CategoriaId { get; set; }
        public string Nombre { get; set; } = string.Empty;
        public ICollection<Tesis> Tesis { get; set; } = new List<Tesis>();
    }
}