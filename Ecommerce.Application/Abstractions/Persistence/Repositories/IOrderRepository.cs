using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Enums;

namespace Ecommerce.Application.Abstractions.Persistence.Repositories;

public interface IOrderRepository : IRepository<Order>
{
    Task<Order?> GetByIdWithItemsAsync(int id, bool includeUser = false, CancellationToken cancellationToken = default);
    Task<Order?> GetUserOrderWithItemsAsync(string userId, int id, CancellationToken cancellationToken = default);
    Task<List<Order>> GetUserOrdersWithItemsAsync(string userId, int? index = null, int? count = null, CancellationToken cancellationToken = default);
    Task<List<Order>> GetAllOrdersWithItemsAsync(OrderStatus? orderStatus, int? index = null, int? count = null, CancellationToken cancellationToken = default);
    Task<bool> HasUserDeliveredProductAsync(string userId, int productId, CancellationToken cancellationToken = default);
}
