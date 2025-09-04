using MediatR;
using ProjectManagementAPI.Application.DTOs;

namespace ProjectManagementAPI.Application.Queries
{
    public class GetProjectsQuery : IRequest<PagedResult<ProjectListDto>>
    {
        public int PageNumber { get; set; } = 1;
        public int PageSize { get; set; } = 10;
        public string? SearchTerm { get; set; }
        public string? Status { get; set; }
        public string? Priority { get; set; }
        public Guid? OwnerId { get; set; }
        public string? SortBy { get; set; }
        public bool SortDescending { get; set; } = false;
    }

    public class GetProjectByIdQuery : IRequest<ProjectDto?>
    {
        public Guid Id { get; set; }
    }

    public class GetUserProjectsQuery : IRequest<IEnumerable<ProjectListDto>>
    {
        public Guid UserId { get; set; }
        public bool IncludeMemberProjects { get; set; } = true;
    }

    public class GetProjectMembersQuery : IRequest<IEnumerable<UserDto>>
    {
        public Guid ProjectId { get; set; }
    }

    public class PagedResult<T>
    {
        public IEnumerable<T> Items { get; set; } = new List<T>();
        public int TotalCount { get; set; }
        public int PageNumber { get; set; }
        public int PageSize { get; set; }
        public int TotalPages => (int)Math.Ceiling((double)TotalCount / PageSize);
        public bool HasPreviousPage => PageNumber > 1;
        public bool HasNextPage => PageNumber < TotalPages;
    }
}