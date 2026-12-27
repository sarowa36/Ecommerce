using Ecommerce.Application.DTOs.Contact;
using Ecommerce.Application.ViewModels.Contact;

namespace Ecommerce.Application.Abstractions.Services;

public interface IContactService
{
    Task SendAsync(CreateContactMessageDTO model);
    Task<(List<ContactMessageVM> Values, int TotalCount, int UnreadCount)> GetPagedAsync(int page = 1, int pageSize = 20);
    Task MarkAsReadAsync(int id);
    Task DeleteAsync(int id);
}
