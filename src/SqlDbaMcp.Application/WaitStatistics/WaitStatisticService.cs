using SqlDbaMcp.Core.Interfaces;
using SqlDbaMcp.Core.Models;

namespace SqlDbaMcp.Application.WaitStatistics;

public sealed class WaitStatisticService
    : IWaitStatisticService
{
    private readonly IWaitStatisticRepository _repository;

    public WaitStatisticService(
        IWaitStatisticRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<WaitStatistic>> GetWaitStatisticsAsync()
    {
        return await _repository.GetWaitStatisticsAsync();
    }
}