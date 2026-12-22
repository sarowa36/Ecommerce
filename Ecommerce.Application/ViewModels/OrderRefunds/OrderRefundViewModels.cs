using Ecommerce.Application.ViewModels.Common;
using Ecommerce.Domain.Enums;

namespace Ecommerce.Application.ViewModels.OrderRefunds;

public class AdminOrderRefundVM
{
    public int Id { get; set; }
    public List<AdminOrderRefundItemVM> RefundItems { get; set; } = new();
    public decimal TotalRefundAmount { get; set; }
    public DateTime CreateDate { get; set; }
    public OrderRefundStatus OrderRefundStatus { get; set; }
    public string? UserMessage { get; set; }
    public string? SellerResponse { get; set; }
    public string? CargoCode { get; set; }
}

public class AdminOrderRefundItemVM
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductImage { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public List<SelectedProductVariationVM> Variation { get; set; } = new();
}

public class UserOrderRefundVM
{
    public int Id { get; set; }
    public List<UserOrderRefundItemVM> RefundItems { get; set; } = new();
    public decimal TotalRefundAmount { get; set; }
    public DateTime CreateDate { get; set; }
    public OrderRefundStatus OrderRefundStatus { get; set; }
    public string? UserMessage { get; set; }
    public string? SellerResponse { get; set; }
    public string? CargoCode { get; set; }
}

public class UserOrderRefundItemVM
{
    public int Id { get; set; }
    public int ProductId { get; set; }
    public string ProductName { get; set; } = string.Empty;
    public string ProductImage { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public int Quantity { get; set; }
    public List<SelectedProductVariationVM> Variation { get; set; } = new();
}
