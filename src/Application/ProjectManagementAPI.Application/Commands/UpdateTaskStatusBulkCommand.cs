using MediatR;
using System.Collections.Generic;

namespace ProjectManagementAPI.Application.Commands
{
    public class UpdateTaskStatusBulkCommand : IRequest<bool>
    {
        public List<TaskStatusUpdate> TaskUpdates { get; set; } = new();
        public Guid UpdatedByUserId { get; set; }
    }

    public class TaskStatusUpdate
    {
        public Guid TaskId { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}