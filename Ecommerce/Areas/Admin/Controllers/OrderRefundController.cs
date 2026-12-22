using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.DTOs.OrderRefunds;
using Ecommerce.Application.Mappings;
using FluentValidation;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Areas.Admin.Controllers;

// TODO: Add [Authorize(Roles = "Admin")] before production deployment.
[Area("Admin")]
public class OrderRefundController : Controller
{
    private readonly IServiceErrorContainer _errorContainer;
    private readonly IOrderRefundService _orderRefundService;
    private readonly IValidator<OrderRefundApproveDTO> _approveValidator;

    public OrderRefundController(
        IServiceErrorContainer errorContainer,
        IOrderRefundService orderRefundService,
        IValidator<OrderRefundApproveDTO> approveValidator)
    {
        _errorContainer = errorContainer;
        _orderRefundService = orderRefundService;
        _approveValidator = approveValidator;
    }

    public async Task<IActionResult> GetList()
    {
        var refunds = await _orderRefundService.GetAllRefundsAsync();
        return Ok(refunds.Select(x => x.ToAdminVM()).ToList());
    }

    [HttpPost]
    public async Task<IActionResult> Ignore(int id)
    {
        await _errorContainer.ExecuteAsync(() => _orderRefundService.IgnoreRefundAsync(id));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> Approve(OrderRefundApproveDTO model)
    {
        _errorContainer.BindValidation(await _approveValidator.ValidateAsync(model));
        await _errorContainer.ExecuteAsync(() => _orderRefundService.ApproveRefundAsync(model.Id, model.CargoCode));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> Accept(int id)
    {
        await _errorContainer.ExecuteAsync(() => _orderRefundService.AcceptRefundWithPaymentAsync(id));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateSellerMessage(int id, string message)
    {
        await _errorContainer.ExecuteAsync(() => _orderRefundService.UpdateSellerMessageAsync(id, message));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }
}
