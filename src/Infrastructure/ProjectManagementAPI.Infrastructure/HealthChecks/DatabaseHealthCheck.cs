using Microsoft.Extensions.Diagnostics.HealthChecks;
using ProjectManagementAPI.Domain.Interfaces;

namespace ProjectManagementAPI.Infrastructure.HealthChecks
{
    public class DatabaseHealthCheck : IHealthCheck
    {
        private readonly IUnitOfWork _unitOfWork;

        public DatabaseHealthCheck(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            try
            {
                // Check if we can connect to the database
                var canConnect = await _unitOfWork.CanConnectAsync();
                if (!canConnect)
                {
                    return HealthCheckResult.Unhealthy("Cannot connect to the database");
                }

                // Check if there are pending migrations
                var canMigrate = await _unitOfWork.CanMigrateAsync();
                if (!canMigrate)
                {
                    return HealthCheckResult.Degraded("Database has pending migrations");
                }

                return HealthCheckResult.Healthy("Database is healthy");
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy($"Database health check failed: {ex.Message}");
            }
        }
    }
}