using System.ComponentModel.DataAnnotations.Schema;

namespace Ecommerce.Domain.Entities;

public class Order : IIntIdentity, ICreateDate
{
    public int Id { get; set; }
    public List<OrderItem> OrderItems { get; set; } = new();
    public string UserId { get; set; } = string.Empty;

    [ForeignKey(nameof(UserId))]
    public ApplicationUser User { get; set; } = null!;

    public decimal TotalPrice { get; set; }
    public decimal PaidPrice { get; set; }
    public string? PaymentResult { get; set; }
    public string? Token { get; set; }
    public List<object> WebhookRequests { get; set; } = new();
    public string? CargoCode { get; set; }
    public UserAddress? Address { get; set; }
    public string TargetName { get; set; } = string.Empty;
    public string TargetPhone { get; set; } = string.Empty;
    public OrderStatus OrderStatus { get; set; } = OrderStatus.PaymentFail;
    public DateTime CreateDate { get; set; }
    public DateTime? DeliveredDate { get; set; }
}
