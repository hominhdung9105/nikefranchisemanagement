using MediatR;
using Order.Application.DTOs;
using Order.Application.Interface.Repositories;
using Order.Application.Interface.Services;
using Order.Domain.Enums;
using Shared.Common;
using Shared.Common.Exceptions;

namespace Order.Application.Features.Orders.Commands;

public record InitVnPayOrderCommand(Guid OrderId, InitVnPayOrderDto Request, Guid StoreId, Guid StaffId)
    : IRequest<ApiResponse<InitVnPayPaymentResult>>;

public class InitVnPayOrderCommandHandler : IRequestHandler<InitVnPayOrderCommand, ApiResponse<InitVnPayPaymentResult>>
{
    private readonly IOrderRepository _orderRepository;
    private readonly IPaymentIntegrationService _paymentIntegration;

    public InitVnPayOrderCommandHandler(IOrderRepository orderRepository, IPaymentIntegrationService paymentIntegration)
    {
        _orderRepository = orderRepository;
        _paymentIntegration = paymentIntegration;
    }

    public async Task<ApiResponse<InitVnPayPaymentResult>> Handle(InitVnPayOrderCommand request, CancellationToken cancellationToken)
    {
        if (request.StoreId == Guid.Empty)
            throw new ApiException(ResponseError.StoreIdRequired);
        if (string.IsNullOrWhiteSpace(request.Request.ReturnUrl))
            throw new ApiException(ResponseError.ValidationFailed);

        var order = await _orderRepository.GetOrderWithDetailsAsync(request.OrderId);
        if (order == null)
            throw new ApiException(ResponseError.OrderNotFound);
        if (order.StoreId != request.StoreId)
            throw new ApiException(ResponseError.StoreOwnershipInvalid);
        if (order.PaymentMethod != PaymentMethod.VnPay
            || order.Status != OrderStatus.Pending
            || order.PaymentStatus != PaymentStatus.Unpaid)
            throw new ApiException(ResponseError.OrderNotAwaitingPayment);

        var init = await _paymentIntegration.InitVnPayAsync(new InitVnPayPaymentRequest
        {
            OrderId = order.Id,
            OrderCode = order.Code,
            StoreId = order.StoreId,
            Amount = order.TotalAmount,
            CreatedBy = request.StaffId,
            ReturnUrl = request.Request.ReturnUrl,
            ClientIp = null
        });

        if (init == null)
            throw new ApiException(ResponseError.ValidationFailed);

        return ApiResponse<InitVnPayPaymentResult>.Success(init);
    }
}
