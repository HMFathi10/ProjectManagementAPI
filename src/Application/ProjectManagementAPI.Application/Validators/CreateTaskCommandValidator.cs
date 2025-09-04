using FluentValidation;
using ProjectManagementAPI.Application.Commands;

namespace ProjectManagementAPI.Application.Validators
{
    public class CreateTaskCommandValidator : AbstractValidator<CreateTaskCommand>
    {
        public CreateTaskCommandValidator()
        {
            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Task title is required")
                .MaximumLength(200).WithMessage("Task title must not exceed 200 characters");

            RuleFor(x => x.Description)
                .MaximumLength(2000).WithMessage("Task description must not exceed 2000 characters");

            RuleFor(x => x.ProjectId)
                .NotEmpty().WithMessage("Project ID is required");

            RuleFor(x => x.Priority)
                .NotEmpty().WithMessage("Priority is required")
                .Must(priority => new[] { "Low", "Medium", "High", "Critical" }.Contains(priority))
                .WithMessage("Priority must be one of: Low, Medium, High, Critical");



            RuleFor(x => x.DueDate)
                .GreaterThan(DateTime.UtcNow).WithMessage("Due date must be in the future")
                .When(x => x.DueDate.HasValue);

            RuleFor(x => x.EstimatedHours)
                .GreaterThan(0).WithMessage("Estimated hours must be greater than 0")
                .When(x => x.EstimatedHours.HasValue);


        }
    }

    public class UpdateTaskCommandValidator : AbstractValidator<UpdateTaskCommand>
    {
        public UpdateTaskCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Task ID is required");

            RuleFor(x => x.Title)
                .NotEmpty().WithMessage("Task title is required")
                .MaximumLength(200).WithMessage("Task title must not exceed 200 characters");

            RuleFor(x => x.Description)
                .MaximumLength(2000).WithMessage("Task description must not exceed 2000 characters");

            RuleFor(x => x.Priority)
                .NotEmpty().WithMessage("Priority is required")
                .Must(priority => new[] { "Low", "Medium", "High", "Critical" }.Contains(priority))
                .WithMessage("Priority must be one of: Low, Medium, High, Critical");

            RuleFor(x => x.Status)
                .NotEmpty().WithMessage("Status is required")
                .Must(status => new[] { "NotStarted", "InProgress", "InReview", "Completed", "Blocked" }.Contains(status))
                .WithMessage("Status must be one of: NotStarted, InProgress, InReview, Completed, Blocked");

            RuleFor(x => x.DueDate)
                .GreaterThan(DateTime.UtcNow).WithMessage("Due date must be in the future")
                .When(x => x.DueDate.HasValue);

            RuleFor(x => x.EstimatedHours)
                .GreaterThan(0).WithMessage("Estimated hours must be greater than 0")
                .When(x => x.EstimatedHours.HasValue);

            RuleFor(x => x.ActualHours)
                .GreaterThanOrEqualTo(0).WithMessage("Actual hours must be non-negative")
                .When(x => x.ActualHours.HasValue);
        }
    }

    public class AssignTaskCommandValidator : AbstractValidator<AssignTaskCommand>
    {
        public AssignTaskCommandValidator()
        {
            RuleFor(x => x.TaskId)
                .NotEmpty().WithMessage("Task ID is required");

            RuleFor(x => x.UserId)
                .NotEmpty().WithMessage("User ID is required");
        }
    }

    public class UpdateTaskStatusCommandValidator : AbstractValidator<UpdateTaskStatusCommand>
    {
        public UpdateTaskStatusCommandValidator()
        {
            RuleFor(x => x.TaskId)
                .NotEmpty().WithMessage("Task ID is required");

            RuleFor(x => x.Status)
                .NotEmpty().WithMessage("Status is required")
                .Must(status => new[] { "NotStarted", "InProgress", "InReview", "Completed", "Blocked" }.Contains(status))
                .WithMessage("Status must be one of: NotStarted, InProgress, InReview, Completed, Blocked");
        }
    }
}