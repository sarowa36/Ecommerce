namespace Ecommerce.Domain.Entities;

public class OrderRefundM2MOrderItem
{
    public int OrderRefundId { get; set; }
    public OrderRefund OrderRefund { get; set; } = null!;
    public int OrderItemId { get; set; }
    public OrderItem OrderItem { get; set; } = null!;
    public int ItemQuantity { get; set; }
    public int AcceptedQuantity { get; set; }
}
