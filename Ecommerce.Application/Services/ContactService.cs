using Ecommerce.Application.Abstractions.Persistence;
using Ecommerce.Application.Abstractions.Persistence.Repositories;
using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.DTOs.Contact;
using Ecommerce.Application.Mappings;
using Ecommerce.Application.ViewModels.Contact;
using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Services;

public class ContactService : IContactService
{
    private readonly IContactMessageRepository _contactRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IServiceErrorContainer _errorContainer;

    public ContactService(
        IContactMessageRepository contactRepository,
        IUnitOfWork unitOfWork,
        IServiceErrorContainer errorContainer)
    {
        _contactRepository = contactRepository;
        _unitOfWork = unitOfWork;
        _errorContainer = errorContainer;
    }

    public async Task SendAsync(CreateContactMessageDTO model)
    {
        var entity = new ContactMessage
        {
            Name = model.Name.Trim(),
            Surname = model.Surname.Trim(),
            Phone = model.Phone?.Trim() ?? string.Empty,
            Email = model.Email.Trim(),
            Subject = model.Subject.Trim(),
            Message = model.Message.Trim(),
            IsRead = false
        };

        await _contactRepository.AddAsync(entity);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<(List<ContactMessageVM> Values, int TotalCount, int UnreadCount)> GetPagedAsync(int page = 1, int pageSize = 20)
    {
        var safePage = Math.Max(1, page);
        var safeSize = Math.Clamp(pageSize, 1, 100);
        var (items, totalCount, unreadCount) = await _contactRepository.GetPagedOrderedAsync(
            (safePage - 1) * safeSize,
            safeSize);

        return (items.Select(x => x.ToVM()).ToList(), totalCount, unreadCount);
    }

    public async Task MarkAsReadAsync(int id)
    {
        var message = await _contactRepository.GetByIdAsync(id);
        if (message == null)
        {
            _errorContainer.AddModelOnlyError("Message not found.");
            return;
        }

        message.IsRead = true;
        _contactRepository.Update(message);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var removed = await _contactRepository.RemoveByIdAsync(id);
        if (!removed)
        {
            _errorContainer.AddModelOnlyError("Message not found.");
            return;
        }

        await _unitOfWork.SaveChangesAsync();
    }
}
