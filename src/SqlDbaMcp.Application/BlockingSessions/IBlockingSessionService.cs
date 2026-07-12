using SqlDbaMcp.Core.Models;

namespace SqlDbaMcp.Application.BlockingSessions;

public interface IBlockingSessionService
{
    Task<IEnumerable<BlockingSession>> GetBlockingSessionsAsync();
}