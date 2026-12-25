using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Models;
using Ecommerce.Application.Common.Results;
using Ecommerce.Domain.Entities;
using Iyzipay;
using Iyzipay.Model;
using Iyzipay.Request;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Globalization;

namespace Ecommerce.Infrastructure.Services;

public class IyziPayService : IPaymentService
{
    private readonly Options _options;
    private readonly IServiceErrorContainer _errorContainer;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ICitiesAndDistrictsProvider _citiesAndDistricts;

    private HttpContext? HttpContext => _httpContextAccessor.HttpContext;

    public IyziPayService(
        IServiceErrorContainer errorContainer,
        IHttpContextAccessor httpContextAccessor,
        ICitiesAndDistrictsProvider citiesAndDistricts,
        IConfiguration configuration)
    {
        _errorContainer = errorContainer;
        _httpContextAccessor = httpContextAccessor;
        _citiesAndDistricts = citiesAndDistricts;
        _options = new Options
        {
            ApiKey = configuration["Iyzipay:ApiKey"],
            SecretKey = configuration["Iyzipay:SecretKey"],
            BaseUrl = configuration["Iyzipay:BaseUrl"]
        };
    }

    public Task<PaymentInitResult> StartPaymentAsync(Order order, ApplicationUser user)
    {
        var cityName = order.Address != null ? _citiesAndDistricts.GetCity(order.Address.CityId)?.Name ?? string.Empty : string.Empty;
        var districtName = order.Address != null ? _citiesAndDistricts.GetDistrict(order.Address.DistrictId)?.Name ?? string.Empty : string.Empty;
        var rawZip = order.Address?.Zip?.Trim() ?? string.Empty;
        var zip = rawZip.All(char.IsDigit) && rawZip.Length is > 0 and < 5 ? rawZip.PadLeft(5, '0') : rawZip;
        var detail = order.Address?.Detail ?? string.Empty;
        var fullAddress = $"{cityName}/{districtName} Posta Kodu:{zip} {detail}";

        var scheme = HttpContext?.Request.Scheme ?? "https";
        var host = HttpContext?.Request.Host.ToString() ?? string.Empty;
        var request = new CreateCheckoutFormInitializeRequest
        {
            Locale = Locale.TR.ToString(),
            Price = order.TotalPrice.ToString(CultureInfo.GetCultureInfo("en-US")),
            PaidPrice = order.PaidPrice.ToString(CultureInfo.GetCultureInfo("en-US")),
            Currency = Currency.TRY.ToString(),
            BasketId = order.Id.ToString(),
            PaymentGroup = PaymentGroup.PRODUCT.ToString(),
            CallbackUrl = $"{scheme}://{host}/api/User/Payment/callback",
            EnabledInstallments = new List<int> { 1, 2, 3, 4, 5, 6 },
            Buyer = new Buyer
            {
                Id = order.UserId,
                Name = user.Name,
                Surname = user.Surname,
                GsmNumber = user.PhoneNumber,
                Email = user.Email,
                IdentityNumber = "11111111111",
                RegistrationAddress = fullAddress,
                Ip = GetIp(),
                City = cityName,
                Country = "Turkey",
                ZipCode = zip
            },
            ShippingAddress = new Address
            {
                ContactName = order.TargetName,
                City = cityName,
                Country = "Turkey",
                Description = fullAddress,
                ZipCode = zip
            },
            BillingAddress = new Address
            {
                ContactName = order.TargetName,
                City = cityName,
                Country = "Turkey",
                Description = fullAddress,
                ZipCode = zip
            },
            BasketItems = new List<BasketItem>()
        };

        foreach (var item in order.OrderItems)
        {
            for (int i = 0; i < item.Quantity; i++)
            {
                request.BasketItems.Add(new BasketItem
                {
                    Id = item.Id.ToString(),
                    Name = item.Product?.Name ?? item.ProductName,
                    ItemType = BasketItemType.PHYSICAL.ToString(),
                    Category1 = "Clothes",
                    Price = item.Price.ToString(CultureInfo.GetCultureInfo("en-US"))
                });
            }
        }

        var checkoutFormInitialize = CheckoutFormInitialize.Create(request, _options);
        var isSuccess = string.Equals(checkoutFormInitialize.Status, "success", StringComparison.OrdinalIgnoreCase)
                        && !string.IsNullOrWhiteSpace(checkoutFormInitialize.PaymentPageUrl);

        if (!isSuccess)
        {
            _errorContainer.AddModelOnlyError(
                !string.IsNullOrWhiteSpace(checkoutFormInitialize.ErrorMessage)
                    ? checkoutFormInitialize.ErrorMessage
                    : "Payment initialization failed. Please try again.");
        }

        return Task.FromResult(new PaymentInitResult
        {
            IsSuccess = isSuccess,
            Token = checkoutFormInitialize.Token,
            PaymentPageUrl = checkoutFormInitialize.PaymentPageUrl,
            ErrorMessage = checkoutFormInitialize.ErrorMessage
        });
    }

