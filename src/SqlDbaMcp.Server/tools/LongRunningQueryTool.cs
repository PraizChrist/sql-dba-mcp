using ModelContextProtocol.Server;
using SqlDbaMcp.Application.LongRunningQueries;

namespace SqlDbaMcp.Server.Tools;

[McpServerToolType]
public sealed class LongRunningQueryTool
{
    private readonly ILongRunningQueryService _service;

    public LongRunningQueryTool(
        ILongRunningQueryService service)
    {
        _service = service;
    }

    [McpServerTool]
    public async Task<object> GetLongRunningQueries()
    {
        return await _service.GetLongRunningQueriesAsync();
    }
}