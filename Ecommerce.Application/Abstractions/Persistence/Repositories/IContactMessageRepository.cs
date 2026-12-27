using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Abstractions.Persistence.Repositories;

public interface IContactMessageRepository : IRepository<ContactMessage>
{
    Task<(List<ContactMessage> Items, int TotalCount, int UnreadCount)> GetPagedOrderedAsync(
        int skip,
        int take,
        CancellationToken cancellationToken = default);
}
