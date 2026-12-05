using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.SignalR;

namespace Project.Hubs;

[Authorize]
public class NotificationHub : Hub
{
    public const string AdminsGroup = "Admins";

    public static string CustomerGroup(string userId)
    {
        return $"Customer:{userId}";
    }

    public override async Task OnConnectedAsync()
    {
        var user = Context.User;

        if (user?.Identity?.IsAuthenticated != true)
        {
            Context.Abort();
            return;
        }

        if (user.IsInRole("Admin"))
        {
            await Groups.AddToGroupAsync(
                Context.ConnectionId,
                AdminsGroup);
        }

        string? userId = Context.UserIdentifier;

        if (!string.IsNullOrWhiteSpace(userId))
        {
            await Groups.AddToGroupAsync(
                Context.ConnectionId,
                CustomerGroup(userId));
        }

        await base.OnConnectedAsync();
    }
}