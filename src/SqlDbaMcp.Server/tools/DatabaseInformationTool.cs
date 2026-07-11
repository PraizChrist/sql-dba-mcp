using ModelContextProtocol.Server;
using SqlDbaMcp.Application.DatabaseInformation;

namespace SqlDbaMcp.Server.Tools;

[McpServerToolType]
public sealed class DatabaseInformationTool
{
    private readonly IDatabaseInformationService _service;

    public DatabaseInformationTool(
        IDatabaseInformationService service)
    {
        _service = service;
    }

    [McpServerTool]
    public async Task<object> GetDatabases()
    {
        return await _service.GetDatabasesAsync();
    }
}