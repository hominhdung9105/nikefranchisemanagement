using MediatR;
using Microsoft.Extensions.Logging;
using Order.Application.DTOs;
using Order.Application.Interface.Repositories;
using Order.Application.Interface.Services;
using Order.Domain.Entities;
using Order.Domain.Enums;
using Shared.Common;
using Shared.Common.Exceptions;
using Shared.EventBus.Abstractions;
using Shared.IntegrationEvents.Events.Orders;

namespace Order.Application.Features.Orders.Commands;

public record CreateOrderCommand(CreateOrderDto Request, Guid StoreId, Guid FranchiseeId, Guid StaffId)
    : IRequest<ApiResponse<OrderResponseDto>>;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, ApiResponse<OrderResponseDto>>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IOrderIntegrationService _integrationService;
    private readonly IPaymentIntegrationService _paymentIntegration;
    private readonly IEventBus _eventBus;
    private readonly ILogger<CreateOrderCommandHandler> _logger;

    public CreateOrderCommandHandler(
        IOrderRepository orderRepository,
        IUnitOfWork unitOfWork,
        IOrderIntegrationService integrationService,
        IPaymentIntegrationService paymentIntegration,
        IEventBus eventBus,
        ILogger<CreateOrderCommandHandler> logger)
    {
        _orderRepository = orderRepository;
        _unitOfWork = unitOfWork;
        _integrationService = integrationService;
        _paymentIntegration = paymentIntegration;
        _eventBus = eventBus;
        _logger = logger;
    }

    public async Task<ApiResponse<OrderResponseDto>> Handle(CreateOrderCommand request, CancellationToken cancellationToken)
    {
        if (request.StoreId == Guid.Empty)
            throw new ApiException(ResponseError.StoreIdRequired);

        if (request.FranchiseeId == Guid.Empty)
            throw new ApiException(ResponseError.FranchiseeIdRequired);

        if (request.StaffId == Guid.Empty)
            throw new ApiException(ResponseError.StaffIdRequired);

        if (request.Request.Items == null || !request.Request.Items.Any())
            throw new ApiException(ResponseError.OrderItemsEmpty);

        var newOrder = new global::Order.Domain.Entities.Order
        {
            Code = "ORD" + DateTime.UtcNow.ToString("yyyyMMddHHmmssfff"),
            StoreId = request.StoreId,
            FranchiseeId = request.FranchiseeId,
            OrderType = OrderType.InStore,
            Status = OrderStatus.Pending,
            PaymentMethod = request.Request.PaymentMethod,
            PaymentStatus = PaymentStatus.Unpaid,
            CreatedBy = request.StaffId,
            CreatedAt = DateTime.UtcNow
        };

        decimal subTotal = 0;

        foreach (var item in request.Request.Items)
        {
            if (item.Quantity <= 0)
                throw new ApiException(ResponseError.InvalidItemQuantity);

            var snapshot = await _integrationService.GetProductSnapshotAsync(item.ProductVariantId);
            if (snapshot == null)
                throw new ApiException(ResponseError.ProductVariantNotFoundInCatalog);

            var itemSubTotal = snapshot.UnitPrice * item.Quantity;
            subTotal += itemSubTotal;

            newOrder.OrderItems.Add(new OrderItem
            {
                ProductVariantId = item.ProductVariantId,
                ProductName = snapshot.ProductName,
                SKU = snapshot.SKU,
                Color = snapshot.Color,
                Size = snapshot.Size,
                UnitPrice = snapshot.UnitPrice,
                Quantity = item.Quantity,
                SubTotal = itemSubTotal
            });
        }

        newOrder.SubTotal = subTotal;
        newOrder.TotalAmount = subTotal - newOrder.DiscountAmount;
        newOrder.RoyaltyRate = await _integrationService.GetActiveFranchiseeRoyaltyRateAsync(request.FranchiseeId);
        newOrder.RoyaltyFee = newOrder.TotalAmount * newOrder.RoyaltyRate / 100m;
        newOrder.NetRevenue = newOrder.TotalAmount - newOrder.RoyaltyFee;

        await _orderRepository.AddAsync(newOrder);
        await _unitOfWork.SaveChangesAsync();

        if (request.Request.PaymentMethod == PaymentMethod.VnPay)
        {
            return ApiResponse<OrderResponseDto>.Success(new OrderResponseDto
            {
                OrderId = newOrder.Id,
                OrderCode = newOrder.Code,
                TotalAmount = newOrder.TotalAmount,
                RoyaltyFee = newOrder.RoyaltyFee,
                NetRevenue = newOrder.NetRevenue,
                AwaitingVnPayPayment = true
            });
        }

        var inventoryUpdates = request.Request.Items.Select(i => new InventoryDeductItem
        {
            ProductVariantId = i.ProductVariantId,
            Quantity = i.Quantity,
            RowVersion = i.RowVersion
        }).ToList();

        var inventoryResult = await _integrationService.DeductInventoryAndCreateTransactionAsync(
            request.StoreId,
            inventoryUpdates,
            newOrder.Id,
            "ORDER_CASH");
        if (!inventoryResult.Success)
        {
            await _orderRepository.DeleteAsync(newOrder);
            await _unitOfWork.SaveChangesAsync();

            if (inventoryResult.IsVersionConflict)
                throw new ApiException(ResponseError.StockVersionConflict);

            throw new ApiException(ResponseError.InsufficientStock);
        }

        var cashOk = await _paymentIntegration.CreateCashPaymentAsync(
            newOrder.Id,
            newOrder.Code,
            request.StoreId,
            newOrder.TotalAmount,
            request.StaffId);

        if (!cashOk)
        {
            var restored = await _integrationService.RestoreInventoryAsync(request.StoreId, request.StaffId, inventoryUpdates);
            if (!restored)
                _logger.LogError("Failed to restore inventory after payment failure for order {OrderId}", newOrder.Id);

            await _orderRepository.DeleteAsync(newOrder);
            await _unitOfWork.SaveChangesAsync();
            throw new ApiException(ResponseError.CashPaymentRegistrationFailed);
        }

        newOrder.Status = OrderStatus.Delivered;
        newOrder.PaymentStatus = PaymentStatus.Paid;

        var period = DateTime.UtcNow.ToString("yyyy-MM");
        var royaltyOk = await _integrationService.SubmitRoyaltyTransactionAsync(request.FranchiseeId, newOrder.Id, newOrder.RoyaltyFee, period);
        if (!royaltyOk)
            _logger.LogWarning("Royalty submit failed for order {OrderId}", newOrder.Id);

        await _orderRepository.UpdateAsync(newOrder);
        await _unitOfWork.SaveChangesAsync();

        await _eventBus.PublishAsync(new OrderCompletedIntegrationEvent
        {
            OrderId = newOrder.Id,
            FranchiseeId = newOrder.FranchiseeId,
            TotalAmount = newOrder.TotalAmount,
            RoyaltyFee = newOrder.RoyaltyFee,
            NetRevenue = newOrder.NetRevenue,
            CompletedAtUtc = DateTime.UtcNow
        });

        return ApiResponse<OrderResponseDto>.Success(new OrderResponseDto
        {
            OrderId = newOrder.Id,
            OrderCode = newOrder.Code,
            TotalAmount = newOrder.TotalAmount,
            RoyaltyFee = newOrder.RoyaltyFee,
            NetRevenue = newOrder.NetRevenue,
            AwaitingVnPayPayment = false
        });
    }
}
