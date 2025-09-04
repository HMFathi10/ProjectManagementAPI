using System;
using System.Threading.Tasks;
using ProjectManagementAPI.Domain.Entities;

namespace ProjectManagementAPI.Application.Services
{
    public interface IProjectAuthorizationService
    {
        Task<bool> CanAccessProjectAsync(Guid projectId, Guid userId);
        Task<bool> CanEditProjectAsync(Guid projectId, Guid userId);
        Task<bool> CanDeleteProjectAsync(Guid projectId, Guid userId);
        Task<bool> CanManageProjectMembersAsync(Guid projectId, Guid userId);
    }
}