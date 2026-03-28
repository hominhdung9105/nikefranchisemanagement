using MediatR;
using Microsoft.Extensions.Logging;
using Order.Application.Interface.Repositories;
using Order.Application.Interface.Services;
using Order.Domain.Enums;
using Shared.Common;
using Shared.Common.Exceptions;

namespace Order.Application.Features.Orders.Commands;

public record CompleteOrderPaymentCommand(Guid OrderId) : IRequest<ApiResponse<bool>>;

public class CompleteOrderPaymentCommandHandler : IRequestHandler<CompleteOrderPaymentCommand, ApiResponse<bool>>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IOrderIntegrationService _integrationService;
    private readonly ILogger<CompleteOrderPaymentCommandHandler> _logger;

    public CompleteOrderPaymentCommandHandler(
        IOrderRepository orderRepository,
        IUnitOfWork unitOfWork,
        IOrderIntegrationService integrationService,
        ILogger<CompleteOrderPaymentCommandHandler> logger)
    {
        _orderRepository = orderRepository;
        _unitOfWork = unitOfWork;
        _integrationService = integrationService;
        _logger = logger;
    }

    public async Task<ApiResponse<bool>> Handle(CompleteOrderPaymentCommand request, CancellationToken cancellationToken)
    {
        var order = await _orderRepository.GetOrderWithDetailsAsync(request.OrderId);
        if (order == null)
            throw new ApiException(ResponseError.OrderNotFound);

        if (order.PaymentStatus == PaymentStatus.Paid && order.Status == OrderStatus.Delivered)
            return ApiResponse<bool>.Success(true);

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

        var inventoryResult = await _integrationService.DeductInventoryAndCreateTransactionAsync(order.StoreId, inventoryUpdates);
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

        await _orderRepository.UpdateAsync(order);
        await _unitOfWork.SaveChangesAsync();

        return ApiResponse<bool>.Success(true);
    }
}
