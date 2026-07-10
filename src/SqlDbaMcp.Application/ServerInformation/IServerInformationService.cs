using SqlDbaMcp.Shared.Models;

namespace SqlDbaMcp.Application.ServerInformation;

public interface IServerInformationService
{
    Task<ServerInformationResult> GetServerInformationAsync();
}