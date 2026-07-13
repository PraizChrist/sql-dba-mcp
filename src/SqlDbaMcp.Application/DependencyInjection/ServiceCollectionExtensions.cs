using Microsoft.Extensions.DependencyInjection;
using SqlDbaMcp.Application.Health;

namespace SqlDbaMcp.Application.DependencyInjection;

public static class ServiceCollectionExtensions
{
    public static IServiceCollection AddApplication(
        this IServiceCollection services)
    {
        services.AddScoped<
            ServerInformation.IServerInformationService,
            ServerInformation.ServerInformationService>();

        services.AddScoped<
            DatabaseInformation.IDatabaseInformationService,
            DatabaseInformation.DatabaseInformationService>();

        services.AddScoped<
            ActiveSessions.IActiveSessionService,
            ActiveSessions.ActiveSessionService>();

        services.AddScoped<
            BlockingSessions.IBlockingSessionService,
            BlockingSessions.BlockingSessionService>();

        services.AddScoped<
            WaitStatistics.IWaitStatisticService,
            WaitStatistics.WaitStatisticService>();

        services.AddScoped<
            LongRunningQueries.ILongRunningQueryService,
            LongRunningQueries.LongRunningQueryService>();

        services.AddScoped<
            Backups.IBackupHistoryService,
            Backups.BackupHistoryService>();

        services.AddScoped<
            IHealthService,
            HealthService>();

        return services;
    }
}