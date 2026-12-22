using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.DTOs.OrderRefunds;
using Ecommerce.Application.Mappings;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Areas.User.Controllers;

/// <summary>
/// I shelved refund service for a while
/// </summary>
[Area("User")]
[Authorize(Roles = "User")]
[NonController]
public class OrderRefundController : Controller
{
    private readonly IServiceErrorContainer _errorContainer;
    private readonly IOrderRefundService _orderRefundService;
    private readonly IIdentityService _identityService;
    private readonly IValidator<CreateOrderRefundDTO> _createValidator;

    public OrderRefundController(
        IServiceErrorContainer errorContainer,
        IOrderRefundService orderRefundService,
        IIdentityService identityService,
        IValidator<CreateOrderRefundDTO> createValidator)
    {
        _errorContainer = errorContainer;
        _orderRefundService = orderRefundService;
        _identityService = identityService;
        _createValidator = createValidator;
    }

    [HttpPost]
    public async Task<IActionResult> CreateRefund(CreateOrderRefundDTO model)
    {
        _errorContainer.BindValidation(await _createValidator.ValidateAsync(model));
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());
        await _errorContainer.ExecuteAsync(() => _orderRefundService.CreateRefundAsync(model, user!.Id));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    public async Task<IActionResult> GetList()
    {
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());
        var orderRefunds = await _errorContainer.ExecuteAsync(() => _orderRefundService.GetUserRefundsAsync(user!.Id));
        return _errorContainer.IsSuccess
            ? Ok(orderRefunds!.Select(x => x.ToUserVM()).ToList())
            : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> CancelRefund(int id)
    {
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());
        await _errorContainer.ExecuteAsync(() => _orderRefundService.CancelRefundAsync(id, user!.Id));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }
}
