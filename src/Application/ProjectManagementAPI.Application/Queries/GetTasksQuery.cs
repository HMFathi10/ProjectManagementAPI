using MediatR;
using ProjectManagementAPI.Application.DTOs;

namespace ProjectManagementAPI.Application.Queries
{
    public class GetTasksQuery : IRequest<PagedResult<TaskListDto>>
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SearchTerm { get; set; }
        public string? Status { get; set; }
        public string? Priority { get; set; }
        public Guid? ProjectId { get; set; }
        public Guid? AssignedToId { get; set; }
        public string? SortBy { get; set; }
        public bool SortDescending { get; set; } = false;
    }

    public class GetTaskByIdQuery : IRequest<TaskDto?>
    {
        public Guid Id { get; set; }
    }

    public class GetProjectTasksQuery : IRequest<IEnumerable<TaskListDto>>
    {
        public Guid ProjectId { get; set; }
    }

    public class GetUserTasksQuery : IRequest<IEnumerable<TaskListDto>>
    {
        public Guid UserId { get; set; }
        public bool IncludeUnassigned { get; set; } = false;
    }

    public class GetOverdueTasksQuery : IRequest<IEnumerable<TaskListDto>>
    {
        public DateTime? BeforeDate { get; set; }
    }
}