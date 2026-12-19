using System.Data.Common;
using Dapper;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Shop4Devs.Infrastructure;

internal sealed class DatabaseHealthCheck(DbConnection connection) : IHealthCheck
{
    /// <summary>When the query fails, ASP.NET Core reports the application as unhealthy.</summary>
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        await connection.ExecuteScalarAsync<int>(new CommandDefinition(
            "SELECT 1", cancellationToken: cancellationToken));
        return HealthCheckResult.Healthy();
    }
}
