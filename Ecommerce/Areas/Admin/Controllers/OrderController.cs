using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.Mappings;
using Ecommerce.Domain.Enums;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Areas.Admin.Controllers;

// TODO: Add [Authorize(Roles = "Admin")] before production deployment.
[Area("Admin")]
public class OrderController : Controller
{
    private readonly IOrderService _orderService;
    private readonly IServiceErrorContainer _errorContainer;
    private readonly IMailService _mailService;
    private readonly ILogger<OrderController> _logger;

    public OrderController(
        IOrderService orderService,
        IServiceErrorContainer errorContainer,
        IMailService mailService,
        ILogger<OrderController> logger)
    {
        _orderService = orderService;
        _errorContainer = errorContainer;
        _mailService = mailService;
        _logger = logger;
    }

    public async Task<IActionResult> GetList(OrderStatus? orderStatus, int index = 0, int count = 20)
    {
        var safeCount = Math.Clamp(count, 1, 50);
        var orders = await _errorContainer.ExecuteAsync(() => _orderService.GetAllOrdersAsync(orderStatus, index, safeCount));
        var orderCount = await _errorContainer.ExecuteAsync(() => _orderService.GetAllOrdersCountAsync(orderStatus));
        return _errorContainer.IsSuccess
            ? Ok(new { values = orders!.Select(x => x.ToAdminOrderVM()).ToList(), count = orderCount })
            : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> Accept(int id)
    {
        var order = await _errorContainer.ExecuteAsync(() => _orderService.AcceptAsync(id));
        if (_errorContainer.IsSuccess && order?.User?.Email != null)
        {
            try
            {
                await _mailService.SendApprovedOrderMailAsync(order.User.Email, order);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Order #{OrderId} was accepted, but sending approval email failed.", id);
            }
        }
        return _errorContainer.IsSuccess ? Ok(order?.ToAdminOrderVM()) : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> Ignore(int id)
    {
        var order = await _errorContainer.ExecuteAsync(() => _orderService.IgnoreWithRefundAsync(id));
        return _errorContainer.IsSuccess ? Ok(order?.ToAdminOrderVM()) : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> SendToCargo(int id, string cargoCode)
    {
        var order = await _errorContainer.ExecuteAsync(() => _orderService.SendToCargoAsync(id, cargoCode));
        if (_errorContainer.IsSuccess && order?.User?.Email != null)
        {
            try
            {
                await _mailService.SendOrderShippedMailAsync(order.User.Email, order);
            }
            catch (Exception ex)
            {
                _logger.LogWarning(ex, "Order #{OrderId} was marked as shipped, but sending cargo email failed.", id);
            }
        }
        return _errorContainer.IsSuccess ? Ok(order?.ToAdminOrderVM()) : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> Delivered(int id)
    {
        var order = await _errorContainer.ExecuteAsync(() => _orderService.DeliveredAsync(id));
        return _errorContainer.IsSuccess ? Ok(order?.ToAdminOrderVM()) : BadRequest(_errorContainer.Errors);
    }
}
