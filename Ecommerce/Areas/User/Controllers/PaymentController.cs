using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Models;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.DTOs.Payments;
using Ecommerce.Domain.Enums;
using Ecommerce.Extensions;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Ecommerce.Areas.User.Controllers;

[Area("User")]
public class PaymentController : Controller
{
    private readonly IPaymentService _paymentService;
    private readonly IShoppingCartService _shoppingCartService;
    private readonly IIdentityService _identityService;
    private readonly IServiceErrorContainer _errorContainer;
    private readonly IOrderService _orderService;
    private readonly IUserAddressService _userAddressService;
    private readonly IValidator<StartPaymentDTO> _startPaymentValidator;

    public PaymentController(
        IPaymentService paymentService,
        IShoppingCartService shoppingCartService,
        IIdentityService identityService,
        IServiceErrorContainer errorContainer,
        IOrderService orderService,
        IUserAddressService userAddressService,
        IValidator<StartPaymentDTO> startPaymentValidator)
    {
        _paymentService = paymentService;
        _shoppingCartService = shoppingCartService;
        _identityService = identityService;
        _errorContainer = errorContainer;
        _orderService = orderService;
        _userAddressService = userAddressService;
        _startPaymentValidator = startPaymentValidator;
    }

    [HttpPost]
    [Authorize(Roles = "User")]
    public async Task<IActionResult> StartPayment(StartPaymentDTO model)
    {
        _errorContainer.BindValidation(await _startPaymentValidator.ValidateAsync(model));

        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());
        var shoppingCartItems = await _errorContainer.ExecuteAsync(() => _shoppingCartService.GetListAsync(user!));
        var address = await _errorContainer.ExecuteAsync(() => _userAddressService.GetAsync(user!, model.SelectedAddressId));
        var order = await _errorContainer.ExecuteAsync(() => _orderService.CreateOrderAsync(user!, shoppingCartItems!, address!, model.TargetName, model.TargetPhone));
        var paymentRequest = await _errorContainer.ExecuteAsync(() => _paymentService.StartPaymentAsync(order!, user!));

        return _errorContainer.IsSuccess
            ? Ok(new { redirect = paymentRequest?.PaymentPageUrl })
            : BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    public async Task<IActionResult> Callback(PaymentCallbackRequest val)
    {
        var result = await _errorContainer.ExecuteAsync(() => _paymentService.ProcessPaymentAsync(val));
        var order = await _errorContainer.ExecuteAsync(() => _orderService.UpdateOrderFromPaymentCallbackAsync(result!));
        await _errorContainer.ExecuteAsync(() => _shoppingCartService.SetEmptyToCartAsync(order!.UserId));

        if (_errorContainer.IsSuccess)
            return Redirect("/User/Orders?CurrentOrder=" + result?.BasketId);

        return Content(
            string.Join("<br>", _errorContainer.Errors.Select(x => $"{x.Key} => {x.Value}\n")),
            "text/html");
    }

    [HttpPost]
    public async Task<IActionResult> WebHook([FromBody] IyziWebhookDTO model)
    {
        var requestObject = await HttpContext.Request.GetAsSerializableObjectAsync(model);
        await _errorContainer.ExecuteAsync(() =>
            _orderService.UpdateOrderStatusAsync(
                model.Token,
                model.Status == "SUCCESS" ? OrderStatus.WaitingApprove : OrderStatus.PaymentFail,
                requestObject));

        return Ok();
    }
}
