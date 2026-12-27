using Ecommerce.Application.Common.Models;
using Ecommerce.Application.DTOs.Payments;
using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Abstractions.Services;

public interface IPaymentService
{
    Task<PaymentInitResult> StartPaymentAsync(Order order, ApplicationUser user);
    Task<PaymentCallbackResult> ProcessPaymentAsync(PaymentCallbackRequest request);
    bool VerifyWebhookSignature(IyziWebhookDTO payload, string? signatureHeader);
    Task<PaymentOperationResult> RefundOrderAsync(OrderRefund orderRefund);
    Task<PaymentOperationResult> RefundOrderAsync(Order order);
    Task<PaymentOperationResult> CancelOrderAsync(Order order, string description = "");
    Task<PaymentOperationResult> CancelOrRefundOrderAsync(Order order, string description = "");
}
