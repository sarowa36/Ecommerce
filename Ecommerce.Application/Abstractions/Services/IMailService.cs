using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Abstractions.Services;

public interface IMailService
{
    Task SendConfirmationMailAsync(ApplicationUser user, string token);
    Task SendApprovedOrderMailAsync(string to, Order order);
    Task SendOrderShippedMailAsync(string to, Order order);
    Task SendRefundStatusMailAsync(string to, OrderRefund refund);
    Task SendPasswordResetMailAsync(ApplicationUser user, string token);
}
