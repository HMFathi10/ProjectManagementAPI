using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;
using Xunit;
using ProjectManagementAPI.Application.DTOs;

namespace ProjectManagementAPI.Tests.Integration
{
    public class BulkTaskStatusUpdateTests : IClassFixture<WebApplicationFactory<Program>>
    {
        private readonly WebApplicationFactory<Program> _factory;
        private readonly HttpClient _client;

        public BulkTaskStatusUpdateTests(WebApplicationFactory<Program> factory)
        {
            _factory = factory;
            _client = _factory.CreateClient();
        }

        [Fact]
        public async Task UpdateTaskStatusBulk_WithValidData_ReturnsOk()
        {
            // Arrange
            var bulkUpdate = new
            {
                TaskUpdates = new[]
                {
                    new { TaskId = Guid.NewGuid(), Status = "InProgress" },
                    new { TaskId = Guid.NewGuid(), Status = "Completed" }
                }
            };

            // Act
            var response = await _client.PatchAsJsonAsync("/api/tasks/bulk/status", bulkUpdate);

            // Assert
            Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        }

        [Fact]
        public async Task UpdateTaskStatusBulk_WithEmptyList_ReturnsBadRequest()
        {
            // Arrange
            var bulkUpdate = new
            {
                TaskUpdates = Array.Empty<object>()
            };

            // Act
            var response = await _client.PatchAsJsonAsync("/api/tasks/bulk/status", bulkUpdate);

            // Assert
            Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        }

        [Fact]
        public async Task UpdateTaskStatusBulk_WithInvalidStatus_ReturnsBadRequest()
        {
            // Arrange
            var bulkUpdate = new
            {
                TaskUpdates = new[]
                {
                    new { TaskId = Guid.NewGuid(), Status = "InvalidStatus" }
                }
            };

            // Act
            var response = await _client.PatchAsJsonAsync("/api/tasks/bulk/status", bulkUpdate);

            // Assert
            Assert.Equal(HttpStatusStatusCode.BadRequest, response.StatusCode);
        }
    }
}