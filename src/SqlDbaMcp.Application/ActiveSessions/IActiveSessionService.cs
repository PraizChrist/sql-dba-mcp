using SqlDbaMcp.Core.Models;

namespace SqlDbaMcp.Application.ActiveSessions;

public interface IActiveSessionService
{
    Task<IEnumerable<ActiveSession>> GetActiveSessionsAsync();
}