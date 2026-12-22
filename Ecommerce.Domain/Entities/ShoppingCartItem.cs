using Ecommerce.Domain.ValueObjects;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce.Domain.Entities;

public class ShoppingCartItem : ICreateDate, IIntIdentity
{
    public int Id { get; set; }
    public int ProductId { get; set; }

    [ForeignKey(nameof(ProductId))]
    public Product Product { get; set; } = null!;

    public string UserId { get; set; } = string.Empty;

    [ForeignKey(nameof(UserId))]
    public ApplicationUser User { get; set; } = null!;

    public int Quantity { get; set; }
    public List<SelectedProductVariation> Variation { get; set; } = new();
    public DateTime CreateDate { get; set; }
}
