using System.Linq.Expressions;

namespace ProjectManagementAPI.Domain.Interfaces
{
    public interface IRepository<T> where T : class
    {
        Task<T?> GetByIdAsync(Guid id);
        Task<IEnumerable<T>> GetAllAsync();
        Task<IEnumerable<T>> FindAsync(Expression<Func<T, bool>> predicate);
        Task<T> AddAsync(T entity);
        Task UpdateAsync(T entity);
        Task DeleteAsync(T entity);
        Task<int> CountAsync();
        Task<bool> ExistsAsync(Guid id);
    }

    public interface IProjectRepository : IRepository<Entities.Project>
    {
        Task<IEnumerable<Entities.Project>> GetProjectsByOwnerAsync(Guid ownerId);
        Task<IEnumerable<Entities.Project>> GetProjectsByMemberAsync(Guid userId);
        Task<Entities.Project?> GetProjectWithDetailsAsync(Guid projectId);
    }

    public interface ITaskRepository : IRepository<Entities.ProjectTask>
    {
        Task<IEnumerable<Entities.ProjectTask>> GetTasksByProjectAsync(Guid projectId);
        Task<IEnumerable<Entities.ProjectTask>> GetTasksByAssigneeAsync(Guid assigneeId);
        Task<IEnumerable<Entities.ProjectTask>> GetOverdueTasksAsync();
    }

    public interface IUserRepository : IRepository<Entities.ApplicationUser>
    {
        Task<Entities.ApplicationUser?> GetUserByEmailAsync(string email);
        Task<IEnumerable<Entities.ApplicationUser>> GetUsersByProjectAsync(Guid projectId);
    }

}