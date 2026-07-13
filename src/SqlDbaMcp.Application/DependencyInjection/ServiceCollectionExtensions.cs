using Microsoft.Extensions.DependencyInjection;
using SqlDbaMcp.Application.Health;
using SqlDbaMcp.Application.Health.Evaluators;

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

        services.AddScoped<
    Health.Evaluators.IHealthEvaluator,
    Health.Evaluators.ServerHealthEvaluator>();

    services.AddScoped<
    IHealthEvaluator,
    BackupHealthEvaluator>();

    services.AddScoped<IHealthEvaluator, BlockingHealthEvaluator>();

    services.AddScoped<IHealthEvaluator, LongRunningQueryHealthEvaluator>();

    services.AddScoped<IHealthEvaluator, WaitStatisticsHealthEvaluator>();

    services.AddScoped<IHealthEvaluator, ActiveSessionHealthEvaluator>();

        return services;
    }
}