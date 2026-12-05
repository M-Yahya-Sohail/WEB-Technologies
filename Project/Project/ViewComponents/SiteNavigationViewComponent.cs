using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using Project.Models;
using Project.Repositories;

namespace Project.ViewComponents;

public class SiteNavigationViewComponent : ViewComponent
{
    private readonly UserManager<ApplicationUser> _userManager;
    private readonly ICartRepository _cartRepository;

    public SiteNavigationViewComponent(
        UserManager<ApplicationUser> userManager,
        ICartRepository cartRepository)
    {
        _userManager = userManager;
        _cartRepository = cartRepository;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var user = ViewContext.HttpContext.User;

        bool isAuthenticated =
            user.Identity?.IsAuthenticated == true;

        string? userId = isAuthenticated
            ? _userManager.GetUserId(user)
            : null;

        int cartCount = 0;

        if (!string.IsNullOrEmpty(userId))
        {
            var cartItems = await _cartRepository.GetAsync(userId);

            cartCount = cartItems.Sum(item => item.Quantity);
        }

        var model = new SiteNavigationViewModel
        {
            IsAuthenticated = isAuthenticated,
            IsAdmin = user.IsInRole("Admin"),
            IsCustomer = user.IsInRole("Customer"),
            UserName = user.Identity?.Name ?? "",
            CartCount = cartCount
        };

        return View(model);
    }
}