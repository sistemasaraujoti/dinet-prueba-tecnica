using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Dinet.Domain.Entities;
using Dinet.Infrastructure.Data;

namespace Dinet.Infrastructure.Repositories
{
    public class CatalogoRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;

        public CatalogoRepository(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IEnumerable<TipoMovimiento>> ListarTiposMovimientoAsync()
        {
            using IDbConnection connection = _connectionFactory.CrearConexion();

            var filas = await connection.QueryAsync<TipoMovimiento>(
                "usp_dnt_TipoMovimiento_Listar", commandType: CommandType.StoredProcedure);

            return filas.ToList();
        }

        public async Task<IEnumerable<TipoDocumento>> ListarTiposDocumentoAsync()
        {
            using IDbConnection connection = _connectionFactory.CrearConexion();

            var filas = await connection.QueryAsync<TipoDocumento>(
                "usp_dnt_TipoDocumento_Listar", commandType: CommandType.StoredProcedure);

            return filas.ToList();
        }
    }
}
