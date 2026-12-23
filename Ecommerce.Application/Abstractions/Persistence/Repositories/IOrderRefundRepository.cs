using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Enums;

namespace Ecommerce.Application.Abstractions.Persistence.Repositories;

public interface IOrderRefundRepository : IRepository<OrderRefund>
{
    Task<List<OrderRefund>> GetUserRefundsWithItemsAsync(string userId, int? index = null, int? count = null, CancellationToken cancellationToken = default);
    Task<List<OrderRefund>> GetAllRefundsWithItemsAsync(OrderRefundStatus? status = null, int? index = null, int? count = null, CancellationToken cancellationToken = default);
    Task<OrderRefund?> GetByIdWithOrderAsync(int id, CancellationToken cancellationToken = default);
    Task<OrderRefund?> GetByIdWithOrderAndItemsAsync(int id, CancellationToken cancellationToken = default);
    Task<OrderRefund?> GetByIdWithItemsAsync(int id, string? userId = null, CancellationToken cancellationToken = default);
}
