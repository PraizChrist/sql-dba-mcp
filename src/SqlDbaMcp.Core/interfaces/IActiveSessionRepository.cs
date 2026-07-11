using SqlDbaMcp.Core.Models;

namespace SqlDbaMcp.Core.Interfaces;

public interface IActiveSessionRepository
{
    Task<IEnumerable<ActiveSession>> GetActiveSessionsAsync();
}