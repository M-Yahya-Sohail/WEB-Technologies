
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using Project.Data;
using Project.Models;
using Project.Repositories;
using Project.Hubs;
using Project.Services;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(
        new Microsoft.AspNetCore.Mvc.AutoValidateAntiforgeryTokenAttribute());
});

builder.Services.AddRazorPages();

builder.Services.AddDbContext<ApplicationDbContext>(options =>
{
    options.UseSqlServer(
        builder.Configuration.GetConnectionString("DefaultConnection"));
});

// SESSION
builder.Services.AddDistributedMemoryCache();

builder.Services.AddSession(options =>
{
    options.IdleTimeout = TimeSpan.FromMinutes(20);

    options.Cookie.Name = ".StationeryHub.Session";

    options.Cookie.HttpOnly = true;

    options.Cookie.IsEssential = true;

    options.Cookie.SameSite = SameSiteMode.Lax;
});

// IN-MEMORY CACHE
builder.Services.AddMemoryCache();

// IDENTITY
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
{
    options.User.RequireUniqueEmail = true;

    options.Password.RequiredLength = 8;

    options.Lockout.MaxFailedAccessAttempts = 5;
})
.AddEntityFrameworkStores<ApplicationDbContext>()
.AddDefaultTokenProviders();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/Identity/Account/Login";

    options.AccessDeniedPath = "/Identity/Account/AccessDenied";
});

// GENERIC REPOSITORY
builder.Services.AddScoped(
    typeof(IRepository<>),
    typeof(Repository<>));

// SPECIFIC REPOSITORIES
builder.Services.AddScoped<IProductRepository, ProductRepository>();

builder.Services.AddScoped<ICartRepository, CartRepository>();

builder.Services.AddScoped<IOrderRepository, OrderRepository>();

// SIGNALR
builder.Services.AddSignalR();

// NOTIFICATION SERVICE
builder.Services.AddScoped<
    INotificationService,
    SignalRNotificationService>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    await IdentityDatabaseSetup.InitializeAsync(
        scope.ServiceProvider,
        app.Configuration);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");

    app.UseHsts();
}

// LOCAL IIS HTTP DEMO
if (!app.Configuration.GetValue<bool>("LocalIis:HttpOnly"))
{
    app.UseHttpsRedirection();
}

app.UseStaticFiles();

app.UseRouting();

// SESSION MIDDLEWARE
app.UseSession();

// AUTHENTICATION & AUTHORIZATION
app.UseAuthentication();

app.UseAuthorization();

// MVC ROUTES
app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapRazorPages();

// SIGNALR HUB
app.MapHub<NotificationHub>("/hubs/notifications")
    .RequireAuthorization();

app.Run();