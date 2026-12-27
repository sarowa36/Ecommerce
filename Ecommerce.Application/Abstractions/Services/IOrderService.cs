using Ecommerce.Application.Common.Models;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Enums;

namespace Ecommerce.Application.Abstractions.Services;

public interface IOrderService
{
    Task<Order?> CreateOrderAsync(
        ApplicationUser user,
        List<ShoppingCartItem> cartItems,
        UserAddress address,
        string targetName,
        string targetPhone,
        string? couponCode = null);
    Task SetOrderTokenAsync(Order order, string token);
    Task RecordPaymentInitFailureAsync(Order order, PaymentInitResult initResult);
    Task DeleteDraftOrderAsync(Order order);
    Task<bool> HasOrderWithTokenAsync(string token);
    Task<Order?> UpdateOrderFromPaymentCallbackAsync(PaymentCallbackResult checkoutForm);
    Task<Order?> ProcessWebhookPaymentAsync(PaymentCallbackResult checkoutForm, object? requestValue);
    Task UpdateOrderStatusAsync(string token, OrderStatus orderStatus, object? requestValue);
    Task<Order?> GetUserOrderAsync(ApplicationUser user, int id);
    Task<List<Order>> GetUserOrdersAsync(ApplicationUser user, int? index = null, int? count = null);
    Task<int> GetUserOrderCountAsync(ApplicationUser user);
    Task<Order?> GetOrderAsync(int id);
    Task<List<Order>> GetAllOrdersAsync(OrderStatus? orderStatus, int? index = null, int? count = null);
    Task<int> GetAllOrdersCountAsync(OrderStatus? orderStatus = null);
    Task<Order?> AcceptAsync(int orderId);
    Task<Order?> SendToCargoAsync(int orderId, string cargoCode);
    Task<Order?> DeliveredAsync(int orderId);
    Task<Order?> IgnoreWithRefundAsync(int orderId);
    Task<Order?> CancelByUserWithRefundAsync(int orderId, string userId);
}
