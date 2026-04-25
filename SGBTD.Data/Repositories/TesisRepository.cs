using Microsoft.EntityFrameworkCore;
using SGBTD.Data.Models;

namespace SGBTD.Data.Repositories
{
    public interface ITesisRepository : IRepository<Tesis>
    {
        Task<IEnumerable<Tesis>> BuscarAsync(string termino);
    }

    // Hereda de la clase abstracta Repository<Tesis>
    public class TesisRepository : Repository<Tesis>, ITesisRepository
    {
        public TesisRepository(BibliotecaDbContext context) : base(context) { }

        public async Task<IEnumerable<Tesis>> BuscarAsync(string termino)
        {
            var t = termino.ToLower();
            return await _context.Tesis
                .Include(x => x.Autor)
                .Include(x => x.Categoria)
                .Where(x => x.Titulo.ToLower().Contains(t) ||
                            x.Autor.Nombre.ToLower().Contains(t) ||
                            x.Autor.Apellido.ToLower().Contains(t))
                .OrderByDescending(x => x.Anio)
                .ToListAsync();
        }
    }
}