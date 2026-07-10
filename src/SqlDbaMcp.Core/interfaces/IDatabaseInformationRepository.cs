using SqlDbaMcp.Shared.Models;

namespace SqlDbaMcp.Core.Interfaces;

public interface IDatabaseInformationRepository
{
    Task<IEnumerable<DatabaseInformation>> GetDatabasesAsync();
}