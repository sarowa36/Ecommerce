using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Models;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.DTOs.Payments;
using Ecommerce.Domain.Entities;
using Iyzipay;
using Iyzipay.Model;
using Iyzipay.Request;
using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Configuration;
using Newtonsoft.Json;
using System.Globalization;
using System.Security.Cryptography;
using System.Text;

namespace Ecommerce.Infrastructure.Services;

public class IyziPayService : IPaymentService
{
    private readonly Options _options;
    private readonly IServiceErrorContainer _errorContainer;
    private readonly IHttpContextAccessor _httpContextAccessor;
    private readonly ICitiesAndDistrictsProvider _citiesAndDistricts;
    private readonly IConfiguration _configuration;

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
        _configuration = configuration;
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

        var publicOrigin = ResolvePublicOrigin();
        var grossBasketPrice = order.TotalPrice + order.ShippingFee;

        var request = new CreateCheckoutFormInitializeRequest
        {
            Locale = Locale.TR.ToString(),
            Price = grossBasketPrice.ToString(CultureInfo.GetCultureInfo("en-US")),
            PaidPrice = order.PaidPrice.ToString(CultureInfo.GetCultureInfo("en-US")),
            Currency = Currency.TRY.ToString(),
            BasketId = order.Id.ToString(),
            PaymentGroup = PaymentGroup.PRODUCT.ToString(),
            CallbackUrl = $"{publicOrigin}/api/User/Payment/callback",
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

        if (order.ShippingFee > 0m)
        {
            request.BasketItems.Add(new BasketItem
            {
                Id = $"SHIP-{order.Id}",
                Name = "Shipping Fee",
                ItemType = BasketItemType.PHYSICAL.ToString(),
                Category1 = "Shipping",
                Price = order.ShippingFee.ToString(CultureInfo.GetCultureInfo("en-US"))
            });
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
            ErrorMessage = checkoutFormInitialize.ErrorMessage,
            ErrorCode = checkoutFormInitialize.ErrorCode,
            ErrorGroup = checkoutFormInitialize.ErrorGroup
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
            PaymentId = retrieved.PaymentId,
            PaymentStatus = retrieved.PaymentStatus,
            Status = retrieved.Status,
            ErrorMessage = retrieved.ErrorMessage,
            ErrorCode = retrieved.ErrorCode,
            ErrorGroup = retrieved.ErrorGroup,
            RawJson = JsonConvert.SerializeObject(retrieved)
        });
    }

    public Task<PaymentOperationResult> RefundOrderAsync(OrderRefund orderRefund)
    {
        var paymentId = !string.IsNullOrWhiteSpace(orderRefund.Order.PaymentId)
            ? orderRefund.Order.PaymentId
            : ExtractPaymentId(orderRefund.Order.PaymentResult);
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
        var paymentId = !string.IsNullOrWhiteSpace(order.PaymentId)
            ? order.PaymentId
            : ExtractPaymentId(order.PaymentResult);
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
        var paymentId = !string.IsNullOrWhiteSpace(order.PaymentId)
            ? order.PaymentId
            : ExtractPaymentId(order.PaymentResult);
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
        var paymentId = !string.IsNullOrWhiteSpace(order.PaymentId)
            ? order.PaymentId
            : ExtractPaymentId(order.PaymentResult);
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

    public bool VerifyWebhookSignature(IyziWebhookDTO payload, string? signatureHeader)
    {
        if (string.IsNullOrWhiteSpace(signatureHeader) || string.IsNullOrWhiteSpace(_options.SecretKey))
            return false;

        var providedBytes = Encoding.UTF8.GetBytes(signatureHeader.Trim().ToLowerInvariant());
        var keyBytes = Encoding.UTF8.GetBytes(_options.SecretKey);

        // Iyzipay V3 CheckoutForm / HPP signature formats:
        var checkoutFormMessage = string.Concat(
            _options.SecretKey,
            payload.IyziEventType ?? string.Empty,
            payload.IyziPaymentId ?? string.Empty,
            payload.Token ?? string.Empty,
            payload.PaymentConversationId ?? string.Empty,
            payload.Status ?? string.Empty);

        var tokenOnlyMessage = string.Concat(
            _options.SecretKey,
            payload.IyziEventType ?? string.Empty,
            payload.Token ?? string.Empty,
            payload.PaymentConversationId ?? string.Empty,
            payload.Status ?? string.Empty);

        return MatchesHmacHex(keyBytes, checkoutFormMessage, providedBytes)
               || MatchesHmacHex(keyBytes, tokenOnlyMessage, providedBytes);
    }

    private static bool MatchesHmacHex(byte[] keyBytes, string message, byte[] providedLowerHexBytes)
    {
        var hash = HMACSHA256.HashData(keyBytes, Encoding.UTF8.GetBytes(message));
        var expectedLowerHexBytes = Encoding.UTF8.GetBytes(Convert.ToHexString(hash).ToLowerInvariant());
        return providedLowerHexBytes.Length == expectedLowerHexBytes.Length
               && CryptographicOperations.FixedTimeEquals(providedLowerHexBytes, expectedLowerHexBytes);
    }

    private string ResolvePublicOrigin()
    {
        var configured = _configuration["App:PublicBaseUrl"]?.Trim();
        if (!string.IsNullOrEmpty(configured)
            && Uri.TryCreate(configured, UriKind.Absolute, out var publicUri)
            && (publicUri.Scheme == Uri.UriSchemeHttps || publicUri.Scheme == Uri.UriSchemeHttp))
        {
            return configured.TrimEnd('/');
        }

        var req = HttpContext?.Request;
        if (req != null)
        {
            var hostName = req.Host.Host;
            if (string.Equals(hostName, "localhost", StringComparison.OrdinalIgnoreCase)
                || string.Equals(hostName, "127.0.0.1", StringComparison.Ordinal)
                || string.Equals(hostName, "::1", StringComparison.Ordinal))
            {
                var scheme = req.Scheme is "https" or "http" ? req.Scheme : "https";
                return req.Host.Port.HasValue
                    ? $"{scheme}://{hostName}:{req.Host.Port.Value}"
                    : $"{scheme}://{hostName}";
            }
        }

        return "https://localhost:7121";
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
