using Dinet.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Dinet.Api.Controllers
{
    [ApiController]
    [Route("api/catalogos")]
    public class CatalogosController : ControllerBase
    {
        private readonly IMovimientoQueryService _service;

        public CatalogosController(IMovimientoQueryService service)
        {
            _service = service;
        }

        [HttpGet("tipos-movimiento")]
        public async Task<IActionResult> TiposMovimiento()
        {
            return Ok(await _service.ListarTiposMovimientoAsync());
        }

        [HttpGet("tipos-documento")]
        public async Task<IActionResult> TiposDocumento()
        {
            return Ok(await _service.ListarTiposDocumentoAsync());
        }
    }
}
