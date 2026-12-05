
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Project.Models;
using Project.Repositories;
using Project.Services;

namespace Project.Controllers;

[Authorize(Roles = "Admin")]
public class AdminController : Controller
{
    private readonly IOrderRepository _orders;
    private readonly IProductRepository _products;
    private readonly INotificationService _notifications;
    private readonly ILogger<AdminController> _logger;

    public AdminController(
        IProductRepository products,
        IOrderRepository orders,
        INotificationService notifications,
        ILogger<AdminController> logger)
    {
        _products = products;
        _orders = orders;
        _notifications = notifications;
        _logger = logger;
    }

    public async Task<IActionResult> Index()
    {
        return View(new AdminDashboardViewModel
        {
            Products = await _products.GetAllAsync(),
            Orders = await _orders.GetOrdersAsync(null)
        });
    }

    [HttpPost]
    public async Task<IActionResult> Complete(int id)
    {
        string? customerUserId = await _orders.CompleteAsync(id);

        if (customerUserId == null)
        {
            TempData["Message"] =
                "Order was not found or has already been completed.";

            return RedirectToAction(nameof(Index));
        }

        try
        {
            await _notifications.NotifyCustomerOrderCompletedAsync(
                customerUserId,
                id);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(
                ex,
                "Could not send completion notification for order {OrderId}.",
                id);
        }

        TempData["Message"] = "Order marked Completed.";

        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Create()
    {
        return View("Edit", new ProductFormViewModel());
    }

    public async Task<IActionResult> Edit(int id)
    {
        var product = await _products.GetByIdAsync(id);

        if (product == null)
            return NotFound();

        return View(new ProductFormViewModel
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
        });
    }

    [HttpPost]
    public async Task<IActionResult> Save(ProductFormViewModel input)
    {
        if (!ModelState.IsValid)
            return View("Edit", input);

        var product = new Product
        {
            Id = input.Id,
            Name = input.Name.Trim(),
            Category = input.Category.Trim(),
            Description = input.Description?.Trim() ?? "",
            Price = input.Price,
            Stock = input.Stock,
            ImageUrl = input.ImageUrl?.Trim() ?? "",
            ImageAlt = input.ImageAlt?.Trim() ?? "",
            IsActive = input.IsActive
        };

        if (product.Id == 0)
        {
            await _products.AddAsync(product);
        }
        else
        {
            var existing = await _products.GetByIdAsync(product.Id);

            if (existing == null)
                return NotFound();

            existing.Name = product.Name;
            existing.Category = product.Category;
            existing.Description = product.Description;
            existing.Price = product.Price;
            existing.Stock = product.Stock;
            existing.ImageUrl = product.ImageUrl;
            existing.ImageAlt = product.ImageAlt;
            existing.IsActive = product.IsActive;

            _products.Update(existing);
        }

        await _products.SaveAsync();

        _products.ClearCache();

        TempData["Message"] = "Product saved successfully.";

        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    public async Task<IActionResult> Archive(int id)
    {
        await _products.ArchiveAsync(id);

        TempData["Message"] = "Product archived.";

        return RedirectToAction(nameof(Index));
    }
}
