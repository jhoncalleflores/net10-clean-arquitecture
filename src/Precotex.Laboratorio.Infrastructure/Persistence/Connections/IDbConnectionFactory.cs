using Microsoft.Data.SqlClient;

namespace Precotex.Laboratorio.Infrastructure.Persistence.Connections;

public interface IDbConnectionFactory
{
    SqlConnection CreateConnection(string connectionName);
}
