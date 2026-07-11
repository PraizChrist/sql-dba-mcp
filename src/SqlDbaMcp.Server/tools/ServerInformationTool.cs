using ModelContextProtocol.Server;
using SqlDbaMcp.Application.ServerInformation;

namespace SqlDbaMcp.Server.Tools;

[McpServerToolType]
public sealed class ServerInformationTool
{
    private readonly IServerInformationService _service;

    public ServerInformationTool(
        IServerInformationService service)
    {
        _service = service;
    }

    [McpServerTool]
    public async Task<object> GetServerInformation()
    {
        return await _service.GetServerInformationAsync();
    }
}