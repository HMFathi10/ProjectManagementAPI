namespace ProjectManagementAPI.Application.Interfaces
{
    public interface INotificationService
    {
        Task NotifyTaskStatusChangedAsync(Guid taskId, string oldStatus, string newStatus);
        Task NotifyTaskAssignedAsync(Guid taskId, Guid userId);
        Task NotifyProjectMemberAddedAsync(Guid projectId, Guid userId);
        Task NotifyOverdueTasksAsync(IEnumerable<Guid> taskIds);
        Task NotifyDailyProjectSummaryAsync(Guid projectId, int totalTasks, int completedTasks, int overdueTasks);
    }
}