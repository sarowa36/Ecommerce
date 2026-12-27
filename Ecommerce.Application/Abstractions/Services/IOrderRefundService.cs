using Ecommerce.Application.DTOs.OrderRefunds;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Enums;

namespace Ecommerce.Application.Abstractions.Services;

public interface IOrderRefundService
{
    Task<OrderRefund?> CreateRefundAsync(CreateOrderRefundDTO model, string userId);
    Task<List<OrderRefund>> GetUserRefundsAsync(string userId, int? index = null, int? count = null);
    Task<int> GetUserRefundsCountAsync(string userId);
    Task<List<OrderRefund>> GetAllRefundsAsync(OrderRefundStatus? status = null, int? index = null, int? count = null);
    Task<int> GetAllRefundsCountAsync(OrderRefundStatus? status = null);
    Task<OrderRefund?> GetOrderRefundAsync(int id);
    Task CancelRefundAsync(int id, string userId);
    Task<OrderRefund?> IgnoreRefundAsync(int id);
    Task<OrderRefund?> ApproveRefundAsync(int id, string cargoCode);
    Task<OrderRefund?> AcceptRefundWithPaymentAsync(int id);
    Task UpdateSellerMessageAsync(int id, string message);
}
