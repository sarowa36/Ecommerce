using Ecommerce.Domain.ValueObjects;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce.Domain.Entities;

public class OrderItem : IIntIdentity
{
    public int Id { get; set; }
    public int ProductId { get; set; }

    [ForeignKey(nameof(ProductId))]
    public Product Product { get; set; } = null!;

    public string ProductName { get; set; } = string.Empty;
    public string ProductImage { get; set; } = string.Empty;
    public int OrderId { get; set; }

    [ForeignKey(nameof(OrderId))]
    public Order Order { get; set; } = null!;

    public List<OrderRefundM2MOrderItem> OrderRefundOrderItems { get; set; } = new();
    public OrderItemStatus OrderItemStatus { get; set; }
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public int RefundableQuantity { get; set; }
    public List<SelectedProductVariation> Variation { get; set; } = new();

    [Timestamp]
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}
