namespace Project.Models;

public class CatalogCategoryFilterViewModel
{
    public List<string> Categories { get; set; } = new();

    public string? SelectedCategory { get; set; }
}