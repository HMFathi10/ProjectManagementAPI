using FluentValidation;
using ProjectManagementAPI.Application.Commands;

namespace ProjectManagementAPI.Application.Validators
{
    public class CreateProjectCommandValidator : AbstractValidator<CreateProjectCommand>
    {
        public CreateProjectCommandValidator()
        {
            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Project name is required")
                .MaximumLength(200).WithMessage("Project name must not exceed 200 characters");

            RuleFor(x => x.Description)
                .MaximumLength(1000).WithMessage("Project description must not exceed 1000 characters");

            RuleFor(x => x.StartDate)
                .NotEmpty().WithMessage("Start date is required")
                .LessThanOrEqualTo(x => x.EndDate).WithMessage("Start date must be before or equal to end date")
                .When(x => x.EndDate.HasValue);

            RuleFor(x => x.Priority)
                .NotEmpty().WithMessage("Priority is required")
                .Must(priority => new[] { "Low", "Medium", "High", "Critical" }.Contains(priority))
                .WithMessage("Priority must be one of: Low, Medium, High, Critical");

            RuleFor(x => x.Budget)
                .GreaterThanOrEqualTo(0).WithMessage("Budget must be greater than or equal to 0")
                .LessThanOrEqualTo(1000000).WithMessage("Budget must be less than or equal to 1,000,000");

            RuleFor(x => x.OwnerId)
                .NotEmpty().WithMessage("Owner ID is required");

            RuleFor(x => x.Budget)
                .GreaterThanOrEqualTo(0).WithMessage("Budget must be greater than or equal to 0")
                .LessThanOrEqualTo(1000000).WithMessage("Budget must be less than or equal to 1,000,000");
        }
    }

    public class UpdateProjectCommandValidator : AbstractValidator<UpdateProjectCommand>
    {
        public UpdateProjectCommandValidator()
        {
            RuleFor(x => x.Id)
                .NotEmpty().WithMessage("Project ID is required");

            RuleFor(x => x.Name)
                .NotEmpty().WithMessage("Project name is required")
                .MaximumLength(200).WithMessage("Project name must not exceed 200 characters");

            RuleFor(x => x.Description)
                .MaximumLength(1000).WithMessage("Project description must not exceed 1000 characters");

            RuleFor(x => x.StartDate)
                .NotEmpty().WithMessage("Start date is required")
                .LessThanOrEqualTo(x => x.EndDate).WithMessage("Start date must be before or equal to end date")
                .When(x => x.EndDate.HasValue);

            RuleFor(x => x.Status)
                .NotEmpty().WithMessage("Status is required")
                .Must(status => new[] { "NotStarted", "InProgress", "Completed", "OnHold", "Cancelled" }.Contains(status))
                .WithMessage("Status must be one of: NotStarted, InProgress, Completed, OnHold, Cancelled");

            RuleFor(x => x.Priority)
                .NotEmpty().WithMessage("Priority is required")
                .Must(priority => new[] { "Low", "Medium", "High", "Critical" }.Contains(priority))
                .WithMessage("Priority must be one of: Low, Medium, High, Critical");
        }
    }
}