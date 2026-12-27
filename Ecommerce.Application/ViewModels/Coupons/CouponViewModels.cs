using Ecommerce.Domain.Enums;

namespace Ecommerce.Application.ViewModels.Coupons;

public class CouponVM
{
    public int Id { get; set; }
    public string Code { get; set; } = string.Empty;
    public CouponDiscountType DiscountType { get; set; }
    public decimal DiscountValue { get; set; }
    public decimal? MinimumOrderAmount { get; set; }
    public decimal? MaxDiscountAmount { get; set; }
    public int? UsageLimit { get; set; }
    public int UsedCount { get; set; }
    public DateTime? ExpiresAt { get; set; }
    public bool IsActive { get; set; }
    public bool IsExhausted { get; set; }
    public string? ExhaustedReason { get; set; }
    public DateTime CreateDate { get; set; }
}

public class CouponPagedListVM
{
    public List<CouponVM> Values { get; set; } = new();
    public int Count { get; set; }
    public int ActiveCount { get; set; }
    public int ExhaustedCount { get; set; }
}

public class PricingConfigVM
{
    public decimal StandardShippingFee { get; set; }
    public decimal FreeShippingThreshold { get; set; }
}

public class CouponCalculationVM
{
    public string Code { get; set; } = string.Empty;
    public CouponDiscountType DiscountType { get; set; }
    public decimal DiscountValue { get; set; }
    public decimal DiscountAmount { get; set; }
    public decimal ShippingFee { get; set; }
    public decimal FinalTotal { get; set; }
}
