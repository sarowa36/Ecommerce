using Ecommerce.Application.Abstractions.Persistence;
using Ecommerce.Application.Abstractions.Persistence.Repositories;
using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Models;
using Ecommerce.Application.Common.Results;
using Ecommerce.Domain.Common;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Enums;

namespace Ecommerce.Application.Services;

public class OrderService : IOrderService
{
    private readonly IOrderRepository _orderRepository;
    private readonly IProductRepository _productRepository;
    private readonly ICouponService _couponService;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPaymentService _paymentService;
    private readonly IServiceErrorContainer _errorContainer;

    public OrderService(
        IOrderRepository orderRepository,
        IProductRepository productRepository,
        ICouponService couponService,
        IUnitOfWork unitOfWork,
        IPaymentService paymentService,
        IServiceErrorContainer errorContainer)
    {
        _orderRepository = orderRepository;
        _productRepository = productRepository;
        _couponService = couponService;
        _unitOfWork = unitOfWork;
        _paymentService = paymentService;
        _errorContainer = errorContainer;
    }

    public async Task<Order?> CreateOrderAsync(
        ApplicationUser user,
        List<ShoppingCartItem> cartItems,
        UserAddress address,
        string targetName,
        string targetPhone,
        string? couponCode = null)
    {
        if (cartItems is not { Count: > 0 })
        {
            _errorContainer.AddModelOnlyError("Cart is empty");
            return null;
        }

        // Validate stock availability across all cart lines (grouping identical product + variant selections).
        foreach (var group in cartItems.GroupBy(x =>
                     (x.ProductId, Key: ProductStockHelper.BuildKey(ProductStockHelper.ToSelectionDictionary(x.Variation)))))
        {
            var first = group.First();
            if (first.Product == null)
            {
                _errorContainer.AddModelOnlyError("One or more products in your cart are no longer available.");
                return null;
            }

            var requestedQty = group.Sum(x => x.Quantity);
            var availableStock = ProductStockHelper.GetAvailableStock(
                first.Product,
                ProductStockHelper.ToSelectionDictionary(first.Variation));

            if (availableStock < requestedQty)
            {
                _errorContainer.AddModelOnlyError(
                    availableStock <= 0
                        ? $"'{first.Product.Name}' is currently out of stock. Please update your cart."
                        : $"Only {availableStock} unit(s) of '{first.Product.Name}' are available in stock.");
                return null;
            }
        }

        var itemsSubtotal = cartItems.Sum(x => x.Quantity * x.Product.Price);
        var shippingFee = _couponService.CalculateShippingFee(itemsSubtotal);
        decimal discountAmount = 0m;
        string? appliedCouponCode = null;

        if (!string.IsNullOrWhiteSpace(couponCode))
        {
            var couponCalc = await _couponService.ValidateAndCalculateAsync(couponCode, itemsSubtotal, recordErrors: true);
            if (couponCalc == null)
                return null;

            discountAmount = couponCalc.DiscountAmount;
            appliedCouponCode = couponCalc.Code;
        }

        var paidPrice = Math.Max(1.00m, itemsSubtotal - discountAmount + shippingFee);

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
            TotalPrice = itemsSubtotal,
            ShippingFee = shippingFee,
            DiscountAmount = discountAmount,
            CouponCode = appliedCouponCode,
            PaidPrice = paidPrice,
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

    public async Task RecordPaymentInitFailureAsync(Order order, PaymentInitResult initResult)
    {
        order.OrderStatus = OrderStatus.PaymentFail;
        order.PaymentErrorCode = initResult.ErrorCode;
        order.PaymentErrorGroup = initResult.ErrorGroup ?? "INITIALIZATION";
        order.PaymentFailureReason = TruncateReason(
            !string.IsNullOrWhiteSpace(initResult.ErrorMessage)
                ? $"Gateway initialization failed: {initResult.ErrorMessage}"
                : "Gateway payment form could not be initialized.");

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

    public Task<bool> HasOrderWithTokenAsync(string token)
    {
        if (string.IsNullOrWhiteSpace(token))
            return Task.FromResult(false);

        return _orderRepository.AnyAsync(x => x.Token == token);
    }

    public async Task<Order?> UpdateOrderFromPaymentCallbackAsync(PaymentCallbackResult checkoutForm)
    {
        if (!int.TryParse(checkoutForm.BasketId, out var orderId))
        {
            _errorContainer.AddModelOnlyError("Timed out request");
            return null;
        }

        var order = await _orderRepository.GetByIdWithItemsAsync(orderId);
        if (order == null || (order.PaymentResult != null && order.OrderStatus != OrderStatus.PaymentFail))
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
        order.PaymentId = checkoutForm.PaymentId;

        var isPaid = checkoutForm.PaymentStatus == "SUCCESS"
            && string.Equals(checkoutForm.Status, "success", StringComparison.OrdinalIgnoreCase);

        if (isPaid)
        {
            await FinalizePaidOrderAsync(order, checkoutForm);
        }
        else
        {
            order.OrderStatus = OrderStatus.PaymentFail;
            order.PaymentErrorCode = checkoutForm.ErrorCode;
            order.PaymentErrorGroup = checkoutForm.ErrorGroup;
            order.PaymentFailureReason = BuildFailureReason(checkoutForm);
            _orderRepository.Update(order);
            await _unitOfWork.SaveChangesAsync();
        }

        return order;
    }

    public async Task<Order?> ProcessWebhookPaymentAsync(PaymentCallbackResult checkoutForm, object? requestValue)
    {
        Order? matched = null;
        if (!string.IsNullOrWhiteSpace(checkoutForm.Token))
            matched = await _orderRepository.FirstOrDefaultAsync(x => x.Token == checkoutForm.Token);

        if (matched == null && int.TryParse(checkoutForm.BasketId, out var basketOrderId))
            matched = await _orderRepository.GetByIdAsync(basketOrderId);

        if (matched == null)
        {
            _errorContainer.AddError("token", "There is no order with this token");
            return null;
        }

        var order = await _orderRepository.GetByIdWithItemsAsync(matched.Id);
        if (order == null)
            return null;

        if (requestValue != null && order.WebhookRequests.Count < 10)
            order.WebhookRequests.Add(requestValue);

        var isPaid = checkoutForm.PaymentStatus == "SUCCESS"
            && string.Equals(checkoutForm.Status, "success", StringComparison.OrdinalIgnoreCase);

        if (order.OrderStatus == OrderStatus.PaymentFail)
        {
            order.Token ??= checkoutForm.Token;
            order.PaymentResult ??= checkoutForm.RawJson;
            order.PaymentId ??= checkoutForm.PaymentId;

            if (isPaid)
            {
                await FinalizePaidOrderAsync(order, checkoutForm);
                return order.OrderStatus == OrderStatus.WaitingApprove ? order : null;
            }

            order.PaymentErrorCode ??= checkoutForm.ErrorCode;
            order.PaymentErrorGroup ??= checkoutForm.ErrorGroup;
            order.PaymentFailureReason ??= BuildFailureReason(checkoutForm);
        }

        _orderRepository.Update(order);
        await _unitOfWork.SaveChangesAsync();
        return null;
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

        if (requestValue != null && order.WebhookRequests.Count < 10)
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
        var order = await _orderRepository.GetByIdWithItemsAsync(id, includeUser: true);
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
        var order = await _orderRepository.GetByIdWithItemsAsync(orderId, includeUser: true);
        if (order == null || order.OrderStatus != OrderStatus.ApprovedAndPreparing)
        {
            _errorContainer.AddModelOnlyError("Order Not Exist");
            return null;
        }

        if (string.IsNullOrWhiteSpace(cargoCode) || cargoCode.Trim().Length <= 3)
        {
            _errorContainer.AddError("cargoCode", "Cargo Code is not valid");
            return null;
        }

        order.OrderStatus = OrderStatus.OnCargo;
        order.CargoCode = cargoCode.Trim();
        _orderRepository.Update(order);
        await _unitOfWork.SaveChangesAsync();
        return order;
    }

    public async Task<Order?> DeliveredAsync(int orderId)
    {
        var order = await _orderRepository.GetByIdWithItemsAsync(orderId, includeUser: true);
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
        var order = await _orderRepository.GetByIdWithItemsAsync(orderId, includeUser: true);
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

        await RestoreOrderInventoryIfDeductedAsync(order);
        order.OrderStatus = OrderStatus.Ignored;
        _orderRepository.Update(order);
        await _unitOfWork.SaveChangesAsync();
        return order;
    }

    public async Task<Order?> CancelByUserWithRefundAsync(int orderId, string userId)
    {
        var order = await _orderRepository.GetUserOrderWithItemsAsync(userId, orderId);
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

        await RestoreOrderInventoryIfDeductedAsync(order);
        order.OrderStatus = OrderStatus.Cancelled;
        _orderRepository.Update(order);
        await _unitOfWork.SaveChangesAsync();
        return order;
    }

    private async Task FinalizePaidOrderAsync(Order order, PaymentCallbackResult checkoutForm)
    {
        if (order.IsStockDeducted)
        {
            order.OrderStatus = OrderStatus.WaitingApprove;
            order.PaymentFailureReason = null;
            order.PaymentErrorCode = null;
            order.PaymentErrorGroup = null;
            _orderRepository.Update(order);
            await _unitOfWork.SaveChangesAsync();
            return;
        }

        var products = await _productRepository.GetByIdsIgnoringFiltersAsync(order.OrderItems.Select(x => x.ProductId));
        var productMap = products.ToDictionary(p => p.Id);
        string? outOfStockItemName = null;

        foreach (var item in order.OrderItems)
        {
            if (!productMap.TryGetValue(item.ProductId, out var product)
                || !ProductStockHelper.TryDeductStock(product, item.Variation, item.Quantity))
            {
                outOfStockItemName = item.ProductName;
                break;
            }
        }

        if (outOfStockItemName != null)
        {
            // Automatically void/refund payment if another buyer bought the last unit during 3D Secure.
            await _paymentService.CancelOrRefundOrderAsync(order, $"Out of stock during checkout: {outOfStockItemName}");
            order.OrderStatus = OrderStatus.PaymentFail;
            order.IsStockDeducted = false;
            order.PaymentErrorGroup = "OUT_OF_STOCK";
            order.PaymentFailureReason = TruncateReason(
                $"'{outOfStockItemName}' ran out of stock while payment was completing. The payment was automatically voided/refunded.");
            _orderRepository.Update(order);
            await _unitOfWork.SaveChangesAsync();
            return;
        }

        foreach (var product in productMap.Values)
            _productRepository.Update(product);

        await _couponService.IncrementUsageAsync(order.CouponCode);

        order.IsStockDeducted = true;
        order.OrderStatus = OrderStatus.WaitingApprove;
        order.PaymentFailureReason = null;
        order.PaymentErrorCode = null;
        order.PaymentErrorGroup = null;
        _orderRepository.Update(order);

        try
        {
            await _unitOfWork.SaveChangesAsync();
        }
        catch (Exception ex) when (ex.GetType().Name == "DbUpdateConcurrencyException")
        {
            await _paymentService.CancelOrRefundOrderAsync(order, "Concurrent stock conflict during checkout");
            order.OrderStatus = OrderStatus.PaymentFail;
            order.IsStockDeducted = false;
            order.PaymentErrorGroup = "CONCURRENCY_STOCK_CONFLICT";
            order.PaymentFailureReason = "Concurrent stock conflict occurred while finalizing order; payment was automatically voided/refunded.";
            _orderRepository.Update(order);
            await _unitOfWork.SaveChangesAsync();
        }
    }

    private async Task RestoreOrderInventoryIfDeductedAsync(Order order)
    {
        if (!order.IsStockDeducted)
            return;

        if (order.OrderItems is { Count: > 0 })
        {
            var products = await _productRepository.GetByIdsIgnoringFiltersAsync(order.OrderItems.Select(x => x.ProductId));
            var productMap = products.ToDictionary(p => p.Id);

            foreach (var item in order.OrderItems)
            {
                if (productMap.TryGetValue(item.ProductId, out var product))
                {
                    ProductStockHelper.RestoreStock(product, item.Variation, item.Quantity);
                    _productRepository.Update(product);
                }
            }
        }

        await _couponService.DecrementUsageAsync(order.CouponCode, order.CreateDate);
        order.IsStockDeducted = false;
    }

    private static string BuildFailureReason(PaymentCallbackResult checkoutForm)
    {
        if (!string.IsNullOrWhiteSpace(checkoutForm.ErrorMessage))
            return TruncateReason(checkoutForm.ErrorMessage.Trim());

        var statusPart = !string.IsNullOrWhiteSpace(checkoutForm.PaymentStatus)
            ? checkoutForm.PaymentStatus
            : checkoutForm.Status ?? "FAILURE";

        return TruncateReason($"Payment was declined or incomplete (Gateway status: {statusPart}).");
    }

    private static string TruncateReason(string reason) =>
        reason.Length <= 500 ? reason : reason[..497] + "...";
}
