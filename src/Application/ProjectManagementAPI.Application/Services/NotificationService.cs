using Microsoft.Extensions.Logging;
using ProjectManagementAPI.Application.Interfaces;

namespace ProjectManagementAPI.Application.Services
{
    public class NotificationService : INotificationService
    {
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(ILogger<NotificationService> logger)
        {
            _logger = logger;
        }

        public async Task NotifyTaskStatusChangedAsync(Guid taskId, string oldStatus, string newStatus)
        {
            _logger.LogInformation("Task {TaskId} status changed from {OldStatus} to {NewStatus}", taskId, oldStatus, newStatus);
            await Task.CompletedTask;
        }

        public async Task NotifyTaskAssignedAsync(Guid taskId, Guid userId)
        {
            _logger.LogInformation("Task {TaskId} assigned to user {UserId}", taskId, userId);
            await Task.CompletedTask;
        }

        public async Task NotifyProjectMemberAddedAsync(Guid projectId, Guid userId)
        {
            _logger.LogInformation("User {UserId} added to project {ProjectId}", userId, projectId);
            await Task.CompletedTask;
        }

        public async Task NotifyOverdueTasksAsync(IEnumerable<Guid> taskIds)
        {
            _logger.LogInformation("Notifying about {Count} overdue tasks", taskIds.Count());
            await Task.CompletedTask;
        }

        public async Task NotifyDailyProjectSummaryAsync(Guid projectId, int totalTasks, int completedTasks, int overdueTasks)
        {
            _logger.LogInformation("Daily summary for project {ProjectId}: Total: {TotalTasks}, Completed: {CompletedTasks}, Overdue: {OverdueTasks}", 
                projectId, totalTasks, completedTasks, overdueTasks);
            await Task.CompletedTask;
        }


    }
}