using Ecommerce.Application.Common.Models;
using Ecommerce.Domain.ValueObjects;

namespace Ecommerce.Application.DTOs.Products;

public class CreateProductDTO
{
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int? CategoryId { get; set; }
    public List<FileUploadItem> Images { get; set; } = new();
    public List<ProductVariation>? Variation { get; set; }
}

public class UpdateProductDTO
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int? CategoryId { get; set; }
    public List<FileUploadItem> Images { get; set; } = new();
    public List<ProductVariation>? Variation { get; set; }
}
