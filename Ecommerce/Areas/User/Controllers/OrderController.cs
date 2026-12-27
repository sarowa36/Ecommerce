using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.Mappings;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Areas.User.Controllers;

[Area("User")]
[Authorize(Roles = "User")]
public class OrderController : Controller
{
    private readonly IOrderService _orderService;
    private readonly IServiceErrorContainer _errorContainer;
    private readonly IIdentityService _identityService;

    public OrderController(
        IOrderService orderService,
        IIdentityService identityService,
        IServiceErrorContainer errorContainer)
    {
        _orderService = orderService;
        _identityService = identityService;
        _errorContainer = errorContainer;
    }

    public async Task<IActionResult> GetList(int index = 0, int count = 20)
    {
        var safeCount = Math.Clamp(count, 1, 50);
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());
        var orders = await _errorContainer.ExecuteAsync(() => _orderService.GetUserOrdersAsync(user!, index, safeCount));
        var orderCount = await _errorContainer.ExecuteAsync(() => _orderService.GetUserOrderCountAsync(user!));
        return _errorContainer.IsSuccess
            ? Ok(new { values = orders!.Select(x => x.ToUserOrderVM()).ToList(), count = orderCount })
            : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> Cancel(int orderId)
    {
        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());
        await _errorContainer.ExecuteAsync(() => _orderService.CancelByUserWithRefundAsync(orderId, user!.Id));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }
}
