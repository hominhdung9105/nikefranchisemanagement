using MediatR;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Payment.Application.Dtos.Payments.Requests;
using Payment.Application.Dtos.Payments.Responses;
using Payment.Application.Interface.Repositories;
using Payment.Application.Interface.Services;
using Payment.Application.Services;
using Payment.Domain.Enums;
using PmtEntity = Payment.Domain.Entities.Payment;
using PmtEntityOutbox = Payment.Domain.Entities.PaymentOutboxMessage;
using Shared.Common;
using Shared.Common.Exceptions;
using System.Text.Json;
using System.Net;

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
            TargetType = r.TargetType,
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
        var fallbackReturnUrl = string.Equals(r.TargetType, "PurchaseOrder", StringComparison.OrdinalIgnoreCase)
            ? (cfg["PurchaseOrderReturnUrl"] ?? cfg["ReturnUrl"] ?? "")
            : (cfg["ReturnUrl"] ?? "");

        if (string.IsNullOrWhiteSpace(baseUrl) || string.IsNullOrWhiteSpace(tmn) || string.IsNullOrWhiteSpace(secret))
            throw new ApiException(ResponseError.ValidationFailed);

        if (r.OrderId == Guid.Empty || string.IsNullOrWhiteSpace(r.OrderCode) || r.StoreId == Guid.Empty)
            throw new ApiException(ResponseError.ValidationFailed);
        if (r.Amount <= 0 || r.CreatedBy == Guid.Empty)
            throw new ApiException(ResponseError.ValidationFailed);
        if (string.IsNullOrWhiteSpace(r.ReturnUrl) && string.IsNullOrWhiteSpace(fallbackReturnUrl))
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
                TargetType = r.TargetType,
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
        var effectiveReturnUrl = BuildProcessingReturnUrl(ipnUrl, r.ReturnUrl, fallbackReturnUrl);
        var url = VnPayUrlBuilder.BuildPaymentUrl(
            baseUrl,
            tmn,
            secret,
            txnRef,
            amountVnd100,
            orderInfo,
            effectiveReturnUrl,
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

    private static string BuildProcessingReturnUrl(string ipnUrl, string requestedReturnUrl, string fallbackReturnUrl)
    {
        var redirectUrl = string.IsNullOrWhiteSpace(requestedReturnUrl) ? fallbackReturnUrl : requestedReturnUrl.Trim();
        if (string.IsNullOrWhiteSpace(redirectUrl))
            return requestedReturnUrl;

        if (!Uri.TryCreate(ipnUrl, UriKind.Absolute, out var ipnUri))
            return redirectUrl;

        var builder = new UriBuilder(ipnUri);
        var normalizedPath = builder.Path.TrimEnd('/');
        builder.Path = normalizedPath.EndsWith("/ipn", StringComparison.OrdinalIgnoreCase)
            ? normalizedPath[..^4] + "/return"
            : normalizedPath + "/return";

        var redirectParam = $"redirect={WebUtility.UrlEncode(redirectUrl)}";
        builder.Query = string.IsNullOrWhiteSpace(builder.Query)
            ? redirectParam
            : builder.Query.TrimStart('?') + "&" + redirectParam;

        return builder.Uri.ToString();
    }
}

public record ProcessVnPayIpnCommand(IReadOnlyDictionary<string, string> Payload) : IRequest<VnPayIpnResult>;

public class ProcessVnPayIpnCommandHandler : IRequestHandler<ProcessVnPayIpnCommand, VnPayIpnResult>
{
    private readonly IUnitOfWork _uow;
    private readonly IConfiguration _configuration;
    private readonly ILogger<ProcessVnPayIpnCommandHandler> _logger;

    public ProcessVnPayIpnCommandHandler(
        IUnitOfWork uow,
        IConfiguration configuration,
        ILogger<ProcessVnPayIpnCommandHandler> logger)
    {
        _uow = uow;
        _configuration = configuration;
        _logger = logger;
    }

