using System.Threading.Tasks;
using Dinet.Domain;
using Dinet.Domain.Entities;

namespace Dinet.Application.Interfaces
{
    /// <summary>Lado de escritura (CQRS): registrar, corregir y eliminar movimientos.</summary>
    public interface IMovimientoCommandService
    {
        Task RegistrarAsync(MovimientoInventario movimiento);
        Task CorregirAsync(MovimientoInventario movimiento);
        Task EliminarAsync(MovimientoKey key);
    }
}
