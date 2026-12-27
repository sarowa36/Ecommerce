using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.DTOs.Coupons;
using Microsoft.AspNetCore.Mvc;
using System.Globalization;

namespace Ecommerce.Areas.Anonym.Controllers;

[Area("Anonym")]
public class CouponController : Controller
{
    private readonly ICouponService _couponService;
    private readonly IServiceErrorContainer _errorContainer;

    public CouponController(
        ICouponService couponService,
        IServiceErrorContainer errorContainer)
    {
        _couponService = couponService;
        _errorContainer = errorContainer;
    }

    public IActionResult PricingConfig()
    {
        return Ok(_couponService.GetPricingConfig());
    }

    [HttpPost]
    [Microsoft.AspNetCore.RateLimiting.EnableRateLimiting("coupon")]
    public async Task<IActionResult> Validate(string? code, string? subtotal)
    {
        decimal parsedSubtotal = 0m;
        if (!string.IsNullOrWhiteSpace(subtotal))
        {
            var normalized = subtotal.Trim().Replace(',', '.');
            decimal.TryParse(normalized, NumberStyles.Number, CultureInfo.InvariantCulture, out parsedSubtotal);
        }

        var result = await _errorContainer.ExecuteAsync(() => _couponService.ValidateAndCalculateAsync(code, parsedSubtotal));
        return _errorContainer.IsSuccess && result != null
            ? Ok(result)
            : BadRequest(_errorContainer.Errors);
    }
}
