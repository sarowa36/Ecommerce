using Ecommerce.Domain.ValueObjects;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce.Domain.Entities;

public class Product : IIntIdentity, ISoftDeletable, ICreateDate
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal? CompareAtPrice { get; set; }
    public int Stock { get; set; } = 20;
    public List<string> Images { get; set; } = new();
    public List<ProductVariation>? Variation { get; set; }
    public List<ProductVariantStock>? VariantStocks { get; set; }
    public int? CategoryId { get; set; }

    [ForeignKey(nameof(CategoryId))]
    public Category? Category { get; set; }

    public bool IsDeleted { get; set; }
    public DateTime CreateDate { get; set; }
    public List<ProductReview> Reviews { get; set; } = new();
    public List<ProductQuestion> Questions { get; set; } = new();

    [Timestamp]
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}
