namespace Ecommerce.Application.ViewModels.CustomerSaves;

public class CustomerSaveVM
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public List<CustomerSaveItemVM> Items { get; set; } = new();
}

public class CustomerSaveItemVM
{
    public int Id { get; set; }
    public CustomerSaveItemProductVM Product { get; set; } = null!;
}

public class CustomerSaveItemProductVM
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public int Stock { get; set; }
    public List<string> Images { get; set; } = new();
}
