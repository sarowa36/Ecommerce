using Ecommerce.Application.Abstractions.Persistence;
using Ecommerce.Application.Abstractions.Persistence.Repositories;
using Ecommerce.Application.Abstractions.Services;
using Ecommerce.Application.Common.Results;
using Ecommerce.Application.DTOs.OrderRefunds;
using Ecommerce.Domain.Entities;
using Ecommerce.Domain.Enums;

namespace Ecommerce.Application.Services;

public class OrderRefundService : IOrderRefundService
{
    private readonly IOrderItemRepository _orderItemRepository;
    private readonly IOrderRefundRepository _orderRefundRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IPaymentService _paymentService;
    private readonly IServiceErrorContainer _errorContainer;

    public OrderRefundService(
        IOrderItemRepository orderItemRepository,
        IOrderRefundRepository orderRefundRepository,
        IUnitOfWork unitOfWork,
        IPaymentService paymentService,
        IServiceErrorContainer errorContainer)
    {
        _orderItemRepository = orderItemRepository;
        _orderRefundRepository = orderRefundRepository;
        _unitOfWork = unitOfWork;
        _paymentService = paymentService;
        _errorContainer = errorContainer;
    }

    public async Task<OrderRefund?> CreateRefundAsync(CreateOrderRefundDTO model, string userId)
    {
        var refundItems = await _orderItemRepository.GetByIdsForUserWithOrderAsync(model.Items.Keys, userId);

        if (refundItems == null || refundItems.Count == 0 || refundItems.Count != model.Items.Count)
        {
            _errorContainer.AddModelOnlyError("Order Items not found");
            return null;
        }

        var firstOrder = refundItems[0].Order;
        var referenceDate = firstOrder.DeliveredDate ?? firstOrder.CreateDate;
        if (DateTime.Now - referenceDate > TimeSpan.FromDays(14))
        {
            _errorContainer.AddModelOnlyError("Acceptable refund period (14 days from delivery) has passed.");
            return null;
        }

        if (!refundItems.All(x =>
                x.OrderItemStatus == OrderItemStatus.NotOnRefundProccess
                && x.Order.OrderStatus == OrderStatus.Delivered
                && x.OrderId == firstOrder.Id)
            || firstOrder.OrderStatus != OrderStatus.Delivered)
        {
            _errorContainer.AddModelOnlyError("You cant create refund request");
            return null;
        }

        if (refundItems.Any(x => model.Items[x.Id] <= 0 || x.RefundableQuantity - model.Items[x.Id] < 0))
        {
            _errorContainer.AddModelOnlyError("You are entered higher quantity than avaliable quantity");
            return null;
        }

        foreach (var item in refundItems)
        {
            item.OrderItemStatus = OrderItemStatus.OnRefundProccess;
            item.RefundableQuantity -= model.Items[item.Id];
        }

        var rawItemsTotal = refundItems.Sum(x => model.Items[x.Id] * x.Price);
        var discountRatio = firstOrder.DiscountAmount > 0m && firstOrder.TotalPrice > 0m
            ? Math.Clamp((firstOrder.TotalPrice - firstOrder.DiscountAmount) / firstOrder.TotalPrice, 0m, 1m)
            : 1m;
        var proportionalRefund = Math.Round(rawItemsTotal * discountRatio, 2, MidpointRounding.AwayFromZero);
        var safeRefundAmount = Math.Min(firstOrder.PaidPrice, Math.Max(0.01m, proportionalRefund));

        var refundOrder = new OrderRefund
        {
            OrderRefundOrderItems = refundItems
                .Select(x => new OrderRefundM2MOrderItem
                {
                    OrderItemId = x.Id,
                    ItemQuantity = model.Items[x.Id]
                })
                .ToList(),
            TotalRefundAmount = safeRefundAmount,
            UserId = userId,
            UserMessage = model.Message,
            OrderRefundStatus = OrderRefundStatus.WaitingApprove,
            OrderId = firstOrder.Id
        };

        await _orderRefundRepository.AddAsync(refundOrder);
        _orderItemRepository.UpdateRange(refundItems);
        try
        {
            await _unitOfWork.SaveChangesAsync();
        }
        catch (Exception ex) when (ex.GetType().Name == "DbUpdateConcurrencyException")
        {
            _errorContainer.AddModelOnlyError("This order item was already updated by another request. Please refresh and try again.");
            return null;
        }
        return refundOrder;
    }

    public async Task<List<OrderRefund>> GetUserRefundsAsync(string userId, int? index = null, int? count = null)
    {
        return await _orderRefundRepository.GetUserRefundsWithItemsAsync(userId, index, count);
    }

    public async Task<int> GetUserRefundsCountAsync(string userId)
    {
        return await _orderRefundRepository.CountAsync(x => x.UserId == userId);
    }

    public async Task<List<OrderRefund>> GetAllRefundsAsync(OrderRefundStatus? status = null, int? index = null, int? count = null)
    {
        return await _orderRefundRepository.GetAllRefundsWithItemsAsync(status, index, count);
    }

    public async Task<int> GetAllRefundsCountAsync(OrderRefundStatus? status = null)
    {
        return status.HasValue
            ? await _orderRefundRepository.CountAsync(x => x.OrderRefundStatus == status.Value)
            : await _orderRefundRepository.CountAsync();
    }