    public async Task<VnPayIpnResult> Handle(ProcessVnPayIpnCommand request, CancellationToken cancellationToken)
    {
        var secret = _configuration["VnPay:HashSecret"] ?? string.Empty;
        if (!VnPayUrlBuilder.ValidateSignature(request.Payload, secret, out var txnRef, out var amountVnd100, out var responseCode))
        {
            _logger.LogWarning("VNPAY IPN invalid signature");
            return VnPayIpnResult.Json(200, "{\"RspCode\":\"97\",\"Message\":\"Invalid signature\"}");
        }

        if (string.IsNullOrEmpty(txnRef) || !Guid.TryParseExact(txnRef, "N", out var paymentId))
            return VnPayIpnResult.Json(200, "{\"RspCode\":\"01\",\"Message\":\"Invalid txn\"}");

        var payment = await _uow.Payments.GetByIdAsync(paymentId);
        if (payment == null)
            return VnPayIpnResult.Json(200, "{\"RspCode\":\"01\",\"Message\":\"Payment not found\"}");

        var expectedAmount = (long)(payment.Amount * 100m);
        if (amountVnd100 != expectedAmount)
        {
            _logger.LogWarning("VNPAY amount mismatch for payment {PaymentId}", paymentId);
            return VnPayIpnResult.Json(200, "{\"RspCode\":\"04\",\"Message\":\"Invalid amount\"}");
        }

        if (payment.Status == PaymentStatus.Paid)
            return VnPayIpnResult.Json(200, "{\"RspCode\":\"00\",\"Message\":\"Confirm Success\"}");

        if (responseCode != "00")
        {
            if (payment.Status == PaymentStatus.Failed)
                return VnPayIpnResult.Json(200, "{\"RspCode\":\"00\",\"Message\":\"Confirm Success\"}");

            payment.Status = PaymentStatus.Failed;
            await _uow.Payments.UpdateAsync(payment);
            await _uow.SaveChangesAsync();
            return VnPayIpnResult.Json(200, "{\"RspCode\":\"00\",\"Message\":\"Confirm Success\"}");
        }

        request.Payload.TryGetValue("vnp_TransactionNo", out var txnNo);

        await _uow.BeginTransactionAsync();
        try
        {
            payment.Status = PaymentStatus.Paid;
            payment.TransactionCode = string.IsNullOrEmpty(txnNo) ? txnRef : txnNo;
            payment.PaidAt = DateTime.UtcNow;

            var outboxExists = await _uow.OutboxMessages.ExistsForAggregateAsync(
                nameof(PmtEntity),
                payment.Id,
                PmtEntityOutbox.OrderPaidType,
                cancellationToken);

            if (!outboxExists)
            {
                await _uow.OutboxMessages.AddAsync(new PmtEntityOutbox
                {
                    AggregateType = nameof(PmtEntity),
                    AggregateId = payment.Id,
                    Type = PmtEntityOutbox.OrderPaidType,
                    Payload = JsonSerializer.Serialize(new OrderPaidOutboxPayload
                    {
                        OrderId = payment.OrderId,
                        TargetType = payment.TargetType
                    })
                }, cancellationToken);
            }

            await _uow.Payments.UpdateAsync(payment);
            await _uow.SaveChangesAsync();
            await _uow.CommitTransactionAsync();
        }
        catch (Exception ex)
        {
            await _uow.RollbackTransactionAsync();
            _logger.LogError(ex, "Failed to persist payment completion outbox for payment {PaymentId}", payment.Id);
            return VnPayIpnResult.Json(500, "{\"RspCode\":\"99\",\"Message\":\"Payment persistence failed\"}");
        }

        return VnPayIpnResult.Json(200, "{\"RspCode\":\"00\",\"Message\":\"Confirm Success\"}");
    }

    private sealed class OrderPaidOutboxPayload
    {
        public Guid OrderId { get; init; }
        public string TargetType { get; init; } = "Order";
    }
}

public record VnPayIpnResult(int StatusCode, string Body, string ContentType)
{
    public static VnPayIpnResult Json(int statusCode, string body)
        => new(statusCode, body, "application/json");
}
