using System;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using ProjectManagementAPI.Domain.Entities;
using ProjectManagementAPI.Domain.Interfaces;

namespace ProjectManagementAPI.Application.Services
{
    public class ProjectAuthorizationService : IProjectAuthorizationService
    {
        private readonly IUnitOfWork _unitOfWork;

        public ProjectAuthorizationService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<bool> CanAccessProjectAsync(Guid projectId, Guid userId)
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(projectId);
            if (project == null)
                return false;

            // Owner can always access
            if (project.OwnerId == userId)
                return true;

            // Check if user is a member
            var isMember = await _unitOfWork.Projects.GetProjectsByMemberAsync(userId);
            return isMember.Any(p => p.Id == projectId);
        }

        public async Task<bool> CanEditProjectAsync(Guid projectId, Guid userId)
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(projectId);
            if (project == null)
                return false;

            // Owner can edit
            if (project.OwnerId == userId)
                return true;

            // Project managers who are members can edit
            var member = await _unitOfWork.Context.Set<ProjectMember>()
                .FirstOrDefaultAsync(pm => pm.ProjectId == projectId && pm.UserId == userId);
            
            return member != null && member.Role == ProjectRole.Admin;
        }

        public async Task<bool> CanDeleteProjectAsync(Guid projectId, Guid userId)
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(projectId);
            if (project == null)
                return false;

            // Only owner can delete
            return project.OwnerId == userId;
        }

        public async Task<bool> CanManageProjectMembersAsync(Guid projectId, Guid userId)
        {
            var project = await _unitOfWork.Projects.GetByIdAsync(projectId);
            if (project == null)
                return false;

            // Owner can manage members
            if (project.OwnerId == userId)
                return true;

            // Project managers who are members can manage members
            var member = await _unitOfWork.Context.Set<ProjectMember>()
                .FirstOrDefaultAsync(pm => pm.ProjectId == projectId && pm.UserId == userId);
            
            return member != null && member.Role == ProjectRole.Admin;
        }
    }
}