using MediatR;
using ProjectManagementAPI.Application.DTOs;

namespace ProjectManagementAPI.Application.Commands
{
    public class CreateTaskCommand : IRequest<TaskDto>
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public DateTime? DueDate { get; set; }
        public int? EstimatedHours { get; set; }
        public Guid ProjectId { get; set; }
        public Guid? AssignedToId { get; set; }
    }

    public class UpdateTaskCommand : IRequest<TaskDto>
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public DateTime? DueDate { get; set; }
        public int? EstimatedHours { get; set; }
        public int? ActualHours { get; set; }
        public Guid? AssignedToId { get; set; }
    }

    public class DeleteTaskCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
    }

    public class AssignTaskCommand : IRequest<bool>
    {
        public Guid TaskId { get; set; }
        public Guid? UserId { get; set; }
    }

    public class UpdateTaskStatusCommand : IRequest<bool>
    {
        public Guid TaskId { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}