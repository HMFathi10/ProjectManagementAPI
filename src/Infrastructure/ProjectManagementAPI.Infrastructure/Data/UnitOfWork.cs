using Microsoft.EntityFrameworkCore;
using ProjectManagementAPI.Domain.Interfaces;
using ProjectManagementAPI.Infrastructure.Repositories;

namespace ProjectManagementAPI.Infrastructure.Data
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ApplicationDbContext _context;
        private bool _disposed;

        public UnitOfWork(ApplicationDbContext context)
        {
            _context = context;
            Projects = new ProjectRepository(_context);
            Tasks = new TaskRepository(_context);
            Users = new UserRepository(_context);
        }

        public IProjectRepository Projects { get; }
        public ITaskRepository Tasks { get; }
        public IUserRepository Users { get; }
        public DbContext Context => _context;

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public async Task<bool> CanConnectAsync()
        {
            try
            {
                return await _context.Database.CanConnectAsync();
            }
            catch
            {
                return false;
            }
        }

        public async Task<bool> CanMigrateAsync()
        {
            try
            {
                var pendingMigrations = await _context.Database.GetPendingMigrationsAsync();
                return !pendingMigrations.Any();
            }
            catch
            {
                return false;
            }
        }

        public void Dispose()
        {
            if (!_disposed)
            {
                _context.Dispose();
                _disposed = true;
            }
        }
    }
}