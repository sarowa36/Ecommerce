using Ecommerce.Application.DTOs.OrderRefunds;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Enums;

namespace Ecommerce.Application.Abstractions.Services;

public interface IOrderRefundService
{
    Task<OrderRefund?> CreateRefundAsync(CreateOrderRefundDTO model, string userId);
    Task<List<OrderRefund>> GetUserRefundsAsync(string userId, int? index = null, int? count = null);
    Task<List<OrderRefund>> GetAllRefundsAsync(OrderRefundStatus? status = null, int? index = null, int? count = null);
    Task<OrderRefund?> GetOrderRefundAsync(int id);
    Task CancelRefundAsync(int id, string userId);
    Task IgnoreRefundAsync(int id);
    Task ApproveRefundAsync(int id, string cargoCode);
    Task AcceptRefundWithPaymentAsync(int id);
    Task UpdateSellerMessageAsync(int id, string message);
}
