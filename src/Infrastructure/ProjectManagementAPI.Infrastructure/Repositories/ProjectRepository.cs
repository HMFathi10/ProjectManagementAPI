using Microsoft.EntityFrameworkCore;
using ProjectManagementAPI.Domain.Entities;
using ProjectManagementAPI.Domain.Interfaces;
using ProjectManagementAPI.Infrastructure.Data;

namespace ProjectManagementAPI.Infrastructure.Repositories
{
    public class ProjectRepository : Repository<Project>, IProjectRepository
    {
        private readonly ApplicationDbContext _context;

        public ProjectRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<Project>> GetProjectsByOwnerAsync(Guid ownerId)
        {
            return await _context.Projects
                .Where(p => p.OwnerId == ownerId && !p.IsDeleted)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<Project>> GetProjectsByMemberAsync(Guid userId)
        {
            return await _context.Projects
                .Where(p => p.Members.Any(m => m.UserId == userId) && !p.IsDeleted)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync();
        }

        public async Task<Project?> GetProjectWithDetailsAsync(Guid projectId)
        {
            return await _context.Projects
                .Include(p => p.Owner)
                .Include(p => p.Tasks)
                .Include(p => p.Members)
                    .ThenInclude(m => m.User)
                .FirstOrDefaultAsync(p => p.Id == projectId && !p.IsDeleted);
        }
    }

    public class TaskRepository : Repository<ProjectTask>, ITaskRepository
    {
        private readonly ApplicationDbContext _context;

        public TaskRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProjectTask>> GetTasksByProjectAsync(Guid projectId)
        {
            return await _context.Tasks
                .Where(t => t.ProjectId == projectId && !t.IsDeleted)
                .Include(t => t.AssignedTo)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<ProjectTask>> GetTasksByAssigneeAsync(Guid assigneeId)
        {
            return await _context.Tasks
                .Where(t => t.AssignedToId == assigneeId && !t.IsDeleted)
                .Include(t => t.Project)
                .OrderByDescending(t => t.CreatedAt)
                .ToListAsync();
        }

        public async Task<IEnumerable<ProjectTask>> GetOverdueTasksAsync()
        {
            return await _context.Tasks
                .Where(t => t.DueDate < DateTime.UtcNow && t.Status != Domain.Entities.TaskStatus.Done && !t.IsDeleted)
                .Include(t => t.AssignedTo)
                .Include(t => t.Project)
                .ToListAsync();
        }
    }

    public class UserRepository : Repository<ApplicationUser>, IUserRepository
    {
        private readonly ApplicationDbContext _context;

        public UserRepository(ApplicationDbContext context) : base(context)
        {
            _context = context;
        }

        public async Task<ApplicationUser?> GetUserByEmailAsync(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email == email);
        }

        public async Task<IEnumerable<ApplicationUser>> GetUsersByProjectAsync(Guid projectId)
        {
            return await _context.Users
                .Where(u => u.ProjectMemberships.Any(pm => pm.ProjectId == projectId))
                .OrderBy(u => u.FirstName)
                .ThenBy(u => u.LastName)
                .ToListAsync();
        }
    }
}