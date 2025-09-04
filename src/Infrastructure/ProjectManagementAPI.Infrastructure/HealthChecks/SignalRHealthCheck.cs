using Microsoft.Extensions.Diagnostics.HealthChecks;
using Microsoft.Extensions.Configuration;
using System;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

namespace ProjectManagementAPI.Infrastructure.HealthChecks
{
    public class SignalRHealthCheck : IHealthCheck
    {
        private readonly IConfiguration _configuration;
        private readonly HttpClient _httpClient;

        public SignalRHealthCheck(IConfiguration configuration)
        {
            _configuration = configuration;
            _httpClient = new HttpClient { Timeout = TimeSpan.FromSeconds(5) };
        }

        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            try
            {
                var baseUrl = _configuration.GetValue<string>("HealthChecks:SignalRHubUrl") ?? "http://localhost:8080";
                var signalRUrl = $"{baseUrl}/projecthub";

                if (string.IsNullOrWhiteSpace(signalRUrl))
                {
                    return HealthCheckResult.Unhealthy("SignalR hub URL is not configured");
                }

                // Perform a simple HTTP GET to check if the SignalR endpoint is accessible
                var response = await _httpClient.GetAsync(signalRUrl, cancellationToken);
                
                if (response.IsSuccessStatusCode)
                {
                    return HealthCheckResult.Healthy("SignalR hub endpoint is accessible");
                }
                
                return HealthCheckResult.Unhealthy($"SignalR hub returned status: {(int)response.StatusCode}");
            }
            catch (TaskCanceledException)
            {
                return HealthCheckResult.Unhealthy("SignalR hub connection timed out");
            }
            catch (Exception ex)
            {
                return HealthCheckResult.Unhealthy($"SignalR hub is not accessible: {ex.Message}");
            }
        }
    }
}