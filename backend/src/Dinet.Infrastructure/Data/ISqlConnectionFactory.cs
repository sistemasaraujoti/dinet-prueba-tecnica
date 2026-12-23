using System.Data;

namespace Dinet.Infrastructure.Data
{
    public interface ISqlConnectionFactory
    {
        IDbConnection CrearConexion();
    }
}
