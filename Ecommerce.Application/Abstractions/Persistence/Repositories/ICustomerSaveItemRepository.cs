using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Abstractions.Persistence.Repositories;

public interface ICustomerSaveItemRepository : IRepository<CustomerSaveItem>
{
    Task<CustomerSaveItem?> GetByUserSaveAndProductAsync(string userId, int saveId, int productId, CancellationToken cancellationToken = default);
}
