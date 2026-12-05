using Microsoft.AspNetCore.Mvc;
using Project.Models;
using Project.Repositories;

namespace Project.ViewComponents;

public class CatalogCategoryFilterViewComponent : ViewComponent
{
    private readonly IProductRepository _products;

    public CatalogCategoryFilterViewComponent(
        IProductRepository products)
    {
        _products = products;
    }

    public async Task<IViewComponentResult> InvokeAsync(
        string? selectedCategory)
    {
        var products = await _products.SearchAsync(null, null);

        var categories = products
            .Select(p => p.Category)
            .Where(c => !string.IsNullOrWhiteSpace(c))
            .Distinct()
            .OrderBy(c => c)
            .ToList();

        var model = new CatalogCategoryFilterViewModel
        {
            Categories = categories,
            SelectedCategory = selectedCategory
        };

        return View(model);
    }
}