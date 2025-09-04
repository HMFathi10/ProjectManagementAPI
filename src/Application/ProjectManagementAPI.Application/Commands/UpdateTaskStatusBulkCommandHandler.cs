using MediatR;
using Microsoft.EntityFrameworkCore;
using ProjectManagementAPI.Application.Interfaces;
using ProjectManagementAPI.Domain.Entities;
using ProjectManagementAPI.Domain.Interfaces;
using TaskStatus = ProjectManagementAPI.Domain.Entities.TaskStatus;

namespace ProjectManagementAPI.Application.Commands
{
    public class UpdateTaskStatusBulkCommandHandler : IRequestHandler<UpdateTaskStatusBulkCommand, bool>
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly INotificationService _notificationService;

        public UpdateTaskStatusBulkCommandHandler(IUnitOfWork unitOfWork, INotificationService notificationService)
        {
            _unitOfWork = unitOfWork;
            _notificationService = notificationService;
        }

        public async Task<bool> Handle(UpdateTaskStatusBulkCommand request, CancellationToken cancellationToken)
        {
            var taskIds = request.TaskUpdates.Select(t => t.TaskId).ToList();
            
            // Get all tasks in a single query
            var context = _unitOfWork.Context as Microsoft.EntityFrameworkCore.DbContext;
            var tasks = await context.Set<ProjectTask>()
                .Where(t => taskIds.Contains(t.Id))
                .Include(t => t.AssignedTo)
                .Include(t => t.Project)
                .ToListAsync(cancellationToken);

            if (tasks.Count != taskIds.Count)
                return false; // Some tasks not found

            // Update each task's status
            foreach (var taskUpdate in request.TaskUpdates)
            {
                var task = tasks.First(t => t.Id == taskUpdate.TaskId);
                var oldStatus = task.Status;
                
                task.Status = Enum.Parse<TaskStatus>(taskUpdate.Status);
                task.UpdatedAt = DateTime.UtcNow;
                task.UpdatedBy = request.UpdatedByUserId.ToString();

                // Notify about status change
                if (task.AssignedToId.HasValue)
                {
                    await _notificationService.NotifyTaskStatusChangedAsync(task.Id, oldStatus.ToString(), task.Status.ToString());
                }
            }

            await _unitOfWork.SaveChangesAsync();
            return true;
        }
    }
}