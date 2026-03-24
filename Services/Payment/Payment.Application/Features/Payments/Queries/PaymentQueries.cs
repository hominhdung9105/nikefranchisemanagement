using MediatR;
using Payment.Application.Dtos.Payments.Responses;
using Payment.Application.Interface.Repositories;

namespace Payment.Application.Features.Payments.Queries;

public record GetPaymentByIdQuery(Guid Id) : IRequest<PaymentDto?>;

public class GetPaymentByIdQueryHandler : IRequestHandler<GetPaymentByIdQuery, PaymentDto?>
{
    private readonly IUnitOfWork _uow;

    public GetPaymentByIdQueryHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<PaymentDto?> Handle(GetPaymentByIdQuery request, CancellationToken cancellationToken)
    {
        var payment = await _uow.Payments.GetByIdAsync(request.Id);
        return payment == null ? null : Map(payment);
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

public record GetPaymentByOrderIdQuery(Guid OrderId) : IRequest<PaymentDto?>;

public class GetPaymentByOrderIdQueryHandler : IRequestHandler<GetPaymentByOrderIdQuery, PaymentDto?>
{
    private readonly IUnitOfWork _uow;

    public GetPaymentByOrderIdQueryHandler(IUnitOfWork uow)
    {
        _uow = uow;
    }

    public async Task<PaymentDto?> Handle(GetPaymentByOrderIdQuery request, CancellationToken cancellationToken)
    {
        var payment = await _uow.Payments.GetByOrderIdAsync(request.OrderId);
        return payment == null ? null : new PaymentDto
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
