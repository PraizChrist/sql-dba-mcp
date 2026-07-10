using SqlDbaMcp.Shared.Models;

namespace SqlDbaMcp.Core.Interfaces;

public interface IServerInformationRepository
{
    Task<ServerInformationResult> GetServerInformationAsync();
    
}