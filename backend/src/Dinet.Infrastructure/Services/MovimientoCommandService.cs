using System.Threading.Tasks;
using Dinet.Application.Interfaces;
using Dinet.Domain;
using Dinet.Domain.Entities;
using Dinet.Infrastructure.Repositories;

namespace Dinet.Infrastructure.Services
{
    public class MovimientoCommandService : IMovimientoCommandService
    {
        private readonly MovimientoRepository _movimientoRepository;

        public MovimientoCommandService(MovimientoRepository movimientoRepository)
        {
            _movimientoRepository = movimientoRepository;
        }

        public Task RegistrarAsync(MovimientoInventario movimiento) => _movimientoRepository.InsertarAsync(movimiento);

        public Task CorregirAsync(MovimientoInventario movimiento) => _movimientoRepository.ActualizarAsync(movimiento);

        public Task EliminarAsync(MovimientoKey key) => _movimientoRepository.EliminarAsync(key);
    }
}
