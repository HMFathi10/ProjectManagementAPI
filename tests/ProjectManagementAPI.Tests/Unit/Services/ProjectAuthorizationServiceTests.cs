using Moq;
using Xunit;
using ProjectManagementAPI.Application.Services;
using ProjectManagementAPI.Domain.Interfaces;
using ProjectManagementAPI.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;

namespace ProjectManagementAPI.Tests.Unit.Services
{
    public class ProjectAuthorizationServiceTests
    {
        private readonly Mock<IUnitOfWork> _mockUnitOfWork;
        private readonly ProjectAuthorizationService _service;

        public ProjectAuthorizationServiceTests()
        {
            _mockUnitOfWork = new Mock<IUnitOfWork>();
            _service = new ProjectAuthorizationService(_mockUnitOfWork.Object);
        }

        [Fact]
        public async Task CanAccessProjectAsync_AdminRole_ReturnsTrue()
        {
            // Arrange
            var projectId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var roles = new[] { "Admin" };

            // Act
            var result = await _service.CanAccessProjectAsync(projectId, userId, roles);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task CanAccessProjectAsync_ProjectManager_ReturnsTrue()
        {
            // Arrange
            var projectId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var roles = new[] { "ProjectManager" };

            // Act
            var result = await _service.CanAccessProjectAsync(projectId, userId, roles);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task CanAccessProjectAsync_RegularUser_ProjectMember_ReturnsTrue()
        {
            // Arrange
            var projectId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var roles = new[] { "User" };

            var mockSet = new Mock<DbSet<ProjectMember>>();
            var projectMembers = new List<ProjectMember>
            {
                new ProjectMember { ProjectId = projectId, UserId = userId, Role = "Member" }
            }.AsQueryable();

            mockSet.As<IQueryable<ProjectMember>>().Setup(m => m.Provider).Returns(projectMembers.Provider);
            mockSet.As<IQueryable<ProjectMember>>().Setup(m => m.Expression).Returns(projectMembers.Expression);
            mockSet.As<IQueryable<ProjectMember>>().Setup(m => m.ElementType).Returns(projectMembers.ElementType);
            mockSet.As<IQueryable<ProjectMember>>().Setup(m => m.GetEnumerator()).Returns(projectMembers.GetEnumerator());

            var mockContext = new Mock<DbContext>();
            mockContext.Setup(c => c.Set<ProjectMember>()).Returns(mockSet.Object);
            _mockUnitOfWork.Setup(u => u.Context).Returns(mockContext.Object);

            // Act
            var result = await _service.CanAccessProjectAsync(projectId, userId, roles);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task CanAccessProjectAsync_RegularUser_NotProjectMember_ReturnsFalse()
        {
            // Arrange
            var projectId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var roles = new[] { "User" };

            var mockSet = new Mock<DbSet<ProjectMember>>();
            var projectMembers = new List<ProjectMember>().AsQueryable();

            mockSet.As<IQueryable<ProjectMember>>().Setup(m => m.Provider).Returns(projectMembers.Provider);
            mockSet.As<IQueryable<ProjectMember>>().Setup(m => m.Expression).Returns(projectMembers.Expression);
            mockSet.As<IQueryable<ProjectMember>>().Setup(m => m.ElementType).Returns(projectMembers.ElementType);
            mockSet.As<IQueryable<ProjectMember>>().Setup(m => m.GetEnumerator()).Returns(projectMembers.GetEnumerator());

            var mockContext = new Mock<DbContext>();
            mockContext.Setup(c => c.Set<ProjectMember>()).Returns(mockSet.Object);
            _mockUnitOfWork.Setup(u => u.Context).Returns(mockContext.Object);

            // Act
            var result = await _service.CanAccessProjectAsync(projectId, userId, roles);

            // Assert
            Assert.False(result);
        }

        [Fact]
        public async Task CanEditProjectAsync_AdminRole_ReturnsTrue()
        {
            // Arrange
            var projectId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var roles = new[] { "Admin" };

            // Act
            var result = await _service.CanEditProjectAsync(projectId, userId, roles);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task CanEditProjectAsync_ProjectOwner_ReturnsTrue()
        {
            // Arrange
            var projectId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var roles = new[] { "User" };

            var mockSet = new Mock<DbSet<Project>>();
            var projects = new List<Project>
            {
                new Project { Id = projectId, OwnerId = userId }
            }.AsQueryable();

            mockSet.As<IQueryable<Project>>().Setup(m => m.Provider).Returns(projects.Provider);
            mockSet.As<IQueryable<Project>>().Setup(m => m.Expression).Returns(projects.Expression);
            mockSet.As<IQueryable<Project>>().Setup(m => m.ElementType).Returns(projects.ElementType);
            mockSet.As<IQueryable<Project>>().Setup(m => m.GetEnumerator()).Returns(projects.GetEnumerator());

            var mockContext = new Mock<DbContext>();
            mockContext.Setup(c => c.Set<Project>()).Returns(mockSet.Object);
            _mockUnitOfWork.Setup(u => u.Context).Returns(mockContext.Object);

            // Act
            var result = await _service.CanEditProjectAsync(projectId, userId, roles);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task CanDeleteProjectAsync_AdminRole_ReturnsTrue()
        {
            // Arrange
            var projectId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var roles = new[] { "Admin" };

            // Act
            var result = await _service.CanDeleteProjectAsync(projectId, userId, roles);

            // Assert
            Assert.True(result);
        }

        [Fact]
        public async Task CanManageProjectMembersAsync_AdminRole_ReturnsTrue()
        {
            // Arrange
            var projectId = Guid.NewGuid();
            var userId = Guid.NewGuid();
            var roles = new[] { "Admin" };

            // Act
            var result = await _service.CanManageProjectMembersAsync(projectId, userId, roles);

            // Assert
            Assert.True(result);
        }
    }
}