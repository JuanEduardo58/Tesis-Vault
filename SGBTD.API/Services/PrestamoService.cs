using SGBTD.Data;
using SGBTD.Data.Models;
using SGBTD.Shared.DTOs;
using Microsoft.EntityFrameworkCore;

namespace SGBTD.API.Services
{
    public class PrestamoService
    {
        private readonly BibliotecaDbContext _context;
        public PrestamoService(BibliotecaDbContext context) => _context = context;

        public async Task<PrestamoDto?> CrearPrestamoAsync(CrearPrestamoDto dto)
        {
            var prestamo = new PrestamoDigital
            {
                TesisId = dto.TesisId,
                UsuarioId = dto.UsuarioId,
                FechaInicio = DateTime.Now,
                FechaVencimiento = DateTime.Now.AddDays(15),
                Estado = EstadoPrestamo.Activo
            };

            _context.Prestamos.Add(prestamo);
            await _context.SaveChangesAsync();

            return new PrestamoDto { PrestamoId = prestamo.PrestamoId, Estado = "Activo" };
        }

        public async Task DevolverPrestamoAsync(int id)
        {
            var p = await _context.Prestamos.FindAsync(id);
            if (p != null)
            {
                p.Estado = EstadoPrestamo.Devuelto;
                await _context.SaveChangesAsync();
            }
        }
    }
}