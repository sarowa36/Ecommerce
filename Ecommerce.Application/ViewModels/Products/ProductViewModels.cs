using Ecommerce.Domain.ValueObjects;

namespace Ecommerce.Application.ViewModels.Products;

public class ListProductValueVM
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string? Image { get; set; }
    public double Rating { get; set; }
    public int ReviewCount { get; set; }
}

public class UpdateProductVM
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int? CategoryId { get; set; }
    public List<string> Images { get; set; } = new();
    public List<ProductVariation>? Variation { get; set; }
}

public class GetProductValueVM
{
    public string Id { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public List<string> Images { get; set; } = new();
    public List<ProductVariation>? Variation { get; set; }
    public int? CategoryId { get; set; }
    public string Description { get; set; } = string.Empty;
    public double Rating { get; set; }
    public int ReviewCount { get; set; }
}
