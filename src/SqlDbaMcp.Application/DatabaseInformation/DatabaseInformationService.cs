using SqlDbaMcp.Core.Interfaces;
using SqlDbaMcp.Shared.Models;

namespace SqlDbaMcp.Application.DatabaseInformation;

public sealed class DatabaseInformationService
    : IDatabaseInformationService
{
    private readonly IDatabaseInformationRepository _repository;

    public DatabaseInformationService(
        IDatabaseInformationRepository repository)
    {
        _repository = repository;
    }

    public async Task<IEnumerable<SqlDbaMcp.Shared.Models.DatabaseInformation>> GetDatabasesAsync()
    {
        return await _repository.GetDatabasesAsync();
    }
}