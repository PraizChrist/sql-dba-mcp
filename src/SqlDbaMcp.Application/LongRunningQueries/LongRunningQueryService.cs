using SqlDbaMcp.Core.Interfaces;
using SqlDbaMcp.Core.Models;

namespace SqlDbaMcp.Application.LongRunningQueries;

public sealed class LongRunningQueryService
    : ILongRunningQueryService
{
    private readonly ILongRunningQueryRepository _repository;

    public LongRunningQueryService(
        ILongRunningQueryRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<LongRunningQuery>> GetLongRunningQueriesAsync()
    {
        return await _repository.GetLongRunningQueriesAsync();
    }
}