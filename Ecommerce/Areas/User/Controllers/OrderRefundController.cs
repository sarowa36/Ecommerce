using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.DTOs.OrderRefunds;
using Ecommerce.Application.Mappings;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Areas.User.Controllers;

[Area("User")]
[Authorize(Roles = "User")]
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

    public async Task<IActionResult> GetList(int page = 1, int pageSize = 20)
    {
        var safePage = Math.Max(1, page);
        var safeSize = Math.Clamp(pageSize, 1, 50);
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());
        var orderRefunds = await _errorContainer.ExecuteAsync(() =>
            _orderRefundService.GetUserRefundsAsync(user!.Id, (safePage - 1) * safeSize, safeSize));
        var count = await _errorContainer.ExecuteAsync(() => _orderRefundService.GetUserRefundsCountAsync(user!.Id));
        return _errorContainer.IsSuccess
            ? Ok(new { values = orderRefunds!.Select(x => x.ToUserVM()).ToList(), count })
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
