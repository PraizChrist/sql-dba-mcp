using SqlDbaMcp.Core.Models;

namespace SqlDbaMcp.Core.Interfaces;

public interface IWaitStatisticRepository
{
    Task<IEnumerable<WaitStatistic>> GetWaitStatisticsAsync();
}