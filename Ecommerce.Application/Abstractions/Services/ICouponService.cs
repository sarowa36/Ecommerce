using Ecommerce.Application.DTOs.Coupons;
using Ecommerce.Application.ViewModels.Coupons;

namespace Ecommerce.Application.Abstractions.Services;

public interface ICouponService
{
    PricingConfigVM GetPricingConfig();
    decimal CalculateShippingFee(decimal itemsSubtotal);
    Task<CouponCalculationVM?> ValidateAndCalculateAsync(string? code, decimal itemsSubtotal, bool recordErrors = true);
    Task<CouponPagedListVM> GetPagedAsync(bool exhausted = false, int page = 1, int pageSize = 20);
    Task<CouponVM?> CreateAsync(CreateCouponDTO model);
    Task<CouponVM?> ToggleActiveAsync(int id);
    Task<CouponVM?> EndEarlyAsync(int id);
    Task DeleteAsync(int id);
    Task IncrementUsageAsync(string? code);
    Task DecrementUsageAsync(string? code, DateTime? orderCreatedAt = null);
}
