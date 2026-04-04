using MediatR;
using Microsoft.Extensions.Logging;
using Order.Application.Interface.Repositories;
using Order.Application.Interface.Services;
using Order.Domain.Enums;
using Shared.Common;
using Shared.Common.Exceptions;
using Shared.EventBus.Abstractions;
using Shared.IntegrationEvents.Events.Orders;

namespace Order.Application.Features.Orders.Commands;

public record CompleteOrderPaymentCommand(Guid OrderId, Guid? MessageId = null) : IRequest<ApiResponse<bool>>;

public class CompleteOrderPaymentCommandHandler : IRequestHandler<CompleteOrderPaymentCommand, ApiResponse<bool>>
{
    private const string OrderPaidMessageType = "payment.order-paid";
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IOrderIntegrationService _integrationService;
    private readonly IEventBus _eventBus;
    private readonly ILogger<CompleteOrderPaymentCommandHandler> _logger;

    public CompleteOrderPaymentCommandHandler(
        IOrderRepository orderRepository,
        IUnitOfWork unitOfWork,
        IOrderIntegrationService integrationService,
        IEventBus eventBus,
        ILogger<CompleteOrderPaymentCommandHandler> logger)
    {
        _orderRepository = orderRepository;
        _unitOfWork = unitOfWork;
        _integrationService = integrationService;
        _eventBus = eventBus;
        _logger = logger;
    }

    public async Task<ApiResponse<bool>> Handle(CompleteOrderPaymentCommand request, CancellationToken cancellationToken)
    {
        if (request.MessageId.HasValue)
        {
            var existingMessage = await _unitOfWork.InboxMessages.GetByMessageIdAsync(request.MessageId.Value, cancellationToken);
            if (existingMessage != null)
                return ApiResponse<bool>.Success(true);
        }

        var order = await _orderRepository.GetOrderWithDetailsAsync(request.OrderId);
        if (order == null)
            throw new ApiException(ResponseError.OrderNotFound);

        if (order.PaymentStatus == PaymentStatus.Paid && order.Status == OrderStatus.Delivered)
        {
            if (request.MessageId.HasValue)
            {
                await _unitOfWork.InboxMessages.AddAsync(new Order.Domain.Entities.OrderInboxMessage
                {
                    MessageId = request.MessageId.Value,
                    Type = OrderPaidMessageType,
                    AggregateId = order.Id
                }, cancellationToken);
                await _unitOfWork.SaveChangesAsync();
            }

            return ApiResponse<bool>.Success(true);
        }

        if (order.PaymentMethod != PaymentMethod.VnPay
            || order.Status != OrderStatus.Pending
            || order.PaymentStatus != PaymentStatus.Unpaid)
            throw new ApiException(ResponseError.OrderNotAwaitingPayment);

        var inventoryUpdates = order.OrderItems.Select(i => new InventoryDeductItem
        {
            ProductVariantId = i.ProductVariantId,
            Quantity = i.Quantity,
            RowVersion = null
        }).ToList();

        var inventoryResult = await _integrationService.DeductInventoryAndCreateTransactionAsync(
            order.StoreId,
            inventoryUpdates,
            order.Id,
            "ORDER_PAYMENT_CAPTURE");
        if (!inventoryResult.Success)
        {
            if (inventoryResult.IsVersionConflict)
                throw new ApiException(ResponseError.StockVersionConflict);
            throw new ApiException(ResponseError.InsufficientStock);
        }

        order.Status = OrderStatus.Delivered;
        order.PaymentStatus = PaymentStatus.Paid;

        var period = DateTime.UtcNow.ToString("yyyy-MM");
        var royaltyOk = await _integrationService.SubmitRoyaltyTransactionAsync(order.FranchiseeId, order.Id, order.RoyaltyFee, period);
        if (!royaltyOk)
            _logger.LogWarning("Royalty submit failed for order {OrderId}", order.Id);

        if (request.MessageId.HasValue)
        {
            await _unitOfWork.InboxMessages.AddAsync(new Order.Domain.Entities.OrderInboxMessage
            {
                MessageId = request.MessageId.Value,
                Type = OrderPaidMessageType,
                AggregateId = order.Id
            }, cancellationToken);
        }

        await _orderRepository.UpdateAsync(order);
        await _unitOfWork.SaveChangesAsync();

        await _eventBus.PublishAsync(new OrderCompletedIntegrationEvent
        {
            OrderId = order.Id,
            FranchiseeId = order.FranchiseeId,
            TotalAmount = order.TotalAmount,
            RoyaltyFee = order.RoyaltyFee,
            NetRevenue = order.NetRevenue,
            CompletedAtUtc = DateTime.UtcNow
        });

        return ApiResponse<bool>.Success(true);
    }
}
