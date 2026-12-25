using Ecommerce.Application.Abstractions.Persistence;
using Ecommerce.Application.Abstractions.Persistence.Repositories;
using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Models;
using Ecommerce.Application.Common.Results;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Enums;

namespace Ecommerce.Application.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPaymentService _paymentService;
    private readonly IServiceErrorContainer _errorContainer;

    public OrderService(
        IOrderRepository orderRepository,
        IUnitOfWork unitOfWork,
        IPaymentService paymentService,
        IServiceErrorContainer errorContainer)
    {
        _orderRepository = orderRepository;
        _unitOfWork = unitOfWork;
        _paymentService = paymentService;
        _errorContainer = errorContainer;
    }

    public async Task<Order?> CreateOrderAsync(
        ApplicationUser user,
        List<ShoppingCartItem> cartItems,
        UserAddress address,
        string targetName,
        string targetPhone)
    {
        if (cartItems is not { Count: > 0 })
        {
            _errorContainer.AddModelOnlyError("Cart is empty");
            return null;
        }

        var order = new Order
        {
            OrderItems = cartItems.Select(x => new OrderItem
            {
                Price = x.Product.Price,
                Quantity = x.Quantity,
                RefundableQuantity = x.Quantity,
                ProductId = x.ProductId,
                Product = x.Product,
                ProductImage = x.Product.Images.FirstOrDefault() ?? string.Empty,
                ProductName = x.Product.Name,
                Variation = x.Variation
            }).ToList(),
            TotalPrice = cartItems.Sum(x => x.Quantity * x.Product.Price),
            PaidPrice = cartItems.Sum(x => x.Quantity * x.Product.Price),
            User = user,
            UserId = user.Id,
            Address = address,
            TargetPhone = targetPhone,
            TargetName = targetName
        };

        await _orderRepository.AddAsync(order);
        await _unitOfWork.SaveChangesAsync();
        return order;
    }

    public async Task SetOrderTokenAsync(Order order, string token)
    {
        order.Token = token;
        _orderRepository.Update(order);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task DeleteDraftOrderAsync(Order order)
    {
        if (order.OrderStatus != OrderStatus.PaymentFail || order.PaymentResult != null)
            return;

        _orderRepository.Remove(order);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<Order?> UpdateOrderFromPaymentCallbackAsync(PaymentCallbackResult checkoutForm)
    {
        if (!int.TryParse(checkoutForm.BasketId, out var orderId))
        {
            _errorContainer.AddModelOnlyError("Timed out request");
            return null;
        }

        var order = await _orderRepository.GetByIdAsync(orderId);
        if (order == null || order.PaymentResult != null)
        {
            _errorContainer.AddModelOnlyError("Timed out request");
            return null;
        }

        if (!string.IsNullOrEmpty(order.Token)
            && !string.Equals(order.Token, checkoutForm.Token, StringComparison.Ordinal))
        {
            _errorContainer.AddModelOnlyError("Invalid payment token");
            return null;
        }

        order.PaymentResult = checkoutForm.RawJson;
        order.Token = checkoutForm.Token;
        order.OrderStatus = checkoutForm.PaymentStatus == "SUCCESS"
            && string.Equals(checkoutForm.Status, "success", StringComparison.OrdinalIgnoreCase)
            ? OrderStatus.WaitingApprove
            : OrderStatus.PaymentFail;

        _orderRepository.Update(order);
        await _unitOfWork.SaveChangesAsync();
        return order;
    }

    public async Task<Order?> ProcessWebhookPaymentAsync(PaymentCallbackResult checkoutForm, object? requestValue)
    {
        Order? order = null;
        if (!string.IsNullOrWhiteSpace(checkoutForm.Token))
            order = await _orderRepository.FirstOrDefaultAsync(x => x.Token == checkoutForm.Token);

        if (order == null && int.TryParse(checkoutForm.BasketId, out var basketOrderId))
            order = await _orderRepository.GetByIdAsync(basketOrderId);

        if (order == null)
        {
            _errorContainer.AddError("token", "There is no order with this token");
            return null;
        }

        if (requestValue != null)
            order.WebhookRequests.Add(requestValue);

        // Only allow transitioning an unpaid/failed draft order; never regress an already approved/shipped/delivered/cancelled order.
        var isPaid = checkoutForm.PaymentStatus == "SUCCESS"
            && string.Equals(checkoutForm.Status, "success", StringComparison.OrdinalIgnoreCase);

        Order? transitionedToPaid = null;
        if (order.OrderStatus == OrderStatus.PaymentFail && isPaid)
        {
            order.OrderStatus = OrderStatus.WaitingApprove;
            order.Token ??= checkoutForm.Token;
            order.PaymentResult ??= checkoutForm.RawJson;
            transitionedToPaid = order;
        }

        _orderRepository.Update(order);
        await _unitOfWork.SaveChangesAsync();
        return transitionedToPaid;
    }

    public async Task UpdateOrderStatusAsync(string token, OrderStatus orderStatus, object? requestValue)
    {
        var order = await _orderRepository.FirstOrDefaultAsync(x => x.Token == token);
        if (order == null)
        {
            _errorContainer.AddError("token", "There is no order with this token");
            return;
        }

        if (order.OrderStatus == OrderStatus.PaymentFail && orderStatus == OrderStatus.WaitingApprove)
            order.OrderStatus = OrderStatus.WaitingApprove;

        if (requestValue != null)
            order.WebhookRequests.Add(requestValue);

        _orderRepository.Update(order);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<Order?> GetUserOrderAsync(ApplicationUser user, int id)
    {
        var order = await _orderRepository.GetUserOrderWithItemsAsync(user.Id, id);
        if (order == null)
            _errorContainer.AddModelOnlyError("Order doesnt exist");

        return order;
    }

    public async Task<List<Order>> GetUserOrdersAsync(ApplicationUser user, int? index = null, int? count = null)
    {
        return await _orderRepository.GetUserOrdersWithItemsAsync(user.Id, index, count);
    }

    public async Task<int> GetUserOrderCountAsync(ApplicationUser user)
    {
        return await _orderRepository.CountAsync(x => x.UserId == user.Id && x.OrderStatus != OrderStatus.PaymentFail);
    }

    public async Task<Order?> GetOrderAsync(int id)
    {
        var order = await _orderRepository.GetByIdWithItemsAsync(id);
        if (order == null)
            _errorContainer.AddModelOnlyError("Order doesnt exist");

        return order;
    }

    public async Task<List<Order>> GetAllOrdersAsync(OrderStatus? orderStatus, int? index = null, int? count = null)
    {
        return await _orderRepository.GetAllOrdersWithItemsAsync(orderStatus, index, count);
    }

    public async Task<int> GetAllOrdersCountAsync(OrderStatus? orderStatus = null)
    {
        return orderStatus.HasValue
            ? await _orderRepository.CountAsync(x => x.OrderStatus == orderStatus.Value)
            : await _orderRepository.CountAsync();
    }

    public async Task<Order?> AcceptAsync(int orderId)
    {
        var order = await _orderRepository.GetByIdWithItemsAsync(orderId, includeUser: true);
        if (order == null || order.OrderStatus != OrderStatus.WaitingApprove)
        {
            _errorContainer.AddModelOnlyError("Order Not Exist");
            return null;
        }

        order.OrderStatus = OrderStatus.ApprovedAndPreparing;
        _orderRepository.Update(order);
        await _unitOfWork.SaveChangesAsync();
        return order;
    }

    public async Task<Order?> SendToCargoAsync(int orderId, string cargoCode)
    {
        var order = await _orderRepository.GetByIdWithItemsAsync(orderId);
        if (order == null || order.OrderStatus != OrderStatus.ApprovedAndPreparing)
        {
            _errorContainer.AddModelOnlyError("Order Not Exist");
            return null;
        }

        if (string.IsNullOrWhiteSpace(cargoCode) || cargoCode.Length <= 3)
        {
            _errorContainer.AddError("cargoCode", "Cargo Code is not valid");
            return null;
        }

        order.OrderStatus = OrderStatus.OnCargo;
        order.CargoCode = cargoCode;
        _orderRepository.Update(order);
        await _unitOfWork.SaveChangesAsync();
        return order;
    }

    public async Task<Order?> DeliveredAsync(int orderId)
    {
        var order = await _orderRepository.GetByIdWithItemsAsync(orderId);
        if (order == null || order.OrderStatus != OrderStatus.OnCargo)
        {
            _errorContainer.AddModelOnlyError("Order Not Exist");
            return null;
        }

        order.OrderStatus = OrderStatus.Delivered;
        order.DeliveredDate = DateTime.Now;
        _orderRepository.Update(order);
        await _unitOfWork.SaveChangesAsync();
        return order;
    }

    public async Task<Order?> IgnoreWithRefundAsync(int orderId)
    {
        var order = await _orderRepository.GetByIdWithItemsAsync(orderId);
        if (order == null)
        {
            _errorContainer.AddModelOnlyError("Order Not Exist");
            return null;
        }

        if (order.OrderStatus != OrderStatus.WaitingApprove
            && order.OrderStatus != OrderStatus.ApprovedAndPreparing)
        {
            _errorContainer.AddModelOnlyError("Only orders awaiting approval or preparing can be ignored.");
            return null;
        }

        var paymentOp = await _paymentService.CancelOrRefundOrderAsync(order, "Order ignored by seller");
        if (!_errorContainer.IsSuccess || !paymentOp.IsSuccess)
            return null;

        order.OrderStatus = OrderStatus.Ignored;
        _orderRepository.Update(order);
        await _unitOfWork.SaveChangesAsync();
        return order;
    }

    public async Task<Order?> CancelByUserWithRefundAsync(int orderId, string userId)
    {
        var order = await _orderRepository.FirstOrDefaultAsync(x => x.Id == orderId && x.UserId == userId);
        if (order == null)
        {
            _errorContainer.AddModelOnlyError("Order doesnt exist");
            return null;
        }

        if (order.OrderStatus != OrderStatus.WaitingApprove)
        {
            _errorContainer.AddModelOnlyError("Order cant cancel because approved");
            return null;
        }

        var paymentOp = await _paymentService.CancelOrRefundOrderAsync(order, "User based cancellation request");
        if (!_errorContainer.IsSuccess || !paymentOp.IsSuccess)
            return null;

        order.OrderStatus = OrderStatus.Cancelled;
        _orderRepository.Update(order);
        await _unitOfWork.SaveChangesAsync();
        return order;
    }
}
