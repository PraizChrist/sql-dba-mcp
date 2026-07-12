using SqlDbaMcp.Core.Models;

namespace SqlDbaMcp.Core.Interfaces;

public interface IBlockingSessionRepository
{
    Task<IEnumerable<BlockingSession>> GetBlockingSessionsAsync();
}