    public Task<PaymentCallbackResult> ProcessPaymentAsync(PaymentCallbackRequest req)
    {
        var retrieveRequest = new RetrieveCheckoutFormRequest
        {
            Token = req.Token,
            Locale = req.Locale,
            ConversationId = req.ConversationId
        };

        var retrieved = CheckoutForm.Retrieve(retrieveRequest, _options);
        return Task.FromResult(new PaymentCallbackResult
        {
            BasketId = retrieved.BasketId,
            Token = retrieved.Token,
            PaymentStatus = retrieved.PaymentStatus,
            Status = retrieved.Status,
            RawJson = JsonConvert.SerializeObject(retrieved)
        });
    }

    public Task<PaymentOperationResult> RefundOrderAsync(OrderRefund orderRefund)
    {
        var paymentId = ExtractPaymentId(orderRefund.Order.PaymentResult);
        var refundRequest = new CreateAmountBasedRefundRequest
        {
            Locale = Locale.TR.ToString(),
            Ip = GetIp(),
            PaymentId = paymentId,
            Price = orderRefund.TotalRefundAmount.ToString(CultureInfo.GetCultureInfo("en-US"))
        };

        return ExecuteRefund(refundRequest);
    }

    public Task<PaymentOperationResult> RefundOrderAsync(Order order)
    {
        var paymentId = ExtractPaymentId(order.PaymentResult);
        var refundRequest = new CreateAmountBasedRefundRequest
        {
            Locale = Locale.TR.ToString(),
            Ip = GetIp(),
            PaymentId = paymentId,
            Price = order.PaidPrice.ToString(CultureInfo.GetCultureInfo("en-US"))
        };

        return ExecuteRefund(refundRequest);
    }

    public Task<PaymentOperationResult> CancelOrderAsync(Order order, string description = "")
    {
        var paymentId = ExtractPaymentId(order.PaymentResult);
        var cancelRequest = new CreateCancelRequest
        {
            Locale = Locale.TR.ToString(),
            Ip = GetIp(),
            PaymentId = paymentId,
            Description = description
        };

        var cancel = Cancel.Create(cancelRequest, _options);
        var isSuccess = string.Equals(cancel.Status, "success", StringComparison.OrdinalIgnoreCase);
        if (!isSuccess)
            _errorContainer.AddModelOnlyError(cancel.ErrorMessage ?? "Cancel operation failed");

        return Task.FromResult(new PaymentOperationResult
        {
            IsSuccess = isSuccess,
            RawJson = JsonConvert.SerializeObject(cancel),
            ErrorMessage = cancel.ErrorMessage
        });
    }

    public Task<PaymentOperationResult> CancelOrRefundOrderAsync(Order order, string description = "")
    {
        var paymentId = ExtractPaymentId(order.PaymentResult);
        if (string.IsNullOrWhiteSpace(paymentId))
        {
            _errorContainer.AddModelOnlyError("Payment record not found for this order.");
            return Task.FromResult(new PaymentOperationResult { IsSuccess = false, ErrorMessage = "Payment record not found" });
        }

        // Try same-day POS Cancel first if created today; fall back to Refund if bank batch settlement already closed.
        if (order.CreateDate.Date == DateTime.Now.Date)
        {
            var cancelRequest = new CreateCancelRequest
            {
                Locale = Locale.TR.ToString(),
                Ip = GetIp(),
                PaymentId = paymentId,
                Description = description
            };
            var cancel = Cancel.Create(cancelRequest, _options);
            if (string.Equals(cancel.Status, "success", StringComparison.OrdinalIgnoreCase))
            {
                return Task.FromResult(new PaymentOperationResult
                {
                    IsSuccess = true,
                    RawJson = JsonConvert.SerializeObject(cancel)
                });
            }
        }

        var refundRequest = new CreateAmountBasedRefundRequest
        {
            Locale = Locale.TR.ToString(),
            Ip = GetIp(),
            PaymentId = paymentId,
            Price = order.PaidPrice.ToString(CultureInfo.GetCultureInfo("en-US"))
        };

        return ExecuteRefund(refundRequest);
    }

    private Task<PaymentOperationResult> ExecuteRefund(CreateAmountBasedRefundRequest refundRequest)
    {
        var refund = Refund.CreateAmountBasedRefundRequest(refundRequest, _options);
        var isSuccess = string.Equals(refund.Status, "success", StringComparison.OrdinalIgnoreCase);
        if (!isSuccess)
            _errorContainer.AddModelOnlyError(refund.ErrorMessage ?? "Refund operation failed");

        return Task.FromResult(new PaymentOperationResult
        {
            IsSuccess = isSuccess,
            RawJson = JsonConvert.SerializeObject(refund),
            ErrorMessage = refund.ErrorMessage
        });
    }

    private static string? ExtractPaymentId(string? paymentResultJson)
    {
        if (string.IsNullOrWhiteSpace(paymentResultJson))
            return null;

        return JsonConvert.DeserializeObject<CheckoutForm>(paymentResultJson)?.PaymentId;
    }

    private string? GetIp()
    {
        var ip = HttpContext?.Connection.RemoteIpAddress;
        if (ip == null)
            return null;

        if (ip.IsIPv4MappedToIPv6)
            ip = ip.MapToIPv4();

        return ip.ToString();
    }
}
