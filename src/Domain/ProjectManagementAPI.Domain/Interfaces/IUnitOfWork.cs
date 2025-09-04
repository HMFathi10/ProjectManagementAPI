using Microsoft.EntityFrameworkCore;

namespace ProjectManagementAPI.Domain.Interfaces
{
    public interface IUnitOfWork : IDisposable
    {
        IProjectRepository Projects { get; }
        ITaskRepository Tasks { get; }
        IUserRepository Users { get; }
        DbContext Context { get; }
        Task<int> SaveChangesAsync();
        Task<bool> CanConnectAsync();
        Task<bool> CanMigrateAsync();
    }
}