using ModelContextProtocol.Server;
using SqlDbaMcp.Application.BlockingSessions;

namespace SqlDbaMcp.Server.Tools;

[McpServerToolType]
public sealed class BlockingSessionTool
{
    private readonly IBlockingSessionService _service;

    public BlockingSessionTool(
        IBlockingSessionService service)
    {
        _service = service;
    }

    [McpServerTool]
    public async Task<object> GetBlockingSessions()
    {
        return await _service.GetBlockingSessionsAsync();
    }
}