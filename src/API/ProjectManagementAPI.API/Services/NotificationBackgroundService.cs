using ProjectManagementAPI.Application.DTOs;
using ProjectManagementAPI.Domain.Interfaces;

namespace ProjectManagementAPI.API.Services
{
    public class NotificationBackgroundService : BackgroundService
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<NotificationBackgroundService> _logger;

        public NotificationBackgroundService(IServiceProvider serviceProvider, ILogger<NotificationBackgroundService> logger)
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
                    var unitOfWork = scope.ServiceProvider.GetRequiredService<IUnitOfWork>();
                    var notificationService = scope.ServiceProvider.GetRequiredService<ISignalRNotificationService>();

                    var overdueTasks = await unitOfWork.Tasks.GetOverdueTasksAsync();
                    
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
                    _logger.LogError(ex, "Error processing overdue tasks for notifications");
                }
                
                await Task.Delay(TimeSpan.FromHours(1), stoppingToken);
            }
        }
    }
}