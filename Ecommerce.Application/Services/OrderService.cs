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

    public async Task UpdateOrderStatusAsync(string token, OrderStatus orderStatus, object? requestValue)
    {
        var order = await _orderRepository.FirstOrDefaultAsync(x => x.Token == token);
        if (order == null)
        {
            _errorContainer.AddError("token", "There is no order with this token");
            return;
        }

        order.OrderStatus = orderStatus;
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
        return await _orderRepository.CountAsync(x => x.UserId == user.Id);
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

    public async Task<int> GetAllOrdersCountAsync()
    {
        return await _orderRepository.CountAsync();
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
        _orderRepository.Update(order);
        await _unitOfWork.SaveChangesAsync();
        return order;
    }

    public async Task<Order?> IgnoreWithRefundAsync(int orderId)
    {
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            var order = await _orderRepository.GetByIdWithItemsAsync(orderId);
            if (order == null)
            {
                _errorContainer.AddModelOnlyError("Order Not Exist");
                await _unitOfWork.RollbackTransactionAsync();
                return null;
            }

            order.OrderStatus = OrderStatus.Ignored;
            _orderRepository.Update(order);
            await _unitOfWork.SaveChangesAsync();

            if (DateTime.Now - order.CreateDate < TimeSpan.FromHours(24))
                await _paymentService.CancelOrderAsync(order);
            else
                await _paymentService.RefundOrderAsync(order);

            if (_errorContainer.IsSuccess)
            {
                await _unitOfWork.CommitTransactionAsync();
                return order;
            }

            await _unitOfWork.RollbackTransactionAsync();
            return null;
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task<Order?> CancelByUserWithRefundAsync(int orderId, string userId)
    {
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            var order = await _orderRepository.FirstOrDefaultAsync(x => x.Id == orderId && x.UserId == userId);
            if (order == null)
            {
                _errorContainer.AddModelOnlyError("Order doesnt exist");
                await _unitOfWork.RollbackTransactionAsync();
                return null;
            }

            if (order.OrderStatus != OrderStatus.WaitingApprove)
            {
                _errorContainer.AddModelOnlyError("Order cant cancel because approved");
                await _unitOfWork.RollbackTransactionAsync();
                return null;
            }

            order.OrderStatus = OrderStatus.Cancelled;
            _orderRepository.Update(order);
            await _unitOfWork.SaveChangesAsync();

            if (DateTime.Now - order.CreateDate < TimeSpan.FromHours(24))
                await _paymentService.CancelOrderAsync(order, "User based cancellation request");
            else
                await _paymentService.RefundOrderAsync(order);

            if (_errorContainer.IsSuccess)
            {
                await _unitOfWork.CommitTransactionAsync();
                return order;
            }

            await _unitOfWork.RollbackTransactionAsync();
            return null;
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }
}
