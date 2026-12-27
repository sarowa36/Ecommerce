using Ecommerce.Application.DTOs.Coupons;
using Ecommerce.Domain.Enums;
using FluentValidation;

namespace Ecommerce.Application.Validators;

public class CreateCouponDTOValidator : AbstractValidator<CreateCouponDTO>
{
    public CreateCouponDTOValidator()
    {
        RuleFor(x => x.Code)
            .Must(v => !string.IsNullOrWhiteSpace(v) && v.Trim().Length is >= 3 and <= 24)
            .WithMessage("Coupon code must be between 3 and 24 characters.")
            .Matches("^[A-Za-z0-9_-]+$")
            .WithMessage("Coupon code may only contain letters, numbers, hyphens, and underscores.");

        RuleFor(x => x.DiscountValue)
            .GreaterThan(0)
            .WithMessage("Discount value must be greater than 0.");

        RuleFor(x => x.DiscountValue)
            .LessThanOrEqualTo(95)
            .When(x => x.DiscountType == CouponDiscountType.Percentage)
            .WithMessage("Percentage discount cannot exceed 95%.");

        RuleFor(x => x.MinimumOrderAmount)
            .GreaterThanOrEqualTo(0)
            .When(x => x.MinimumOrderAmount.HasValue)
            .WithMessage("Minimum order amount cannot be negative.");

        RuleFor(x => x.MaxDiscountAmount)
            .GreaterThan(0)
            .When(x => x.MaxDiscountAmount.HasValue)
            .WithMessage("Maximum discount cap must be greater than 0.");

        RuleFor(x => x.UsageLimit)
            .GreaterThan(0)
            .When(x => x.UsageLimit.HasValue)
            .WithMessage("Usage limit must be at least 1.");
    }
}
