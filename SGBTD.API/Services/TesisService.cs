using Microsoft.EntityFrameworkCore;
using SGBTD.Data;
using SGBTD.Data.Models;
using SGBTD.Shared.DTOs;

namespace SGBTD.API.Services
{
    public class TesisService
    {
        private readonly BibliotecaDbContext _context;

        public TesisService(BibliotecaDbContext context)
        {
            _context = context;
        }

        public async Task<List<TesisDto>> GetTesisAsync()
        {
            return await _context.Tesis
                .Select(t => new TesisDto
                {
                    TesisId = t.TesisId,
                    Titulo = t.Titulo,
                    AutorNombre = t.Autor != null ? t.Autor.Nombre + " " + t.Autor.Apellido : "Sin Autor",
                    Anio = t.Anio,
                    Descargas = t.Descargas
                }).ToListAsync();
        }

        public async Task<List<TesisDto>> BuscarTesisAsync(string termino)
        {
            return await _context.Tesis
                .Where(t => t.Titulo.Contains(termino) || (t.Autor != null && t.Autor.Nombre.Contains(termino)))
                .Select(t => new TesisDto
                {
                    TesisId = t.TesisId,
                    Titulo = t.Titulo,
                    AutorNombre = t.Autor != null ? t.Autor.Nombre + " " + t.Autor.Apellido : "Sin Autor",
                    Anio = t.Anio,
                    Descargas = t.Descargas
                }).ToListAsync();
        }

        public async Task IncrementarDescargaAsync(int id)
        {
            var tesis = await _context.Tesis.FindAsync(id);
            if (tesis != null)
            {
                tesis.Descargas++;
                await _context.SaveChangesAsync();
            }
        }
    }
}