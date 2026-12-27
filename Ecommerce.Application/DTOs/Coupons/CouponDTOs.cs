using Ecommerce.Domain.Enums;

namespace Ecommerce.Application.DTOs.Coupons;

public class CreateCouponDTO
{
    public string Code { get; set; } = string.Empty;
    public CouponDiscountType DiscountType { get; set; } = CouponDiscountType.Percentage;
    public decimal DiscountValue { get; set; }
    public decimal? MinimumOrderAmount { get; set; }
    public decimal? MaxDiscountAmount { get; set; }
    public int? UsageLimit { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public bool IsActive { get; set; } = true;
}

public class ValidateCouponDTO
{
    public string Code { get; set; } = string.Empty;
    public decimal Subtotal { get; set; }
}
