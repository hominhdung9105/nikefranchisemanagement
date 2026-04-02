using MediatR;
using Microsoft.Extensions.Configuration;
using Payment.Application.Dtos.Payments.Requests;
using Payment.Application.Dtos.Payments.Responses;
using Payment.Application.Interface.Repositories;
using Payment.Application.Services;
using Payment.Domain.Enums;
using PmtEntity = Payment.Domain.Entities.Payment;
using Shared.Common;
using Shared.Common.Exceptions;

namespace Payment.Application.Features.Payments.Commands;

public record CreateCashPaymentCommand(CreateCashPaymentRequest Request) : IRequest<ApiResponse<Guid>>;

public class CreateCashPaymentCommandHandler : IRequestHandler<CreateCashPaymentCommand, ApiResponse<Guid>>
{
    private readonly IUnitOfWork _uow;

    public CreateCashPaymentCommandHandler(IUnitOfWork uow) => _uow = uow;

    public async Task<ApiResponse<Guid>> Handle(CreateCashPaymentCommand request, CancellationToken cancellationToken)
    {
        var r = request.Request;
        if (r.OrderId == Guid.Empty)
            throw new ApiException(ResponseError.ReferenceIdRequired);
        if (string.IsNullOrWhiteSpace(r.OrderCode))
            throw new ApiException(ResponseError.ValidationFailed);
        if (r.StoreId == Guid.Empty)
            throw new ApiException(ResponseError.StoreIdRequired);
        if (r.Amount <= 0)
            throw new ApiException(ResponseError.ValidationFailed);
        if (r.CreatedBy == Guid.Empty)
            throw new ApiException(ResponseError.StaffIdRequired);

        var existing = await _uow.Payments.GetByOrderIdAsync(r.OrderId);
        if (existing != null)
            throw new ApiException(ResponseError.PaymentAlreadyExistsForOrder);

        var now = DateTime.UtcNow;
        var payment = new PmtEntity
        {
            OrderId = r.OrderId,
            OrderCode = r.OrderCode,
            StoreId = r.StoreId,
            Method = PaymentMethod.Cash,
            Amount = r.Amount,
            Status = PaymentStatus.Paid,
            TransactionCode = $"CASH-{now:yyyyMMddHHmmss}-{Guid.NewGuid():N}"[..48],
            CreatedBy = r.CreatedBy,
            PaidAt = now,
            CreatedAt = now
        };

        await _uow.Payments.AddAsync(payment);
        await _uow.SaveChangesAsync();

        return ApiResponse<Guid>.Success(payment.Id);
    }
}

public record InitVnPayPaymentCommand(InitVnPayInternalRequest Request) : IRequest<ApiResponse<CreateVnPayPaymentResponse>>;

public class InitVnPayPaymentCommandHandler : IRequestHandler<InitVnPayPaymentCommand, ApiResponse<CreateVnPayPaymentResponse>>
{
    private readonly IUnitOfWork _uow;
    private readonly IConfiguration _configuration;

    public InitVnPayPaymentCommandHandler(IUnitOfWork uow, IConfiguration configuration)
    {
        _uow = uow;
        _configuration = configuration;
    }

    public async Task<ApiResponse<CreateVnPayPaymentResponse>> Handle(InitVnPayPaymentCommand request, CancellationToken cancellationToken)
    {
        var r = request.Request;
        var cfg = _configuration.GetSection("VnPay");
        var baseUrl = cfg["BaseUrl"] ?? "";
        var tmn = cfg["TmnCode"] ?? "";
        var secret = cfg["HashSecret"] ?? "";
        var ipnUrl = cfg["IpnUrl"] ?? "";

        if (string.IsNullOrWhiteSpace(baseUrl) || string.IsNullOrWhiteSpace(tmn) || string.IsNullOrWhiteSpace(secret))
            throw new ApiException(ResponseError.ValidationFailed);

        if (r.OrderId == Guid.Empty || string.IsNullOrWhiteSpace(r.OrderCode) || r.StoreId == Guid.Empty)
            throw new ApiException(ResponseError.ValidationFailed);
        if (r.Amount <= 0 || r.CreatedBy == Guid.Empty)
            throw new ApiException(ResponseError.ValidationFailed);
        if (string.IsNullOrWhiteSpace(r.ReturnUrl))
            throw new ApiException(ResponseError.ValidationFailed);

        var existing = await _uow.Payments.GetByOrderIdAsync(r.OrderId);
        if (existing is { Status: PaymentStatus.Paid })
            throw new ApiException(ResponseError.PaymentAlreadyExistsForOrder);

        PmtEntity payment;
        if (existing is { Status: PaymentStatus.Pending, Method: PaymentMethod.VnPay })
            payment = existing;
        else if (existing != null)
            throw new ApiException(ResponseError.PaymentAlreadyExistsForOrder);
        else
        {
            var now = DateTime.UtcNow;
            payment = new PmtEntity
            {
                OrderId = r.OrderId,
                OrderCode = r.OrderCode,
                StoreId = r.StoreId,
                Method = PaymentMethod.VnPay,
                Amount = r.Amount,
                Status = PaymentStatus.Pending,
                CreatedBy = r.CreatedBy,
                PaidAt = null,
                CreatedAt = now
            };
            await _uow.Payments.AddAsync(payment);
            await _uow.SaveChangesAsync();
        }

        var txnRef = payment.Id.ToString("N");
        var amountVnd100 = (long)(payment.Amount * 100m);
        var orderInfo = $"Thanh toan don {payment.OrderCode}";
        var url = VnPayUrlBuilder.BuildPaymentUrl(
            baseUrl,
            tmn,
            secret,
            txnRef,
            amountVnd100,
            orderInfo,
            r.ReturnUrl,
            ipnUrl,
            r.ClientIp ?? "127.0.0.1",
            DateTime.UtcNow);

        return ApiResponse<CreateVnPayPaymentResponse>.Success(new CreateVnPayPaymentResponse
        {
            PaymentId = payment.Id,
            PaymentUrl = url,
            TransactionCode = txnRef
        });
    }
}
