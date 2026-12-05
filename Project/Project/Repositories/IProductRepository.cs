using Project.Models;
namespace Project.Repositories;
public interface IProductRepository : IRepository<Product>
{
    Task<List<Product>> SearchAsync(string? search, string? category);

    Task ArchiveAsync(int id);

    void ClearCache();
}