using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using ProjectManagementAPI.Application.Commands;
using ProjectManagementAPI.Application.DTOs;
using ProjectManagementAPI.Application.Queries;

namespace ProjectManagementAPI.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    [Authorize]
    public class TasksController : ControllerBase
    {
        private readonly IMediator _mediator;

        public TasksController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpGet]
        public async Task<ActionResult<PagedResult<TaskListDto>>> GetTasks(
            [FromQuery] int pageNumber = 1,
            [FromQuery] int pageSize = 10,
            [FromQuery] string? searchTerm = null,
            [FromQuery] string? status = null,
            [FromQuery] string? priority = null,
            [FromQuery] Guid? projectId = null,
            [FromQuery] Guid? assignedToId = null,
            [FromQuery] string? sortBy = null,
            [FromQuery] bool sortDescending = false)
        {
            var query = new GetTasksQuery
            {
                PageNumber = pageNumber,
                PageSize = pageSize,
                SearchTerm = searchTerm,
                Status = status,
                Priority = priority,
                ProjectId = projectId,
                AssignedToId = assignedToId,
                SortBy = sortBy,
                SortDescending = sortDescending
            };

            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<TaskDto>> GetTask(Guid id)
        {
            var query = new GetTaskByIdQuery { Id = id };
            var result = await _mediator.Send(query);
            
            if (result == null)
                return NotFound();

            return Ok(result);
        }

        [HttpGet("project/{projectId}")]
        public async Task<ActionResult<IEnumerable<TaskListDto>>> GetProjectTasks(Guid projectId)
        {
            var query = new GetProjectTasksQuery { ProjectId = projectId };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("user/{userId}")]
        public async Task<ActionResult<IEnumerable<TaskListDto>>> GetUserTasks(Guid userId)
        {
            var query = new GetUserTasksQuery { UserId = userId };
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpGet("overdue")]
        public async Task<ActionResult<IEnumerable<TaskListDto>>> GetOverdueTasks()
        {
            var query = new GetOverdueTasksQuery();
            var result = await _mediator.Send(query);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<TaskDto>> CreateTask([FromBody] CreateTaskDto dto)
        {
            var command = new CreateTaskCommand
            {
                Title = dto.Title,
                Description = dto.Description,
                Priority = dto.Priority,
                DueDate = dto.DueDate,
                EstimatedHours = dto.EstimatedHours,
                ProjectId = dto.ProjectId,
                AssignedToId = dto.AssignedToId
            };

            var result = await _mediator.Send(command);
            return CreatedAtAction(nameof(GetTask), new { id = result.Id }, result);
        }

        [HttpPut("{id}")]
        public async Task<ActionResult<TaskDto>> UpdateTask(Guid id, [FromBody] UpdateTaskDto dto)
        {
            var command = new UpdateTaskCommand
            {
                Id = id,
                Title = dto.Title,
                Description = dto.Description,
                Status = dto.Status,
                Priority = dto.Priority,
                DueDate = dto.DueDate,
                EstimatedHours = dto.EstimatedHours,
                ActualHours = dto.ActualHours,
                AssignedToId = dto.AssignedToId
            };

            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteTask(Guid id)
        {
            var command = new DeleteTaskCommand { Id = id };
            var result = await _mediator.Send(command);
            
            if (!result)
                return NotFound();

            return NoContent();
        }

        [HttpPost("{id}/assign")]
        public async Task<IActionResult> AssignTask(Guid id, [FromBody] AssignTaskDto dto)
        {
            var command = new AssignTaskCommand
            {
                TaskId = id,
                UserId = dto.UserId
            };

            var result = await _mediator.Send(command);
            return result ? Ok() : BadRequest("Failed to assign task");
        }

        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateTaskStatus(Guid id, [FromBody] UpdateTaskStatusDto dto)
        {
            var command = new UpdateTaskStatusCommand
            {
                TaskId = id,
                Status = dto.Status
            };

            var result = await _mediator.Send(command);
            return result ? Ok() : BadRequest("Failed to update task status");
        }

        [HttpPatch("bulk/status")]
        public async Task<IActionResult> UpdateTaskStatusBulk([FromBody] BulkTaskStatusUpdateDto dto)
        {
            var userId = Guid.Parse(User.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value ?? Guid.Empty.ToString());
            
            var command = new UpdateTaskStatusBulkCommand
            {
                TaskUpdates = dto.TaskUpdates.Select(t => new ProjectManagementAPI.Application.Commands.TaskStatusUpdate
                {
                    TaskId = t.TaskId,
                    Status = t.Status
                }).ToList(),
                UpdatedByUserId = userId
            };

            var result = await _mediator.Send(command);
            return result ? Ok() : BadRequest("Failed to update task statuses");
        }
    }

    public class AssignTaskDto
    {
        public Guid? UserId { get; set; }
    }

    public class UpdateTaskStatusDto
    {
        public string Status { get; set; } = string.Empty;
    }

    public class BulkTaskStatusUpdateDto
    {
        public List<TaskStatusUpdateItem> TaskUpdates { get; set; } = new();
    }

    public class TaskStatusUpdateItem
    {
        public Guid TaskId { get; set; }
        public string Status { get; set; } = string.Empty;
    }
}