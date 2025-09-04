using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace ProjectManagementAPI.API.Hubs
{
    [Authorize]
    public class ProjectHub : Hub
    {
        public async Task JoinProjectGroup(string projectId)
        {
            await Groups.AddToGroupAsync(Context.ConnectionId, $"Project_{projectId}");
        }

        public async Task LeaveProjectGroup(string projectId)
        {
            await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"Project_{projectId}");
        }

        public async Task NotifyProjectUpdated(string projectId, object projectData)
        {
            await Clients.Group($"Project_{projectId}").SendAsync("ProjectUpdated", projectData);
        }

        public async Task NotifyTaskUpdated(string projectId, object taskData)
        {
            await Clients.Group($"Project_{projectId}").SendAsync("TaskUpdated", taskData);
        }

        public async Task NotifyTaskCreated(string projectId, object taskData)
        {
            await Clients.Group($"Project_{projectId}").SendAsync("TaskCreated", taskData);
        }

        public async Task NotifyTaskDeleted(string projectId, string taskId)
        {
            await Clients.Group($"Project_{projectId}").SendAsync("TaskDeleted", taskId);
        }

        public async Task NotifyProjectMemberAdded(string projectId, object memberData)
        {
            await Clients.Group($"Project_{projectId}").SendAsync("ProjectMemberAdded", memberData);
        }

        public async Task NotifyProjectMemberRemoved(string projectId, string userId)
        {
            await Clients.Group($"Project_{projectId}").SendAsync("ProjectMemberRemoved", userId);
        }

        public override async Task OnConnectedAsync()
        {
            var userId = Context.User?.Identity?.Name;
            if (!string.IsNullOrEmpty(userId))
            {
                await Groups.AddToGroupAsync(Context.ConnectionId, $"User_{userId}");
            }
            await base.OnConnectedAsync();
        }

        public override async Task OnDisconnectedAsync(Exception? exception)
        {
            var userId = Context.User?.Identity?.Name;
            if (!string.IsNullOrEmpty(userId))
            {
                await Groups.RemoveFromGroupAsync(Context.ConnectionId, $"User_{userId}");
            }
            await base.OnDisconnectedAsync(exception);
        }
    }
}