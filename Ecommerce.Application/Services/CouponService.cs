using Ecommerce.Application.Abstractions.Persistence;
using Ecommerce.Application.Abstractions.Persistence.Repositories;
using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Models;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.DTOs.Coupons;
using Ecommerce.Application.ViewModels.Coupons;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Enums;

namespace Ecommerce.Application.Services;

public class CouponService : ICouponService
{
    private readonly ICouponRepository _couponRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly ShippingPricingOptions _shippingOptions;
    private readonly IServiceErrorContainer _errorContainer;

    public CouponService(
        ICouponRepository couponRepository,
        IUnitOfWork unitOfWork,
        ShippingPricingOptions shippingOptions,
        IServiceErrorContainer errorContainer)
    {
        _couponRepository = couponRepository;
        _unitOfWork = unitOfWork;
        _shippingOptions = shippingOptions;
        _errorContainer = errorContainer;
    }

    public PricingConfigVM GetPricingConfig() => new()
    {
        StandardShippingFee = _shippingOptions.StandardShippingFee,
        FreeShippingThreshold = _shippingOptions.FreeShippingThreshold
    };

    public decimal CalculateShippingFee(decimal itemsSubtotal) =>
        _shippingOptions.CalculateShippingFee(itemsSubtotal);

    public async Task<CouponCalculationVM?> ValidateAndCalculateAsync(string? code, decimal itemsSubtotal, bool recordErrors = true)
    {
        var normalized = NormalizeCode(code);
        if (string.IsNullOrEmpty(normalized))
        {
            if (recordErrors)
                _errorContainer.AddError("couponCode", "Please enter a coupon code.");
            return null;
        }

        if (itemsSubtotal <= 0m)
        {
            if (recordErrors)
                _errorContainer.AddError("couponCode", "Your cart is empty.");
            return null;
        }

        var now = DateTime.Now;
        var candidates = await _couponRepository.GetAllByCodeOrderedAsync(normalized);
        if (candidates.Count == 0)
        {
            if (recordErrors)
                _errorContainer.AddError("couponCode", "Invalid coupon code.");
            return null;
        }

        // Prefer the newest non-exhausted campaign for this code.
        var usable = candidates.FirstOrDefault(c => !IsCouponExhausted(c, now));
        if (usable == null)
        {
            var latestExhausted = candidates[0];
            if (recordErrors)
            {
                if (latestExhausted.UsageLimit.HasValue && latestExhausted.UsedCount >= latestExhausted.UsageLimit.Value)
                    _errorContainer.AddError("couponCode", "This coupon has reached its usage limit.");
                else if (latestExhausted.ExpiresAt.HasValue && latestExhausted.ExpiresAt.Value <= now)
                    _errorContainer.AddError("couponCode", "This coupon has expired.");
                else
                    _errorContainer.AddError("couponCode", "Invalid or inactive coupon code.");
            }
            return null;
        }

        if (!usable.IsActive)
        {
            if (recordErrors)
                _errorContainer.AddError("couponCode", "This coupon is currently paused.");
            return null;
        }

        if (usable.MinimumOrderAmount.HasValue && itemsSubtotal < usable.MinimumOrderAmount.Value)
        {
            if (recordErrors)
                _errorContainer.AddError("couponCode", $"This coupon requires a minimum cart subtotal of ${usable.MinimumOrderAmount.Value:0.##}.");
            return null;
        }

        decimal rawDiscount = usable.DiscountType == CouponDiscountType.Percentage
            ? Math.Round(itemsSubtotal * (usable.DiscountValue / 100m), 2, MidpointRounding.AwayFromZero)
            : usable.DiscountValue;

        if (usable.MaxDiscountAmount.HasValue && rawDiscount > usable.MaxDiscountAmount.Value)
            rawDiscount = usable.MaxDiscountAmount.Value;

        var maxAllowedDiscount = Math.Max(0m, itemsSubtotal - 1.00m);
        var discountAmount = Math.Min(rawDiscount, maxAllowedDiscount);
        var shippingFee = _shippingOptions.CalculateShippingFee(itemsSubtotal);
        var finalTotal = Math.Max(1.00m, itemsSubtotal - discountAmount + shippingFee);

        return new CouponCalculationVM
        {
            Code = usable.Code,
            DiscountType = usable.DiscountType,
            DiscountValue = usable.DiscountValue,
            DiscountAmount = discountAmount,
            ShippingFee = shippingFee,
            FinalTotal = finalTotal
        };
    }

    public async Task<CouponPagedListVM> GetPagedAsync(bool exhausted = false, int page = 1, int pageSize = 20)
    {
        var now = DateTime.Now;
        var safePage = Math.Max(1, page);
        var safeSize = Math.Clamp(pageSize, 1, 100);
        var skip = (safePage - 1) * safeSize;

        var (items, totalCount, activeCount, exhaustedCount) =
            await _couponRepository.GetPagedAsync(exhausted, skip, safeSize, now);

        return new CouponPagedListVM
        {
            Values = items.Select(c => ToVM(c, now)).ToList(),
            Count = totalCount,
            ActiveCount = activeCount,
            ExhaustedCount = exhaustedCount
        };
    }

