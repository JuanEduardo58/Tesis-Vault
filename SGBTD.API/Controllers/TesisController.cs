using Microsoft.AspNetCore.Mvc;
using SGBTD.API.Services;
using SGBTD.Shared.DTOs;

namespace SGBTD.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TesisController : ControllerBase
    {
        private readonly TesisService _service; // Quitamos la 'I'

        public TesisController(TesisService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<ActionResult<List<TesisDto>>> GetAll()
        {
            return Ok(await _service.GetTesisAsync());
        }

        [HttpGet("buscar")]
        public async Task<ActionResult<List<TesisDto>>> Buscar(string termino)
        {
            return Ok(await _service.BuscarTesisAsync(termino));
        }

        [HttpPost("{id}/descargar")]
        public async Task<IActionResult> Descargar(int id)
        {
            await _service.IncrementarDescargaAsync(id);
            return Ok();
        }
    }
}