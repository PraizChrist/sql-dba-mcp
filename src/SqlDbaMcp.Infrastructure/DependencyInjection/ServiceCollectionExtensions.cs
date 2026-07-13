using SqlDbaMcp.Infrastructure.Repositories.Health;
using SqlDbaMcp.Infrastructure.Repositories.Backups;
using SqlDbaMcp.Infrastructure.Repositories.LongRunningQueries;
using SqlDbaMcp.Infrastructure.Repositories.WaitStatistics;
using SqlDbaMcp.Infrastructure.Repositories.BlockingSessions;
using SqlDbaMcp.Infrastructure.Repositories.ActiveSessions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using SqlDbaMcp.Core.Interfaces;
using SqlDbaMcp.Infrastructure.Configuration;
using SqlDbaMcp.Infrastructure.Sql;

namespace SqlDbaMcp.Infrastructure.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddInfrastructure(
        this IServiceCollection services,
        IConfiguration configuration)
    {
        // Bind SqlServer section to SqlServerOptions
        services.Configure<SqlServerOptions>(
            configuration.GetSection(SqlServerOptions.SectionName));

        // Register the SQL Connection Factory
        services.AddSingleton<IDbConnectionFactory, SqlConnectionFactory>();

        // Register repositories
        services.AddScoped<IServerInformationRepository, ServerInformationRepository>();
        services.AddScoped<IDatabaseInformationRepository, DatabaseInformationRepository>();
        services.AddScoped<IActiveSessionRepository, ActiveSessionRepository>();
        services.AddScoped<IBlockingSessionRepository, BlockingSessionRepository>();
        services.AddScoped<IWaitStatisticRepository, WaitStatisticRepository>();
        services.AddScoped<ILongRunningQueryRepository, LongRunningQueryRepository>();
        services.AddScoped< IBackupHistoryRepository,  BackupHistoryRepository>();
        services.AddScoped<IHealthRepository, HealthRepository>();
    

        return services;
    }
}