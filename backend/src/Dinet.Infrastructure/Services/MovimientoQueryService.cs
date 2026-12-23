using System.Collections.Generic;
using System.Threading.Tasks;
using Dinet.Application.Interfaces;
using Dinet.Application.Queries;
using Dinet.Application.Results;
using Dinet.Domain.Entities;
using Dinet.Infrastructure.Repositories;

namespace Dinet.Infrastructure.Services
{
    public class MovimientoQueryService : IMovimientoQueryService
    {
        private readonly MovimientoRepository _movimientoRepository;
        private readonly StockRepository _stockRepository;
        private readonly CatalogoRepository _catalogoRepository;

        public MovimientoQueryService(
            MovimientoRepository movimientoRepository,
            StockRepository stockRepository,
            CatalogoRepository catalogoRepository)
        {
            _movimientoRepository = movimientoRepository;
            _stockRepository = stockRepository;
            _catalogoRepository = catalogoRepository;
        }

        public Task<ResultadoPaginado<MovimientoInventario>> ConsultarAsync(ConsultarMovimientosQuery query)
            => _movimientoRepository.ConsultarAsync(query);

        public Task<IEnumerable<StockAlmacenItem>> ConsultarStockAsync(string codCia, string almacen, string codItem)
            => _stockRepository.ConsultarAsync(codCia, almacen, codItem);

        public Task<IEnumerable<TipoMovimiento>> ListarTiposMovimientoAsync()
            => _catalogoRepository.ListarTiposMovimientoAsync();

        public Task<IEnumerable<TipoDocumento>> ListarTiposDocumentoAsync()
            => _catalogoRepository.ListarTiposDocumentoAsync();

        public List<string> ObtenerNotas()
        {
            return new List<string> { "A", "B", "C" };
        }
    }
}
