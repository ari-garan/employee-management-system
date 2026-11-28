using EmployeeManagement.Infrastructure.Data;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace EmployeeManagement.Api.Health;

public sealed class DatabaseHealthCheck(EmployeeManagementDbContext db) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context, CancellationToken cancellationToken = default)
    {
        try
        {
            return await db.Database.CanConnectAsync(cancellationToken)
                ? HealthCheckResult.Healthy("Database is reachable.")
                : HealthCheckResult.Unhealthy("Database is unavailable.");
        }
        catch (OperationCanceledException) when (cancellationToken.IsCancellationRequested)
        {
            throw;
        }
        catch (Exception)
        {
            return HealthCheckResult.Unhealthy("Database check failed.");
        }
    }
}
