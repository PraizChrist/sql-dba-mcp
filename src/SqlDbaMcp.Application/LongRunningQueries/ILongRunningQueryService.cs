using SqlDbaMcp.Core.Models;

namespace SqlDbaMcp.Application.LongRunningQueries;

public interface ILongRunningQueryService
{
    Task<IEnumerable<LongRunningQuery>> GetLongRunningQueriesAsync();
}