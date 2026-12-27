using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.DTOs.OrderRefunds;
using Ecommerce.Application.Mappings;
using Ecommerce.Domain.Entities;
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
    private readonly IMailService _mailService;
    private readonly ILogger<OrderRefundController> _logger;

    public OrderRefundController(
        IServiceErrorContainer errorContainer,
        IOrderRefundService orderRefundService,
        IValidator<OrderRefundApproveDTO> approveValidator,
        IMailService mailService,
        ILogger<OrderRefundController> logger)
    {
        _errorContainer = errorContainer;
        _orderRefundService = orderRefundService;
        _approveValidator = approveValidator;
        _mailService = mailService;
        _logger = logger;
    }

    public async Task<IActionResult> GetList(Ecommerce.Domain.Enums.OrderRefundStatus? status = null, int page = 1, int pageSize = 20)
    {
        var safePage = Math.Max(1, page);
        var safeSize = Math.Clamp(pageSize, 1, 50);
        var refunds = await _orderRefundService.GetAllRefundsAsync(status, (safePage - 1) * safeSize, safeSize);
        var count = await _orderRefundService.GetAllRefundsCountAsync(status);
        return Ok(new { values = refunds.Select(x => x.ToAdminVM()).ToList(), count });
    }

    [HttpPost]
    public async Task<IActionResult> Ignore(int id)
    {
        var refund = await _errorContainer.ExecuteAsync(() => _orderRefundService.IgnoreRefundAsync(id));
        if (_errorContainer.IsSuccess && refund != null)
            await TrySendRefundEmailAsync(refund);

        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> Approve(OrderRefundApproveDTO model)
    {
        _errorContainer.BindValidation(await _approveValidator.ValidateAsync(model));
        var refund = await _errorContainer.ExecuteAsync(() => _orderRefundService.ApproveRefundAsync(model.Id, model.CargoCode));
        if (_errorContainer.IsSuccess && refund != null)
            await TrySendRefundEmailAsync(refund);

        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> Accept(int id)
    {
        var refund = await _errorContainer.ExecuteAsync(() => _orderRefundService.AcceptRefundWithPaymentAsync(id));
        if (_errorContainer.IsSuccess && refund != null)
            await TrySendRefundEmailAsync(refund);

        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> UpdateSellerMessage(int id, string message)
    {
        await _errorContainer.ExecuteAsync(() => _orderRefundService.UpdateSellerMessageAsync(id, message));
        return _errorContainer.IsSuccess ? Ok() : BadRequest(_errorContainer.Errors);
    }

    private async Task TrySendRefundEmailAsync(OrderRefund refund)
    {
        if (string.IsNullOrWhiteSpace(refund.User?.Email))
            return;

        try
        {
            await _mailService.SendRefundStatusMailAsync(refund.User.Email, refund);
        }
        catch (Exception ex)
        {
            _logger.LogWarning(ex, "Refund #{RefundId} status updated, but sending notification email failed.", refund.Id);
        }
    }
}
