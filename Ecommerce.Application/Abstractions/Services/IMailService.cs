using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Abstractions.Services;

public interface IMailService
{
    Task SendConfirmationMailAsync(ApplicationUser user, string token);
    Task SendApprovedOrderMailAsync(string to, Order order);
    Task SendPasswordResetMailAsync(ApplicationUser user, string token);
}
