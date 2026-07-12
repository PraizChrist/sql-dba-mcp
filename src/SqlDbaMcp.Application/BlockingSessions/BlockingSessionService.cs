using SqlDbaMcp.Core.Interfaces;
using SqlDbaMcp.Core.Models;

namespace SqlDbaMcp.Application.BlockingSessions;

public sealed class BlockingSessionService
    : IBlockingSessionService
{
    private readonly IBlockingSessionRepository _repository;

    public BlockingSessionService(
        IBlockingSessionRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<BlockingSession>>
        GetBlockingSessionsAsync()
    {
        return await _repository.GetBlockingSessionsAsync();
    }
}