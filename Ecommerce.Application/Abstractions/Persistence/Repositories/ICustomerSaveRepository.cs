using Ecommerce.Domain.Entities;

namespace Ecommerce.Application.Abstractions.Persistence.Repositories;

public interface ICustomerSaveRepository : IRepository<CustomerSave>
{
    Task<CustomerSave?> GetWithItemsAsync(int id, string userId, CancellationToken cancellationToken = default);
    Task<List<CustomerSave>> GetListWithItemsAsync(string userId, CancellationToken cancellationToken = default);
}
