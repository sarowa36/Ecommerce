using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Abstractions.Persistence.Repositories;

public interface IContactMessageRepository : IRepository<ContactMessage>
{
    Task<List<ContactMessage>> GetAllOrderedAsync(CancellationToken cancellationToken = default);
}
