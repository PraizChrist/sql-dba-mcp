using SqlDbaMcp.Core.Interfaces;
using SqlDbaMcp.Shared.Models;

namespace SqlDbaMcp.Application.ServerInformation;

public class ServerInformationService : IServerInformationService
{
    private readonly IServerInformationRepository _repository;

    public ServerInformationService(
        IServerInformationRepository repository)
    {
        _repository = repository;
    }

    public async Task<ServerInformationResult> GetServerInformationAsync()
    {
        return await _repository.GetServerInformationAsync();
    }
}