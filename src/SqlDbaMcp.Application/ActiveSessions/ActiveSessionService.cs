using SqlDbaMcp.Core.Interfaces;
using SqlDbaMcp.Core.Models;

namespace SqlDbaMcp.Application.ActiveSessions;

public sealed class ActiveSessionService : IActiveSessionService
{
    private readonly IActiveSessionRepository _repository;

    public ActiveSessionService(
        IActiveSessionRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<ActiveSession>> GetActiveSessionsAsync()
    {
        return await _repository.GetActiveSessionsAsync();
    }
}