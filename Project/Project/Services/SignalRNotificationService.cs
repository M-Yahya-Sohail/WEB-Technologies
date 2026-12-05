using Microsoft.AspNetCore.SignalR;
using Project.Hubs;

namespace Project.Services;

public class SignalRNotificationService : INotificationService
{
    private readonly IHubContext<NotificationHub> _hubContext;

    public SignalRNotificationService(
        IHubContext<NotificationHub> hubContext)
    {
        _hubContext = hubContext;
    }

    public async Task NotifyAdminsNewOrderAsync(
        int orderId,
        string customerName)
    {
        var notification = new NotificationMessage
        {
            Title = "New Order Received",

            Message =
                $"Order SH-{orderId} has been placed by {customerName}.",

            ActionUrl = "/Admin/Index",

            CreatedAtUtc = DateTime.UtcNow
        };

        await _hubContext.Clients
            .Group(NotificationHub.AdminsGroup)
            .SendAsync("ReceiveNotification", notification);
    }

    public async Task NotifyCustomerOrderCompletedAsync(
        string userId,
        int orderId)
    {
        var notification = new NotificationMessage
        {
            Title = "Order Completed",

            Message =
                $"Your order SH-{orderId} has been marked Completed. Payment and collection are confirmed.",

            ActionUrl = "/Home/Customer",

            CreatedAtUtc = DateTime.UtcNow
        };

        await _hubContext.Clients
            .Group(NotificationHub.CustomerGroup(userId))
            .SendAsync("ReceiveNotification", notification);
    }
}