using Microsoft.AspNetCore.Mvc;
using SGBTD.API.Services;
using SGBTD.Shared.DTOs;

namespace SGBTD.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PrestamoController : ControllerBase
    {
        private readonly PrestamoService _service;
        public PrestamoController(PrestamoService service) => _service = service;

        [HttpPost]
        public async Task<IActionResult> Crear(CrearPrestamoDto dto)
        {
            var resultado = await _service.CrearPrestamoAsync(dto);
            return resultado != null ? Ok(resultado) : BadRequest("No se pudo crear el préstamo");
        }

        [HttpPut("{id}/devolver")]
        public async Task<IActionResult> Devolver(int id)
        {
            await _service.DevolverPrestamoAsync(id);
            return Ok();
        }
    }
}