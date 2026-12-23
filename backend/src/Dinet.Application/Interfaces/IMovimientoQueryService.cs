using System.Collections.Generic;
using System.Threading.Tasks;
using Dinet.Application.Queries;
using Dinet.Application.Results;
using Dinet.Domain.Entities;

namespace Dinet.Application.Interfaces
{
    /// <summary>Lado de lectura (CQRS): consultas de movimientos, stock y catálogos.</summary>
    public interface IMovimientoQueryService
    {
        Task<ResultadoPaginado<MovimientoInventario>> ConsultarAsync(ConsultarMovimientosQuery query);
        Task<IEnumerable<StockAlmacenItem>> ConsultarStockAsync(string codCia, string almacen, string codItem);
        Task<IEnumerable<TipoMovimiento>> ListarTiposMovimientoAsync();
        Task<IEnumerable<TipoDocumento>> ListarTiposDocumentoAsync();

        /// <summary>Requisito del enunciado: método de la capa de negocio que devuelve una lista fija A, B, C.</summary>
        List<string> ObtenerNotas();
    }
}
