using Precotex.Laboratorio.Infrastructure.Persistence.Connections;

namespace Precotex.Laboratorio.API.Extensions;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddProjectDependencies(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        services.AddProblemDetails();
        services.AddHealthChecks();

        services
            .AddOptions<SqlServerConnectionsOptions>()
            .Bind(configuration.GetSection(SqlServerConnectionsOptions.SectionName));

        services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();

        return services;
    }
}
