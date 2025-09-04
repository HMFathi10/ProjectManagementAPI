using ProjectManagementAPI.Application.DTOs;
using ProjectManagementAPI.API.Hubs;
using Microsoft.AspNetCore.SignalR;
using ProjectManagementAPI.Domain.Interfaces;

namespace ProjectManagementAPI.API.Services
{
    public interface INotificationService
    {
        Task NotifyTaskAssignedAsync(TaskDto task, string assigneeId);
        Task NotifyTaskUpdatedAsync(TaskDto task, string projectId);
        Task NotifyTaskCreatedAsync(TaskDto task, string projectId);
        Task NotifyTaskDeletedAsync(string taskId, string projectId);
        Task NotifyProjectUpdatedAsync(ProjectDto project);
        Task NotifyProjectMemberAddedAsync(ProjectDto project, string userId);
        Task NotifyProjectMemberRemovedAsync(string projectId, string userId);
        Task NotifyTaskOverdueAsync(TaskDto task);
    }

    public class NotificationService : INotificationService
    {
        private readonly IHubContext<ProjectHub> _hubContext;
        private readonly ILogger<NotificationService> _logger;

        public NotificationService(IHubContext<ProjectHub> hubContext, ILogger<NotificationService> logger)
        {
            _hubContext = hubContext;
            _logger = logger;
        }

        public async Task NotifyTaskAssignedAsync(TaskDto task, string assigneeId)
        {
            try
            {
                await _hubContext.Clients.Group($"User_{assigneeId}")
                    .SendAsync("TaskAssigned", new
                    {
                        task.Id,
                        task.Title,
                        task.ProjectId,
                        task.DueDate,
                        task.Priority
                    });
                
                _logger.LogInformation("Task {TaskId} assigned notification sent to user {UserId}", task.Id, assigneeId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending task assigned notification");
            }
        }

        public async Task NotifyTaskUpdatedAsync(TaskDto task, string projectId)
        {
            try
            {
                await _hubContext.Clients.Group($"Project_{projectId}")
                    .SendAsync("TaskUpdated", task);
                
                if (task.AssignedToId.HasValue)
                {
                    await _hubContext.Clients.Group($"User_{task.AssignedToId}")
                        .SendAsync("TaskUpdated", task);
                }
                
                _logger.LogInformation("Task {TaskId} updated notification sent for project {ProjectId}", task.Id, projectId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending task updated notification");
            }
        }

        public async Task NotifyTaskCreatedAsync(TaskDto task, string projectId)
        {
            try
            {
                await _hubContext.Clients.Group($"Project_{projectId}")
                    .SendAsync("TaskCreated", task);
                
                _logger.LogInformation("Task {TaskId} created notification sent for project {ProjectId}", task.Id, projectId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending task created notification");
            }
        }

        public async Task NotifyTaskDeletedAsync(string taskId, string projectId)
        {
            try
            {
                await _hubContext.Clients.Group($"Project_{projectId}")
                    .SendAsync("TaskDeleted", taskId);
                
                _logger.LogInformation("Task {TaskId} deleted notification sent for project {ProjectId}", taskId, projectId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending task deleted notification");
            }
        }

        public async Task NotifyProjectUpdatedAsync(ProjectDto project)
        {
            try
            {
                await _hubContext.Clients.Group($"Project_{project.Id}")
                    .SendAsync("ProjectUpdated", project);
                
                _logger.LogInformation("Project {ProjectId} updated notification sent", project.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending project updated notification");
            }
        }

        public async Task NotifyProjectMemberAddedAsync(ProjectDto project, string userId)
        {
            try
            {
                await _hubContext.Clients.Group($"User_{userId}")
                    .SendAsync("AddedToProject", project);
                
                await _hubContext.Clients.Group($"Project_{project.Id}")
                    .SendAsync("ProjectMemberAdded", new { UserId = userId, ProjectId = project.Id });
                
                _logger.LogInformation("Project member added notification sent for user {UserId} in project {ProjectId}", userId, project.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending project member added notification");
            }
        }

        public async Task NotifyProjectMemberRemovedAsync(string projectId, string userId)
        {
            try
            {
                await _hubContext.Clients.Group($"User_{userId}")
                    .SendAsync("RemovedFromProject", projectId);
                
                await _hubContext.Clients.Group($"Project_{projectId}")
                    .SendAsync("ProjectMemberRemoved", userId);
                
                _logger.LogInformation("Project member removed notification sent for user {UserId} from project {ProjectId}", userId, projectId);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending project member removed notification");
            }
        }

        public async Task NotifyTaskOverdueAsync(TaskDto task)
        {
            try
            {
                if (task.AssignedToId.HasValue)
                {
                    await _hubContext.Clients.Group($"User_{task.AssignedToId}")
                        .SendAsync("TaskOverdue", new
                        {
                            task.Id,
                            task.Title,
                            task.ProjectId,
                            task.DueDate
                        });
                }
                
                await _hubContext.Clients.Group($"Project_{task.ProjectId}")
                    .SendAsync("TaskOverdue", new
                    {
                        task.Id,
                        task.Title,
                        task.ProjectId,
                        task.DueDate
                    });
                
                _logger.LogInformation("Task overdue notification sent for task {TaskId}", task.Id);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error sending task overdue notification");
            }
        }
    }

    public class OverdueTaskNotificationService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<OverdueTaskNotificationService> _logger;

        public OverdueTaskNotificationService(IServiceProvider serviceProvider, ILogger<OverdueTaskNotificationService> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            while (!stoppingToken.IsCancellationRequested)
            {
                try
                {
                    using var scope = _serviceProvider.CreateScope();
                    var taskRepository = scope.ServiceProvider.GetRequiredService<ITaskRepository>();
                    var notificationService = scope.ServiceProvider.GetRequiredService<INotificationService>();

                    var overdueTasks = await taskRepository.GetOverdueTasksAsync();
                    
                    foreach (var task in overdueTasks)
                    {
                        var taskDto = new TaskDto
                        {
                            Id = task.Id,
                            Title = task.Title,
                            ProjectId = task.ProjectId,
                            DueDate = task.DueDate,
                            AssignedToId = task.AssignedToId
                        };
                        await notificationService.NotifyTaskOverdueAsync(taskDto);
                    }
                    
                    _logger.LogInformation("Processed {Count} overdue tasks for notifications", overdueTasks.Count());
                }
                catch (Exception ex)
                {
                    _logger.LogError(ex, "Error in overdue task notification service");
                }
                
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
        }
    }
}