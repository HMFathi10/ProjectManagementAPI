using System.Text.Json;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace ProjectManagementAPI.API.HealthChecks
{
    public static class HealthCheckResponseWriter
    {
        public static Task WriteResponse(HttpContext context, HealthReport healthReport)
        {
            context.Response.ContentType = "application/json";

            var response = new
            {
                Status = healthReport.Status.ToString(),
                TotalDuration = healthReport.TotalDuration.TotalMilliseconds,
                Entries = healthReport.Entries.Select(entry => new
                {
                    Name = entry.Key,
                    Status = entry.Value.Status.ToString(),
                    Description = entry.Value.Description,
                    Duration = entry.Value.Duration.TotalMilliseconds,
                    Tags = entry.Value.Tags,
                    Data = entry.Value.Data?.Select(data => new
                    {
                        Key = data.Key,
                        Value = data.Value?.ToString()
                    })
                })
            };

            var jsonResponse = JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                WriteIndented = true,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            return context.Response.WriteAsync(jsonResponse);
        }
    }
}