using Dinet.Application.Interfaces;
using Dinet.Application.Queries;
using Dinet.Domain;
using Dinet.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace Dinet.Api.Controllers
{
    [ApiController]
    [Route("api/movimientos")]
    public class MovimientosController : ControllerBase
    {
        private readonly IMovimientoCommandService _commands;
        private readonly IMovimientoQueryService _queries;

        public MovimientosController(IMovimientoCommandService commands, IMovimientoQueryService queries)
        {
            _commands = commands;
            _queries = queries;
        }

        [HttpGet]
        public async Task<IActionResult> Consultar([FromQuery] ConsultarMovimientosQuery query)
        {
            var resultado = await _queries.ConsultarAsync(query);
            return Ok(resultado);
        }

        [HttpPost]
        public async Task<IActionResult> Registrar([FromBody] MovimientoInventario movimiento)
        {
            await _commands.RegistrarAsync(movimiento);
            return StatusCode(StatusCodes.Status201Created);
        }

        [HttpPut]
        public async Task<IActionResult> Corregir([FromBody] MovimientoInventario movimiento)
        {
            await _commands.CorregirAsync(movimiento);
            return NoContent();
        }

        [HttpDelete]
        public async Task<IActionResult> Eliminar([FromQuery] MovimientoKey key)
        {
            await _commands.EliminarAsync(key);
            return NoContent();
        }
    }
}
