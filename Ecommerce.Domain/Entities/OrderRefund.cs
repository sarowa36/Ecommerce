using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce.Domain.Entities;

public class OrderRefund : IIntIdentity, ICreateDate
{
    public int Id { get; set; }
    public decimal TotalRefundAmount { get; set; }
    public List<OrderRefundM2MOrderItem> OrderRefundOrderItems { get; set; } = new();
    public string UserId { get; set; } = string.Empty;

    [ForeignKey(nameof(UserId))]
    public ApplicationUser User { get; set; } = null!;

    public string? UserMessage { get; set; }
    public string? SellerResponse { get; set; }
    public OrderRefundStatus OrderRefundStatus { get; set; }
    public string? CargoCode { get; set; }
    public int OrderId { get; set; }

    [ForeignKey(nameof(OrderId))]
    public Order Order { get; set; } = null!;

    public DateTime CreateDate { get; set; }
    public string? RefundResult { get; set; }

    [Timestamp]
    public byte[] RowVersion { get; set; } = Array.Empty<byte>();
}
