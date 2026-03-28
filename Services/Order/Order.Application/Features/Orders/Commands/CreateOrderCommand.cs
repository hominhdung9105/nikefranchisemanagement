using MediatR;
using Order.Application.DTOs;
using Order.Application.Interface.Repositories;
using Order.Application.Interface.Services;
using Order.Domain.Entities;
using Order.Domain.Enums;
using Shared.Common;
using Shared.Common.Exceptions;

namespace Order.Application.Features.Orders.Commands;

public record CreateOrderCommand(CreateOrderDto Request, Guid StoreId, Guid FranchiseeId, Guid StaffId)
    : IRequest<ApiResponse<OrderResponseDto>>;

public class CreateOrderCommandHandler : IRequestHandler<CreateOrderCommand, ApiResponse<OrderResponseDto>>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IOrderIntegrationService _integrationService;

    public CreateOrderCommandHandler(
        IOrderRepository orderRepository,
        IUnitOfWork unitOfWork,
        IOrderIntegrationService integrationService)
    {
        _orderRepository = orderRepository;
        _unitOfWork = unitOfWork;
        _integrationService = integrationService;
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
            Status = OrderStatus.Delivered,
            PaymentMethod = request.Request.PaymentMethod,
            PaymentStatus = PaymentStatus.Paid,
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

        var inventoryUpdates = request.Request.Items.Select(i => new InventoryDeductItem
        {
            ProductVariantId = i.ProductVariantId,
            Quantity = i.Quantity,
            RowVersion = i.RowVersion
        }).ToList();

        var inventoryResult = await _integrationService.DeductInventoryAndCreateTransactionAsync(request.StoreId, inventoryUpdates);
        if (!inventoryResult.Success)
        {
            if (inventoryResult.IsVersionConflict)
                throw new ApiException(ResponseError.StockVersionConflict);

            throw new ApiException(ResponseError.InsufficientStock);
        }

        await _orderRepository.AddAsync(newOrder);
        await _unitOfWork.SaveChangesAsync();

        var period = DateTime.UtcNow.ToString("yyyy-MM");
        await _integrationService.SubmitRoyaltyTransactionAsync(request.FranchiseeId, newOrder.Id, newOrder.RoyaltyFee, period);

        return ApiResponse<OrderResponseDto>.Success(new OrderResponseDto
        {
            OrderId = newOrder.Id,
            OrderCode = newOrder.Code,
            TotalAmount = newOrder.TotalAmount,
            RoyaltyFee = newOrder.RoyaltyFee,
            NetRevenue = newOrder.NetRevenue
        });
    }
}
