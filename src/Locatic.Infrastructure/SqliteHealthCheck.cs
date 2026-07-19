using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Locatic.Infrastructure;

public sealed class SqliteHealthCheck(LocaticDbContext db) : IHealthCheck
{
    public async Task<HealthCheckResult> CheckHealthAsync(
        HealthCheckContext context,
        CancellationToken cancellationToken = default)
    {
        try
        {
            return await db.Database.CanConnectAsync(cancellationToken)
                ? HealthCheckResult.Healthy("SQLite est accessible.")
                : HealthCheckResult.Unhealthy("SQLite est inaccessible.");
        }
        catch (Exception exception)
        {
            return HealthCheckResult.Unhealthy("La vérification SQLite a échoué.", exception);
        }
    }
}
