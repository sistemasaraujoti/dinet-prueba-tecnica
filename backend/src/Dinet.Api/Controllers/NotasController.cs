using Dinet.Application.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace Dinet.Api.Controllers
{
    /// <summary>Expone ObtenerNotas de la capa de negocio (requisito explícito del enunciado).</summary>
    [ApiController]
    [Route("api/notas")]
    public class NotasController : ControllerBase
    {
        private readonly IMovimientoQueryService _service;

        public NotasController(IMovimientoQueryService service)
        {
            _service = service;
        }

        [HttpGet]
        public IActionResult ObtenerNotas() => Ok(_service.ObtenerNotas());
    }
}
