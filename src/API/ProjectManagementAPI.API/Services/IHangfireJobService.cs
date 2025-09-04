namespace ProjectManagementAPI.API.Services
{
    public interface IHangfireJobService
    {
        void ScheduleOverdueTaskNotifications();
        void ScheduleDailyProjectSummaries();
        void EnqueueEmailNotification(string userId, string subject, string message);
    }
}