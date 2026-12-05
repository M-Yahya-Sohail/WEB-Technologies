using Project.Models;

namespace Project.Repositories;

public interface IOrderRepository : IRepository<Order>
{
    Task<int?> CheckoutAsync(string userId);
    Task<List<OrderViewModel>> GetOrdersAsync(string? userId);
    Task<string?> CompleteAsync(int id);
}