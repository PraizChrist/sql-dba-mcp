using SqlDbaMcp.Core.Models;

namespace SqlDbaMcp.Core.Interfaces;

public interface ILongRunningQueryRepository
{
    Task<IEnumerable<LongRunningQuery>> GetLongRunningQueriesAsync();
}