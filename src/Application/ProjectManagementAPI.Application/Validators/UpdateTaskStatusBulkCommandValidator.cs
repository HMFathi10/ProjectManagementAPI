using FluentValidation;
using ProjectManagementAPI.Application.Commands;
using ProjectManagementAPI.Domain.Entities;
using TaskStatus = ProjectManagementAPI.Domain.Entities.TaskStatus;

namespace ProjectManagementAPI.Application.Validators
{
    public class UpdateTaskStatusBulkCommandValidator : AbstractValidator<UpdateTaskStatusBulkCommand>
    {
        public UpdateTaskStatusBulkCommandValidator()
        {
            RuleFor(x => x.TaskUpdates)
                .NotEmpty().WithMessage("At least one task update is required");

            RuleForEach(x => x.TaskUpdates)
                .ChildRules(taskUpdate =>
                {
                    taskUpdate.RuleFor(t => t.TaskId)
                        .NotEmpty().WithMessage("Task ID is required");

                    taskUpdate.RuleFor(t => t.Status)
                        .NotEmpty().WithMessage("Status is required")
                        .Must(BeValidStatus).WithMessage("Invalid status value");
                });

            RuleFor(x => x.UpdatedByUserId)
                .NotEmpty().WithMessage("Updated by user ID is required");
        }

        private bool BeValidStatus(string status)
        {
            return Enum.TryParse<TaskStatus>(status, out _);
        }
    }
}