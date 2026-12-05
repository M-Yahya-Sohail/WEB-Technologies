namespace Project.Models;

public class SiteNavigationViewModel
{
    public bool IsAuthenticated { get; set; }

    public bool IsAdmin { get; set; }

    public bool IsCustomer { get; set; }

    public string UserName { get; set; } = "";

    public int CartCount { get; set; }
}