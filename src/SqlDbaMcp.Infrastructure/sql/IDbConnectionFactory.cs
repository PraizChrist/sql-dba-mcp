using System.Data;

namespace SqlDbaMcp.Infrastructure.Sql;

public interface IDbConnectionFactory
{
    IDbConnection CreateConnection();
}