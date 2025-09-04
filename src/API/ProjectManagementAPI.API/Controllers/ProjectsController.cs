using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagementAPI.Application.Commands;
using ProjectManagementAPI.Application.DTOs;
using ProjectManagementAPI.Application.Queries;
using ProjectManagementAPI.Application.Services;

namespace ProjectManagementAPI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class ProjectsController : ControllerBase
    {
        private readonly IMediator _mediator;
        private readonly IProjectAuthorizationService _authService;

        public ProjectsController(IMediator mediator, IProjectAuthorizationService authService)
        {
            _mediator = mediator;
            _authService = authService;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<ProjectListDto>>> GetProjects(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? searchTerm = null,
            [FromQuery] string? status = null,
            [FromQuery] string? priority = null,
            [FromQuery] string? sortBy = null,
            [FromQuery] bool sortDescending = false)
        {
            var query = new GetProjectsQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                SearchTerm = searchTerm,
                Status = status,
                Priority = priority,
                SortBy = sortBy,
                SortDescending = sortDescending
            };

            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ProjectDto>> GetProject(Guid id)
        {
            var query = new GetProjectByIdQuery { Id = id };
            var result = await _mediator.Send(query);
            
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<ProjectListDto>>> GetUserProjects(Guid userId)
        {
            var query = new GetUserProjectsQuery { UserId = userId };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("{id}/members")]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetProjectMembers(Guid id)
        {
            var query = new GetProjectMembersQuery { ProjectId = id };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost]
        [Authorize(Roles = "Admin,ProjectManager")]
        public async Task<ActionResult<ProjectDto>> CreateProject([FromBody] CreateProjectDto dto)
        {
            var userId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value!);
            
            var command = new CreateProjectCommand
            {
                Name = dto.Name,
                Description = dto.Description,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Priority = dto.Priority,
                OwnerId = userId
            };

            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetProject), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        [Authorize(Roles = "Admin,ProjectManager")]
        public async Task<ActionResult<ProjectDto>> UpdateProject(Guid id, [FromBody] UpdateProjectDto dto)
        {
            var userId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value!);
            
            if (!await _authService.CanEditProjectAsync(id, userId))
                return Forbid();

            var command = new UpdateProjectCommand
            {
                Id = id,
                Name = dto.Name,
                Description = dto.Description,
                StartDate = dto.StartDate,
                EndDate = dto.EndDate,
                Status = dto.Status,
                Priority = dto.Priority,
                Budget = dto.Budget
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin,ProjectManager")]
        public async Task<IActionResult> DeleteProject(Guid id)
        {
            var command = new DeleteProjectCommand { Id = id };
            var result = await _mediator.Send(command);
            
            if (!result)
                return NotFound();

            return NoContent();
        }

        [HttpPost("{id}/members")]
        [Authorize(Roles = "Admin,ProjectManager")]
        public async Task<IActionResult> AddProjectMember(Guid id, [FromBody] AddProjectMemberDto dto)
        {
            var command = new AddProjectMemberCommand
            {
                ProjectId = id,
                UserId = dto.UserId,
                Role = dto.Role
            };

            var result = await _mediator.Send(command);
            return result ? Ok() : BadRequest("Failed to add member to project");
        }

        [HttpDelete("{id}/members/{userId}")]
        [Authorize(Roles = "Admin,ProjectManager")]
        public async Task<IActionResult> RemoveProjectMember(Guid id, Guid userId)
        {
            var command = new RemoveProjectMemberCommand
            {
                ProjectId = id,
                UserId = userId
            };

            var result = await _mediator.Send(command);
            return result ? Ok() : BadRequest("Failed to remove member from project");
        }
    }

    public class AddProjectMemberDto
    {
        public Guid UserId { get; set; }
        public string Role { get; set; } = string.Empty;
    }
}