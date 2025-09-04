using MediatR;
using ProjectManagementAPI.Application.DTOs;

namespace ProjectManagementAPI.Application.Commands
{
    public class CreateProjectCommand : IRequest<ProjectDto>
    {
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Priority { get; set; } = string.Empty;
        public decimal Budget { get; set; }
        public Guid OwnerId { get; set; }
    }

    public class UpdateProjectCommand : IRequest<ProjectDto>
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public DateTime StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public string Status { get; set; } = string.Empty;
        public string Priority { get; set; } = string.Empty;
        public decimal Budget { get; set; }
    }

    public class DeleteProjectCommand : IRequest<bool>
    {
        public Guid Id { get; set; }
    }

    public class AddProjectMemberCommand : IRequest<bool>
    {
        public Guid ProjectId { get; set; }
        public Guid UserId { get; set; }
        public string Role { get; set; } = string.Empty;
    }

    public class RemoveProjectMemberCommand : IRequest<bool>
    {
        public Guid ProjectId { get; set; }
        public Guid UserId { get; set; }
    }
}