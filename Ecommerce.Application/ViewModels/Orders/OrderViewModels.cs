using Ecommerce.Application.ViewModels.Addresses;
using Ecommerce.Application.ViewModels.Common;
using Ecommerce.Domain.Enums;

namespace Ecommerce.Application.ViewModels.Orders;

public class UserOrderVM
{
    public int Id { get; set; }
    public List<UserOrderItemVM> OrderItems { get; set; } = new();
    public decimal TotalPrice { get; set; }
    public decimal ShippingFee { get; set; }
    public decimal Discount { get; set; }
    public string? CouponCode { get; set; }
    public decimal PaidPrice { get; set; }
    public string? CargoCode { get; set; }
    public OrderStatus OrderStatus { get; set; }
    public DateTime CreateDate { get; set; }
    public DateTime? DeliveredDate { get; set; }
    public AddressListValueVM? Address { get; set; }
    public string TargetName { get; set; } = string.Empty;
    public string TargetPhone { get; set; } = string.Empty;
}

public class AdminOrderVM : UserOrderVM
{
    public string? CustomerName { get; set; }
    public string? CustomerEmail { get; set; }
    public string? PaymentId { get; set; }
    public string? PaymentFailureReason { get; set; }
    public string? PaymentErrorCode { get; set; }
    public string? PaymentErrorGroup { get; set; }
}

public class UserOrderItemVM
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductImage { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public int RefundableQuantity { get; set; }
    public OrderItemStatus OrderItemStatus { get; set; }
    public List<SelectedProductVariationVM> Variation { get; set; } = new();
}
