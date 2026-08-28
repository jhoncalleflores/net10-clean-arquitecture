namespace Precotex.Laboratorio.Infrastructure.Persistence.Connections;

public sealed class SqlServerConnectionsOptions
{
    public const string SectionName = "SqlServerConnections";

    public Dictionary<string, string> ConnectionStrings { get; set; } = new(StringComparer.OrdinalIgnoreCase);
}
