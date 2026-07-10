using System.Data;
using Microsoft.Data.SqlClient;
using Microsoft.Extensions.Options;
using SqlDbaMcp.Infrastructure.Configuration;

namespace SqlDbaMcp.Infrastructure.Sql;

public sealed class SqlConnectionFactory : IDbConnectionFactory
{
    private readonly SqlServerOptions _options;

    public SqlConnectionFactory(IOptions<SqlServerOptions> options)
    {
        _options = options.Value;
    }

    public IDbConnection CreateConnection()
    {
        return new SqlConnection(_options.ConnectionString);
    }
}