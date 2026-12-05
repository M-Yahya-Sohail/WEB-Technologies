namespace Project.Services;

public interface INotificationService
{
    Task NotifyAdminsNewOrderAsync(int orderId, string customerName);
    Task NotifyCustomerOrderCompletedAsync(string userId, int orderId);
}