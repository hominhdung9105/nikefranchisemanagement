using MediatR;
using Payment.Application.Dtos.Payments.Responses;
using Payment.Application.Interface.Repositories;
using Shared.Common;
using Shared.Common.Exceptions;

namespace Payment.Application.Features.Payments.Queries;

public record GetPaymentByIdQuery(Guid Id, Guid? RequestingStoreId = null) : IRequest<ApiResponse<PaymentDto>>;

public class GetPaymentByIdQueryHandler : IRequestHandler<GetPaymentByIdQuery, ApiResponse<PaymentDto>>
{
    private readonly IUnitOfWork _uow;

    public GetPaymentByIdQueryHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<ApiResponse<PaymentDto>> Handle(GetPaymentByIdQuery request, CancellationToken cancellationToken)
    {
        if (request.Id == Guid.Empty)
            throw new ApiException(ResponseError.ReferenceIdRequired);

        var payment = await _uow.Payments.GetByIdAsync(request.Id);
        if (payment == null)
            throw new ApiException(ResponseError.PaymentNotFound);
        if (request.RequestingStoreId.HasValue
            && request.RequestingStoreId.Value != Guid.Empty
            && payment.StoreId != request.RequestingStoreId.Value)
            throw new ApiException(ResponseError.StoreOwnershipInvalid);

        return ApiResponse<PaymentDto>.Success(Map(payment));
    }

    private static PaymentDto Map(global::Payment.Domain.Entities.Payment payment)
    {
        return new PaymentDto
        {
            Id = payment.Id,
            OrderId = payment.OrderId,
            OrderCode = payment.OrderCode,
            StoreId = payment.StoreId,
            Method = payment.Method,
            Amount = payment.Amount,
            TransactionCode = payment.TransactionCode,
            Status = payment.Status,
            PaidAt = payment.PaidAt,
            CreatedAt = payment.CreatedAt
        };
    }
}

public record GetPaymentByOrderIdQuery(Guid OrderId, Guid? RequestingStoreId = null) : IRequest<ApiResponse<PaymentDto>>;

public class GetPaymentByOrderIdQueryHandler : IRequestHandler<GetPaymentByOrderIdQuery, ApiResponse<PaymentDto>>
{
    private readonly IUnitOfWork _uow;

    public GetPaymentByOrderIdQueryHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<ApiResponse<PaymentDto>> Handle(GetPaymentByOrderIdQuery request, CancellationToken cancellationToken)
    {
        if (request.OrderId == Guid.Empty)
            throw new ApiException(ResponseError.ReferenceIdRequired);

        var payment = await _uow.Payments.GetByOrderIdAsync(request.OrderId);
        if (payment == null)
            throw new ApiException(ResponseError.PaymentNotFound);
        if (request.RequestingStoreId.HasValue
            && request.RequestingStoreId.Value != Guid.Empty
            && payment.StoreId != request.RequestingStoreId.Value)
            throw new ApiException(ResponseError.StoreOwnershipInvalid);

        return ApiResponse<PaymentDto>.Success(new PaymentDto
        {
            Id = payment.Id,
            OrderId = payment.OrderId,
            OrderCode = payment.OrderCode,
            StoreId = payment.StoreId,
            Method = payment.Method,
            Amount = payment.Amount,
            TransactionCode = payment.TransactionCode,
            Status = payment.Status,
            PaidAt = payment.PaidAt,
            CreatedAt = payment.CreatedAt
        });
    }
}
