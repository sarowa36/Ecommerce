using Ecommerce.Application.Common.Models;
using Ecommerce.Domain.ValueObjects;

namespace Ecommerce.Application.DTOs.Products;

public class CreateProductDTO
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public int Stock { get; set; } = 20;
    public int? CategoryId { get; set; }
    public List<FileUploadItem> Images { get; set; } = new();
    public List<ProductVariation>? Variation { get; set; }
    public List<ProductVariantStock>? VariantStocks { get; set; }
}

public class UpdateProductDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public int Stock { get; set; } = 20;
    public int? CategoryId { get; set; }
    public List<FileUploadItem> Images { get; set; } = new();
    public List<ProductVariation>? Variation { get; set; }
    public List<ProductVariantStock>? VariantStocks { get; set; }
}
