using System.Collections.Generic;
using System.Data;
using System.Linq;
using System.Threading.Tasks;
using Dapper;
using Dinet.Domain.Entities;
using Dinet.Infrastructure.Data;

namespace Dinet.Infrastructure.Repositories
{
    public class StockRepository
    {
        private readonly ISqlConnectionFactory _connectionFactory;

        public StockRepository(ISqlConnectionFactory connectionFactory)
        {
            _connectionFactory = connectionFactory;
        }

        public async Task<IEnumerable<StockAlmacenItem>> ConsultarAsync(string codCia, string almacen, string codItem)
        {
            using IDbConnection connection = _connectionFactory.CrearConexion();

            var filas = await connection.QueryAsync<StockAlmacenItem>(
                "usp_dnt_Stock_Consultar",
                new { CodCia = codCia, Almacen = almacen, CodItem = codItem },
                commandType: CommandType.StoredProcedure);

            return filas.ToList();
        }
    }
}
