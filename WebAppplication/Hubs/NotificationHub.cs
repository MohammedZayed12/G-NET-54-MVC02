using GymManagment.Busniess.Entitys;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.SignalR;

namespace GymManagement.Hubs
{
    [Authorize]
    public class NotificationHub : Hub
    {
        private readonly UserManager<ApplicationUser> _users;

        public NotificationHub(UserManager<ApplicationUser> users)
        {
            _users = users;
        }

        public override async Task OnConnectedAsync()
        {
            var userId = Context.UserIdentifier;
            if (!string.IsNullOrEmpty(userId))
                await Groups.AddToGroupAsync(Context.ConnectionId, $"user-{userId}");

            var user = Context.User is null ? null : await _users.GetUserAsync(Context.User);
            if (Context.User?.HasClaim("Permission", "attendance.scan") == true
                || Context.User?.HasClaim("Permission", "members.read") == true)
            {
                if (user?.BranchId is int branchId)
                    await Groups.AddToGroupAsync(Context.ConnectionId, $"staff-scans-{branchId}");
            }

            await base.OnConnectedAsync();
        }
    }
}