    public async Task<CouponVM?> CreateAsync(CreateCouponDTO model)
    {
        var normalized = NormalizeCode(model.Code);
        var now = DateTime.Now;

        if (await _couponRepository.HasNonExhaustedCodeAsync(normalized, now))
        {
            _errorContainer.AddError(
                "code",
                "An active or non-exhausted coupon with this code already exists. You can reuse this code once it is exhausted or ended.");
            return null;
        }

        if (model.ExpiresAt.HasValue && model.ExpiresAt.Value <= now)
        {
            _errorContainer.AddError("expiresAt", "Expiration date must be in the future.");
            return null;
        }

        var entity = new Coupon
        {
            Code = normalized,
            DiscountType = model.DiscountType,
            DiscountValue = model.DiscountValue,
            MinimumOrderAmount = model.MinimumOrderAmount is > 0 ? model.MinimumOrderAmount : null,
            MaxDiscountAmount = model.MaxDiscountAmount is > 0 ? model.MaxDiscountAmount : null,
            UsageLimit = model.UsageLimit is > 0 ? model.UsageLimit : null,
            ExpiresAt = model.ExpiresAt,
            IsActive = model.IsActive
        };

        await _couponRepository.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();
        return ToVM(entity, now);
    }

    public async Task<CouponVM?> ToggleActiveAsync(int id)
    {
        var coupon = await _couponRepository.GetByIdAsync(id);
        if (coupon == null)
        {
            _errorContainer.AddModelOnlyError("Coupon not found.");
            return null;
        }

        var now = DateTime.Now;
        if (IsCouponExhausted(coupon, now))
        {
            _errorContainer.AddModelOnlyError("Exhausted or expired coupons cannot be reactivated. Create a new coupon with this code instead.");
            return null;
        }

        coupon.IsActive = !coupon.IsActive;
        _couponRepository.Update(coupon);
        await _unitOfWork.SaveChangesAsync();
        return ToVM(coupon, now);
    }

    public async Task<CouponVM?> EndEarlyAsync(int id)
    {
        var coupon = await _couponRepository.GetByIdAsync(id);
        if (coupon == null)
        {
            _errorContainer.AddModelOnlyError("Coupon not found.");
            return null;
        }

        var now = DateTime.Now;
        coupon.IsActive = false;
        coupon.ExpiresAt = now;
        _couponRepository.Update(coupon);
        await _unitOfWork.SaveChangesAsync();
        return ToVM(coupon, now);
    }

    public async Task DeleteAsync(int id)
    {
        var removed = await _couponRepository.RemoveByIdAsync(id);
        if (!removed)
        {
            _errorContainer.AddModelOnlyError("Coupon not found.");
            return;
        }

        await _unitOfWork.SaveChangesAsync();
    }

    public async Task IncrementUsageAsync(string? code)
    {
        var normalized = NormalizeCode(code);
        if (string.IsNullOrEmpty(normalized))
            return;

        var now = DateTime.Now;
        var candidates = await _couponRepository.GetAllByCodeOrderedAsync(normalized);
        var target = candidates.FirstOrDefault(c => !IsCouponExhausted(c, now)) ?? candidates.FirstOrDefault();
        if (target == null)
            return;

        target.UsedCount += 1;
        _couponRepository.Update(target);
    }

    public async Task DecrementUsageAsync(string? code, DateTime? orderCreatedAt = null)
    {
        var normalized = NormalizeCode(code);
        if (string.IsNullOrEmpty(normalized))
            return;

        var candidates = await _couponRepository.GetAllByCodeOrderedAsync(normalized);
        if (candidates.Count == 0)
            return;

        var target = orderCreatedAt.HasValue
            ? candidates.FirstOrDefault(c => c.CreateDate <= orderCreatedAt.Value && c.UsedCount > 0)
              ?? candidates.FirstOrDefault(c => c.UsedCount > 0)
            : candidates.FirstOrDefault(c => c.UsedCount > 0);

        if (target == null)
            return;

        // If a newer campaign with the same code has already been launched, avoid reopening an older usage-capped campaign.
        var newest = candidates[0];
        if (newest.Id != target.Id
            && target.UsageLimit.HasValue
            && target.UsedCount >= target.UsageLimit.Value
            && (!target.ExpiresAt.HasValue || target.ExpiresAt.Value > DateTime.Now))
        {
            target.ExpiresAt = DateTime.Now;
        }

        target.UsedCount = Math.Max(0, target.UsedCount - 1);
        _couponRepository.Update(target);
    }

    private static bool IsCouponExhausted(Coupon coupon, DateTime now) =>
        (coupon.UsageLimit.HasValue && coupon.UsedCount >= coupon.UsageLimit.Value)
        || (coupon.ExpiresAt.HasValue && coupon.ExpiresAt.Value <= now);

    private static string? BuildExhaustedReason(Coupon coupon, DateTime now)
    {
        if (coupon.UsageLimit.HasValue && coupon.UsedCount >= coupon.UsageLimit.Value)
            return $"Usage limit reached ({coupon.UsedCount}/{coupon.UsageLimit.Value})";

        if (coupon.ExpiresAt.HasValue && coupon.ExpiresAt.Value <= now)
            return $"Ended / Expired on {coupon.ExpiresAt.Value:yyyy-MM-dd}";

        return null;
    }

    private static string NormalizeCode(string? code) =>
        string.IsNullOrWhiteSpace(code) ? string.Empty : code.Trim().ToUpperInvariant();

    private static CouponVM ToVM(Coupon coupon, DateTime now) => new()
    {
        Id = coupon.Id,
        Code = coupon.Code,
        DiscountType = coupon.DiscountType,
        DiscountValue = coupon.DiscountValue,
        MinimumOrderAmount = coupon.MinimumOrderAmount,
        MaxDiscountAmount = coupon.MaxDiscountAmount,
        UsageLimit = coupon.UsageLimit,
        UsedCount = coupon.UsedCount,
        ExpiresAt = coupon.ExpiresAt,
        IsActive = coupon.IsActive,
        IsExhausted = IsCouponExhausted(coupon, now),
        ExhaustedReason = BuildExhaustedReason(coupon, now),
        CreateDate = coupon.CreateDate
    };
}
