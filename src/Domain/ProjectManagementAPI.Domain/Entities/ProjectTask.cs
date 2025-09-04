using System;

namespace ProjectManagementAPI.Domain.Entities
{
    public class ProjectTask : BaseEntity
    {
        public string Title { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public TaskStatus Status { get; set; } = TaskStatus.ToDo;
        public Priority Priority { get; set; } = Priority.Medium;
        public DateTime? DueDate { get; set; }
        public int? EstimatedHours { get; set; }
        public int? ActualHours { get; set; }
        
        // Foreign keys
        public Guid ProjectId { get; set; }
        public Guid? AssignedToId { get; set; }
        
        // Navigation properties
        public virtual Project Project { get; set; } = null!;
        public virtual ApplicationUser? AssignedTo { get; set; }
    }

    public enum TaskStatus
    {
        ToDo,
        InProgress,
        InReview,
        Done,
        Cancelled
    }
}