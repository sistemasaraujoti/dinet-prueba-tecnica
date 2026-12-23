using System.Data;
using Microsoft.Data.SqlClient;

namespace Dinet.Infrastructure.Data
{
    public class SqlConnectionFactory : ISqlConnectionFactory
    {
        private readonly string _connectionString;

        public SqlConnectionFactory(string connectionString)
        {
            _connectionString = connectionString;
        }

        public IDbConnection CrearConexion() => new SqlConnection(_connectionString);
    }
}
