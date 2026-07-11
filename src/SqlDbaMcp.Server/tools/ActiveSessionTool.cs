using ModelContextProtocol.Server;
using SqlDbaMcp.Application.ActiveSessions;

namespace SqlDbaMcp.Server.Tools;

[McpServerToolType]
public sealed class ActiveSessionTool
{
    private readonly IActiveSessionService _service;

    public ActiveSessionTool(
        IActiveSessionService service)
    {
        _service = service;
    }

    [McpServerTool]
    public async Task<object> GetActiveSessions()
    {
        return await _service.GetActiveSessionsAsync();
    }
}