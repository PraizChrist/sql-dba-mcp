using ModelContextProtocol.Server;
using SqlDbaMcp.Application.WaitStatistics;

namespace SqlDbaMcp.Server.Tools;

[McpServerToolType]
public sealed class WaitStatisticTool
{
    private readonly IWaitStatisticService _service;

    public WaitStatisticTool(
        IWaitStatisticService service)
    {
        _service = service;
    }

    [McpServerTool]
    public async Task<object> GetWaitStatistics()
    {
        return await _service.GetWaitStatisticsAsync();
    }
}