    public async Task<OrderRefund?> GetOrderRefundAsync(int id)
    {
        var orderRefund = await _orderRefundRepository.GetByIdWithOrderAsync(id);
        if (orderRefund == null)
            _errorContainer.AddModelOnlyError("Order Refund not exist");

        return orderRefund;
    }

    public async Task CancelRefundAsync(int id, string userId)
    {
        var orderRefund = await _orderRefundRepository.GetByIdWithItemsAsync(id, userId);
        if (orderRefund == null)
        {
            _errorContainer.AddModelOnlyError("Refund Not Found Or Approved");
            return;
        }

        if (orderRefund.OrderRefundStatus != OrderRefundStatus.WaitingApprove)
        {
            _errorContainer.AddModelOnlyError("Refund cant cancel");
            return;
        }

        foreach (var relation in orderRefund.OrderRefundOrderItems)
        {
            relation.OrderItem.OrderItemStatus = OrderItemStatus.NotOnRefundProccess;
            relation.OrderItem.RefundableQuantity += relation.ItemQuantity;
        }

        orderRefund.OrderRefundStatus = OrderRefundStatus.Canceled;
        _orderRefundRepository.Update(orderRefund);
        await _unitOfWork.SaveChangesAsync();
    }

    public async Task<OrderRefund?> IgnoreRefundAsync(int id)
    {
        var orderRefund = await _orderRefundRepository.GetByIdWithItemsAsync(id);
        if (orderRefund == null ||
            (orderRefund.OrderRefundStatus != OrderRefundStatus.ApprovedAndWaitingDelivery
             && orderRefund.OrderRefundStatus != OrderRefundStatus.WaitingApprove))
        {
            _errorContainer.AddModelOnlyError("Order Refund not found");
            return null;
        }

        foreach (var relation in orderRefund.OrderRefundOrderItems)
        {
            relation.OrderItem.OrderItemStatus = OrderItemStatus.NotOnRefundProccess;
            relation.OrderItem.RefundableQuantity += relation.ItemQuantity;
        }

        orderRefund.OrderRefundStatus = OrderRefundStatus.Ignored;
        _orderRefundRepository.Update(orderRefund);
        await _unitOfWork.SaveChangesAsync();
        return orderRefund;
    }

    public async Task<OrderRefund?> ApproveRefundAsync(int id, string cargoCode)
    {
        var orderRefund = await _orderRefundRepository.GetByIdWithItemsAsync(id);

        if (orderRefund == null || orderRefund.OrderRefundStatus != OrderRefundStatus.WaitingApprove)
        {
            _errorContainer.AddModelOnlyError("Order Refund not found");
            return null;
        }

        orderRefund.OrderRefundStatus = OrderRefundStatus.ApprovedAndWaitingDelivery;
        orderRefund.CargoCode = cargoCode.Trim();
        _orderRefundRepository.Update(orderRefund);
        await _unitOfWork.SaveChangesAsync();
        return orderRefund;
    }

    public async Task<OrderRefund?> AcceptRefundWithPaymentAsync(int id)
    {
        await _unitOfWork.BeginTransactionAsync();
        try
        {
            var orderRefund = await _orderRefundRepository.GetByIdWithOrderAndItemsAsync(id);
            if (orderRefund == null)
            {
                _errorContainer.AddModelOnlyError("Order Refund not exist");
                await _unitOfWork.RollbackTransactionAsync();
                return null;
            }

            if (orderRefund.OrderRefundStatus != OrderRefundStatus.ApprovedAndWaitingDelivery)
            {
                _errorContainer.AddModelOnlyError("Only approved refunds waiting delivery can be accepted.");
                await _unitOfWork.RollbackTransactionAsync();
                return null;
            }

            var paymentResult = await _paymentService.RefundOrderAsync(orderRefund);
            if (!_errorContainer.IsSuccess || !paymentResult.IsSuccess)
            {
                await _unitOfWork.RollbackTransactionAsync();
                return null;
            }

            orderRefund.OrderRefundStatus = OrderRefundStatus.Accepted;
            orderRefund.RefundResult = paymentResult.RawJson;

            foreach (var relation in orderRefund.OrderRefundOrderItems)
            {
                relation.AcceptedQuantity = relation.ItemQuantity;
                relation.OrderItem.OrderItemStatus = relation.OrderItem.RefundableQuantity <= 0
                    ? OrderItemStatus.Refunded
                    : OrderItemStatus.NotOnRefundProccess;
            }

            _orderRefundRepository.Update(orderRefund);
            await _unitOfWork.SaveChangesAsync();

            await _unitOfWork.CommitTransactionAsync();
            return orderRefund;
        }
        catch (Exception ex) when (ex.GetType().Name == "DbUpdateConcurrencyException")
        {
            await _unitOfWork.RollbackTransactionAsync();
            _errorContainer.AddModelOnlyError("This refund was already processed by another request.");
            return null;
        }
        catch
        {
            await _unitOfWork.RollbackTransactionAsync();
            throw;
        }
    }

    public async Task UpdateSellerMessageAsync(int id, string message)
    {
        var orderRefund = await _orderRefundRepository.GetByIdAsync(id);
        if (orderRefund == null)
        {
            _errorContainer.AddModelOnlyError("Order Refund Not Found");
            return;
        }

        orderRefund.SellerResponse = message;
        _orderRefundRepository.Update(orderRefund);
        await _unitOfWork.SaveChangesAsync();
    }
}
