using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Models;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.DTOs.Payments;
using Ecommerce.Domain.Enums;
using Ecommerce.Extensions;
using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.RateLimiting;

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
    private readonly IWebHostEnvironment _environment;

    public PaymentController(
        IPaymentService paymentService,
        IShoppingCartService shoppingCartService,
        IIdentityService identityService,
        IServiceErrorContainer errorContainer,
        IOrderService orderService,
        IUserAddressService userAddressService,
        IValidator<StartPaymentDTO> startPaymentValidator,
        IWebHostEnvironment environment)
    {
        _paymentService = paymentService;
        _shoppingCartService = shoppingCartService;
        _identityService = identityService;
        _errorContainer = errorContainer;
        _orderService = orderService;
        _userAddressService = userAddressService;
        _startPaymentValidator = startPaymentValidator;
        _environment = environment;
    }

    [HttpPost]
    [Authorize(Roles = "User")]
    public async Task<IActionResult> StartPayment(StartPaymentDTO model)
    {
        _errorContainer.BindValidation(await _startPaymentValidator.ValidateAsync(model));

        var user = await _errorContainer.ExecuteAsync(() => _identityService.GetCurrentUserAsync());
        var shoppingCartItems = await _errorContainer.ExecuteAsync(() => _shoppingCartService.GetListAsync(user!));
        var address = await _errorContainer.ExecuteAsync(() => _userAddressService.GetAsync(user!, model.SelectedAddressId));
        var order = await _errorContainer.ExecuteAsync(() => _orderService.CreateOrderAsync(
            user!,
            shoppingCartItems!,
            address!,
            model.TargetName,
            model.TargetPhone,
            model.CouponCode));
        var paymentRequest = await _errorContainer.ExecuteAsync(() => _paymentService.StartPaymentAsync(order!, user!));

        if (_errorContainer.IsSuccess && order != null && paymentRequest != null)
        {
            if (!string.IsNullOrWhiteSpace(paymentRequest.Token))
                await _orderService.SetOrderTokenAsync(order, paymentRequest.Token);

            return Ok(new { redirect = paymentRequest.PaymentPageUrl });
        }

        if (order != null && paymentRequest != null)
        {
            await _orderService.RecordPaymentInitFailureAsync(order, paymentRequest);
        }

        return BadRequest(_errorContainer.Errors);
    }

    [HttpPost]
    [IgnoreAntiforgeryToken]
    public async Task<IActionResult> Callback(PaymentCallbackRequest val)
    {
        var result = await _errorContainer.ExecuteAsync(() => _paymentService.ProcessPaymentAsync(val));
        var order = await _errorContainer.ExecuteAsync(() => _orderService.UpdateOrderFromPaymentCallbackAsync(result!));

        if (_errorContainer.IsSuccess && order != null)
        {
            if (order.OrderStatus == OrderStatus.WaitingApprove)
            {
                await _shoppingCartService.SetEmptyToCartAsync(order.UserId);
                return Redirect("/User/Orders?CurrentOrder=" + order.Id);
            }

            return Redirect("/User/Cart?step=checkout&paymentError=1");
        }

        return Redirect("/User/Cart?step=checkout&paymentError=1");
    }

    [HttpPost]
    [IgnoreAntiforgeryToken]
    [EnableRateLimiting("webhook")]
    public async Task<IActionResult> WebHook([FromBody] IyziWebhookDTO? model)
    {
        if (model == null || string.IsNullOrWhiteSpace(model.Token))
            return BadRequest();

        var signatureHeader = Request.Headers["X-IYZ-SIGNATURE-V3"].FirstOrDefault();
        if (!_environment.IsDevelopment() || !string.IsNullOrWhiteSpace(signatureHeader))
        {
            if (!_paymentService.VerifyWebhookSignature(model, signatureHeader))
                return Unauthorized();
        }

        // Fast local token existence check to prevent unauthenticated outbound Iyzipay API amplification.
        if (!await _orderService.HasOrderWithTokenAsync(model.Token))
            return NotFound();

        var requestObject = await HttpContext.Request.GetAsSerializableObjectAsync(model);
        var retrieved = await _errorContainer.ExecuteAsync(() =>
            _paymentService.ProcessPaymentAsync(new PaymentCallbackRequest { Token = model.Token }));

        if (_errorContainer.IsSuccess && retrieved != null)
        {
            var transitionedOrder = await _errorContainer.ExecuteAsync(() =>
                _orderService.ProcessWebhookPaymentAsync(retrieved, requestObject));

            if (transitionedOrder != null)
                await _shoppingCartService.SetEmptyToCartAsync(transitionedOrder.UserId);
        }

        return Ok();
    }
}
