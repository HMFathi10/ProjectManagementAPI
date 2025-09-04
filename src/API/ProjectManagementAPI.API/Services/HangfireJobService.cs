using System;
using System.Linq;
using Hangfire;
using ProjectManagementAPI.Application.Interfaces;
using ProjectManagementAPI.Application.Services;
using ProjectManagementAPI.Domain.Entities;
using ProjectManagementAPI.Domain.Interfaces;

namespace ProjectManagementAPI.API.Services
{
    public class HangfireJobService : IHangfireJobService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly ProjectManagementAPI.Application.Interfaces.INotificationService _notificationService;

        public HangfireJobService(IUnitOfWork unitOfWork, ProjectManagementAPI.Application.Interfaces.INotificationService notificationService)
        {
            _unitOfWork = unitOfWork;
            _notificationService = notificationService;
        }

        public void ScheduleOverdueTaskNotifications()
        {
            // Schedule to run every day at 9 AM
            RecurringJob.AddOrUpdate("overdue-tasks-notification", 
                () => SendOverdueTaskNotifications(), 
                "0 9 * * *");
        }

        public void ScheduleDailyProjectSummaries()
        {
            // Schedule to run every day at 8 AM
            RecurringJob.AddOrUpdate("daily-project-summaries", 
                () => SendDailyProjectSummaries(), 
                "0 8 * * *");
        }

        public void EnqueueEmailNotification(string userId, string subject, string message)
        {
            BackgroundJob.Enqueue(() => SendEmailNotification(userId, subject, message));
        }

        public async Task SendOverdueTaskNotifications()
        {
            var overdueTasks = await _unitOfWork.Tasks.GetOverdueTasksAsync();
            var overdueTaskIds = overdueTasks.Where(t => t.AssignedToId.HasValue).Select(t => t.Id).ToList();
            
            if (overdueTaskIds.Any())
            {
                await _notificationService.NotifyOverdueTasksAsync(overdueTaskIds);
            }
        }

        public async Task SendDailyProjectSummaries()
        {
            var activeProjects = await _unitOfWork.Projects.GetAllAsync();
            
            foreach (var project in activeProjects)
            {
                var tasks = await _unitOfWork.Tasks.GetTasksByProjectAsync(project.Id);
                var completedTasks = tasks.Count(t => t.Status == ProjectManagementAPI.Domain.Entities.TaskStatus.Done);
                var overdueTasks = tasks.Count(t => t.DueDate.HasValue && t.DueDate < DateTime.UtcNow && t.Status != ProjectManagementAPI.Domain.Entities.TaskStatus.Done);
                
                await _notificationService.NotifyDailyProjectSummaryAsync(project.Id, tasks.Count(), completedTasks, overdueTasks);
            }
        }

        public async Task SendEmailNotification(string userId, string subject, string message)
        {
            // Implementation for sending email
            // This would integrate with an email service like SendGrid or SMTP
            await Task.CompletedTask;
        }
    }
}