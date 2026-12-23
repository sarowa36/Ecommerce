using Ecommerce.Application.DTOs.Contact;
using Ecommerce.Application.ViewModels.Contact;

namespace Ecommerce.Application.Abstractions.Services;

public interface IContactService
{
    Task SendAsync(CreateContactMessageDTO model);
    Task<List<ContactMessageVM>> GetAllAsync();
    Task MarkAsReadAsync(int id);
    Task DeleteAsync(int id);
}
