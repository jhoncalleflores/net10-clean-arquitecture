using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;

namespace Precotex.Laboratorio.Infrastructure.Persistence.Connections;

public sealed class SqlConnectionFactory(IOptions<SqlServerConnectionsOptions> options) : IDbConnectionFactory
{
    private readonly SqlServerConnectionsOptions _options = options.Value;

    public SqlConnection CreateConnection(string connectionName)
    {
        ArgumentException.ThrowIfNullOrWhiteSpace(connectionName);

        if (!_options.ConnectionStrings.TryGetValue(connectionName, out var connectionString) ||
            string.IsNullOrWhiteSpace(connectionString))
        {
            throw new InvalidOperationException(
                $"No se encontró una cadena de conexión configurada para '{connectionName}'.");
        }

        return new SqlConnection(connectionString);
    }
}
