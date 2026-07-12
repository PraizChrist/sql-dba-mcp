using SqlDbaMcp.Core.Models;

namespace SqlDbaMcp.Application.WaitStatistics;

public interface IWaitStatisticService
{
    Task<IEnumerable<WaitStatistic>> GetWaitStatisticsAsync();
}