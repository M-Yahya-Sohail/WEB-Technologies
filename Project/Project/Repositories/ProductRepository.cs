using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Caching.Memory;
using Project.Data;
using Project.Models;

namespace Project.Repositories;

public class ProductRepository : Repository<Product>, IProductRepository
{
    private readonly ApplicationDbContext _context;
    private readonly IMemoryCache _cache;

    private const string ActiveProductsCacheKey =
        "StationeryHub_ActiveProducts";

    public ProductRepository(
        ApplicationDbContext context,
        IMemoryCache cache) : base(context)
    {
        _context = context;
        _cache = cache;
    }

    public async Task<List<Product>> SearchAsync(
        string? search,
        string? category)
    {

        var activeProducts = await _cache.GetOrCreateAsync(
            ActiveProductsCacheKey,
            async entry =>
            {
                entry.AbsoluteExpirationRelativeToNow =
                    TimeSpan.FromMinutes(5);

                return await _context.Products
                    .AsNoTracking()
                    .Where(p => p.IsActive)
                    .OrderByDescending(p => p.Id)
                    .ToListAsync();
            });

        activeProducts ??= new List<Product>();

        IEnumerable<Product> result = activeProducts;

        if (!string.IsNullOrWhiteSpace(search))
        {
            search = search.Trim();

            result = result.Where(p =>
                p.Name.Contains(
                    search,
                    StringComparison.OrdinalIgnoreCase)
                ||
                p.Description.Contains(
                    search,
                    StringComparison.OrdinalIgnoreCase));
        }

        if (!string.IsNullOrWhiteSpace(category))
        {
            category = category.Trim();

            result = result.Where(p =>
                p.Category.Equals(
                    category,
                    StringComparison.OrdinalIgnoreCase));
        }

        return result.Select(CloneProduct).ToList();
    }

    public void ClearCache()
    {
        _cache.Remove(ActiveProductsCacheKey);
    }

    public async Task ArchiveAsync(int id)
    {
        var product = await GetByIdAsync(id);

        if (product == null)
            return;

        product.IsActive = false;

        Update(product);

        await SaveAsync();

        ClearCache();
    }

    private static Product CloneProduct(Product product)
    {
        return new Product
        {
            Id = product.Id,
            Name = product.Name,
            Category = product.Category,
            Description = product.Description,
            Price = product.Price,
            Stock = product.Stock,
            ImageUrl = product.ImageUrl,
            ImageAlt = product.ImageAlt,
            IsActive = product.IsActive
        };
    }
}