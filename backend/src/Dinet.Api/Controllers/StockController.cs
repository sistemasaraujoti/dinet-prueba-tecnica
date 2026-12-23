using Dinet.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Dinet.Api.Controllers
{
    [ApiController]
    [Route("api/stock")]
    public class StockController : ControllerBase
    {
        private readonly IMovimientoQueryService _service;

        public StockController(IMovimientoQueryService service)
        {
            _service = service;
        }

        [HttpGet]
        public async Task<IActionResult> Consultar(
            [FromQuery] string codCia,
            [FromQuery] string almacen = null,
            [FromQuery] string codItem = null)
        {
            var resultado = await _service.ConsultarStockAsync(codCia, almacen, codItem);
            return Ok(resultado);
        }
    }
}
