using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.DTOs.Coupons;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Areas.Admin.Controllers;

// TODO: Add [Authorize(Roles = "Admin")] before production deployment.
[Area("Admin")]
public class CouponController : Controller
{
    private readonly ICouponService _couponService;
    private readonly IServiceErrorContainer _errorContainer;
    private readonly IValidator<CreateCouponDTO> _createValidator;

    public CouponController(
        ICouponService couponService,
        IServiceErrorContainer errorContainer,
        IValidator<CreateCouponDTO> createValidator)
    {
        _couponService = couponService;
        _errorContainer = errorContainer;
        _createValidator = createValidator;
    }

    public async Task<IActionResult> GetList(bool exhausted = false, int page = 1, int pageSize = 20)
    {
        var paged = await _couponService.GetPagedAsync(exhausted, page, pageSize);
        return Ok(paged);
    }

    [HttpPost]
    public async Task<IActionResult> Create(CreateCouponDTO model)
    {
        _errorContainer.BindValidation(await _createValidator.ValidateAsync(model));
        var created = await _errorContainer.ExecuteAsync(() => _couponService.CreateAsync(model));
        return _errorContainer.IsSuccess ? Ok(created) : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> ToggleActive(int id)
    {
        var updated = await _errorContainer.ExecuteAsync(() => _couponService.ToggleActiveAsync(id));
        return _errorContainer.IsSuccess ? Ok(updated) : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> EndEarly(int id)
    {
        var updated = await _errorContainer.ExecuteAsync(() => _couponService.EndEarlyAsync(id));
        return _errorContainer.IsSuccess ? Ok(updated) : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> Delete(int id)
    {
        await _errorContainer.ExecuteAsync(() => _couponService.DeleteAsync(id));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }
}
