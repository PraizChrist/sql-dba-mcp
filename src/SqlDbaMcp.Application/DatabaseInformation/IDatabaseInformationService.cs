using SqlDbaMcp.Shared.Models;

namespace SqlDbaMcp.Application.DatabaseInformation;

public interface IDatabaseInformationService
{
    Task<IEnumerable<SqlDbaMcp.Shared.Models.DatabaseInformation>> GetDatabasesAsync();
}