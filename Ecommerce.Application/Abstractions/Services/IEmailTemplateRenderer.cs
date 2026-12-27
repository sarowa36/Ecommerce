using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Abstractions.Services;

public interface IEmailTemplateRenderer
{
    Task<string> RenderConfirmationEmailAsync(string userId, string token);
    Task<string> RenderOrderEmailAsync(Order order);
    Task<string> RenderOrderShippedEmailAsync(Order order);
    Task<string> RenderOrderRefundStatusEmailAsync(OrderRefund refund);
    Task<string> RenderResetPasswordEmailAsync(string userId, string token);
}
