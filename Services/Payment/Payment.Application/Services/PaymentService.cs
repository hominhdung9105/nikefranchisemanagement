using System.Text.Json;
using Microsoft.Extensions.Options;
using Microsoft.Extensions.Logging;
using Payment.Application.Dtos.Payments.Requests;
using Payment.Application.Dtos.Payments.Responses;
using Payment.Application.Interfaces.Services;
using Payment.Application.Options;
using Payment.Application.Interface.Repositories;
using Payment.Domain.Enums;
using Shared.EventBus.Abstractions;
using Shared.EventBus.Events;

namespace Payment.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _uow;
        private readonly IVnPayService _vnPay;
        private readonly IEventBus _eventBus;
        private readonly VnPayOptions _vnPayOptions;
        private readonly ILogger<PaymentService> _logger;

        public PaymentService(
            IUnitOfWork uow,
            IVnPayService vnPay,
            IEventBus eventBus,
            IOptions<VnPayOptions> vnPayOptions,
            ILogger<PaymentService> logger)
        {
            _uow = uow;
            _vnPay = vnPay;
            _eventBus = eventBus;
            _vnPayOptions = vnPayOptions.Value;
            _logger = logger;
        }

        public async Task<PaymentDto?> GetByIdAsync(Guid id)
        {
            var payment = await _uow.Payments.GetByIdAsync(id);
            return payment is null ? null : ToDto(payment);
        }

        public async Task<PaymentDto?> GetByOrderIdAsync(Guid orderId)
        {
            var payment = await _uow.Payments.GetByOrderIdAsync(orderId);
            return payment is null ? null : ToDto(payment);
        }

        public async Task<PaymentDto> CreateOfflinePaymentAsync(CreateOfflinePaymentRequest request)
        {
            var method = (PaymentMethod)request.Method;
            if (method == PaymentMethod.VNPay || method == PaymentMethod.Momo)
                throw new InvalidOperationException("Use online payment endpoints for VNPay/MoMo");

            var existing = await _uow.Payments.GetByOrderIdAsync(request.OrderId);
            if (existing is not null)
                return ToDto(existing);

            var payment = new Payment.Domain.Entities.Payment
            {
                OrderId = request.OrderId,
                Amount = request.Amount,
                Method = method,
                TransactionCode = request.TransactionCode,
                Status = PaymentTransactionStatus.Success,
                PaidAt = DateTime.UtcNow,
                GatewayResponse = null
            };

            await _uow.Payments.AddAsync(payment);
            await _uow.SaveChangesAsync();

            await PublishPaymentCompletedAsync(payment);
            return ToDto(payment);
        }

        public async Task<CreateVnPayPaymentResponse> CreateVnPayPaymentAsync(CreateVnPayPaymentRequest request, string clientIp)
        {
            var existing = await _uow.Payments.GetByOrderIdAsync(request.OrderId);
            if (existing is not null)
            {
                return new CreateVnPayPaymentResponse
                {
                    PaymentId = existing.Id,
                    TransactionCode = existing.TransactionCode ?? existing.Id.ToString("N"),
                    PaymentUrl = existing.TransactionCode is null
                        ? string.Empty
                        : _vnPay.CreatePaymentUrl(
                            existing.TransactionCode,
                            existing.Amount,
                            request.OrderInfo,
                            request.ReturnUrl ?? _vnPayOptions.ReturnUrl,
                            clientIp,
                            existing.CreatedAt)
                };
            }

            var transactionRef = Guid.NewGuid().ToString("N");

            var payment = new Payment.Domain.Entities.Payment
            {
                OrderId = request.OrderId,
                Amount = request.Amount,
                Method = PaymentMethod.VNPay,
                TransactionCode = transactionRef,
                Status = PaymentTransactionStatus.Pending,
                GatewayResponse = null,
                PaidAt = null
            };

            await _uow.Payments.AddAsync(payment);
            await _uow.SaveChangesAsync();

            var url = _vnPay.CreatePaymentUrl(
                transactionRef,
                request.Amount,
                request.OrderInfo,
                request.ReturnUrl ?? _vnPayOptions.ReturnUrl,
                clientIp,
                payment.CreatedAt);

            return new CreateVnPayPaymentResponse
            {
                PaymentId = payment.Id,
                TransactionCode = transactionRef,
                PaymentUrl = url
            };
        }

        public async Task<PaymentDto> ProcessVnPayIpnAsync(IReadOnlyDictionary<string, string?> queryParams)
        {
            if (!_vnPay.ValidateSignature(queryParams))
                throw new InvalidOperationException("Invalid VNPay signature");

            var txnRef = _vnPay.GetTransactionRef(queryParams);
            if (string.IsNullOrWhiteSpace(txnRef))
                throw new InvalidOperationException("Missing vnp_TxnRef");

            var payment = await _uow.Payments.GetByTransactionCodeAsync(txnRef);
            if (payment is null)
                throw new InvalidOperationException("Payment not found");

            // SECURITY: Verify amount from gateway matches payment amount
            if (queryParams.TryGetValue("vnp_Amount", out var amountStr))
            {
                // VNPay sends amount in smallest unit (VND * 100)
                if (long.TryParse(amountStr, out var vnpayAmount))
                {
                    var expectedAmount = (long)(payment.Amount * 100); // Convert to VNPay format
                    if (vnpayAmount != expectedAmount)
                    {
                        _logger.LogError("🚨 SECURITY ALERT: Amount mismatch! Payment {PaymentId}, Expected: {Expected}, Received: {Received}",
                            payment.Id, expectedAmount, vnpayAmount);
                        throw new InvalidOperationException($"Payment amount mismatch. Expected {expectedAmount}, received {vnpayAmount}");
                    }
                }
            }

            var gatewayJson = JsonSerializer.Serialize(queryParams, new JsonSerializerOptions { WriteIndented = false });
            payment.GatewayResponse = gatewayJson;

            var success = _vnPay.IsSuccess(queryParams);

            if (payment.Status == PaymentTransactionStatus.Success)
            {
                await _uow.Payments.UpdateAsync(payment);
                await _uow.SaveChangesAsync();
                return ToDto(payment);
            }

            if (success)
            {
                payment.Status = PaymentTransactionStatus.Success;
                payment.PaidAt = DateTime.UtcNow;

                await _uow.Payments.UpdateAsync(payment);
                await _uow.SaveChangesAsync();

                // CORE FLOW 1 - STEP 7: Publish PaymentCompleted event
                await PublishPaymentCompletedAsync(payment);

                _logger.LogInformation("✅ [STEP 7] PaymentCompleted event published for payment {PaymentId}, order {OrderId}",
                    payment.Id, payment.OrderId);
            }
            else
            {
                payment.Status = PaymentTransactionStatus.Failed;
                await _uow.Payments.UpdateAsync(payment);
                await _uow.SaveChangesAsync();

                // CORE FLOW 1 - STEP 7: Publish PaymentFailed event
                await PublishPaymentFailedAsync(payment, queryParams);

                _logger.LogWarning("❌ [STEP 7] PaymentFailed event published for payment {PaymentId}, order {OrderId}",
                    payment.Id, payment.OrderId);
            }

            return ToDto(payment);
        }

        private async Task PublishPaymentCompletedAsync(Payment.Domain.Entities.Payment payment)
        {
            if (payment.PaidAt is null)
                return;

            var evt = new PaymentCompletedIntegrationEvent
            {
                PaymentId = payment.Id,
                OrderId = payment.OrderId,
                OrderNumber = payment.OrderNumber,
                Amount = payment.Amount,
                TransactionId = payment.TransactionCode ?? payment.Id.ToString(),
                PaymentMethod = payment.Method.ToString()
            };

            await _eventBus.PublishAsync(evt);
            _logger.LogInformation("📤 [STEP 7] Published PaymentCompleted event for order {OrderNumber}", payment.OrderNumber);
        }

        private async Task PublishPaymentFailedAsync(Payment.Domain.Entities.Payment payment, IReadOnlyDictionary<string, string?> queryParams)
        {
            // Extract failure reason from VNPay response
            string reason = "Payment failed at gateway";
            if (queryParams.TryGetValue("vnp_ResponseCode", out var responseCode))
            {
                reason = $"VNPay response code: {responseCode}";
            }

            var evt = new PaymentFailedIntegrationEvent
            {
                PaymentId = payment.Id,
                OrderId = payment.OrderId,
                OrderNumber = payment.OrderNumber,
                Reason = reason
            };

            await _eventBus.PublishAsync(evt);
            _logger.LogWarning("📤 [STEP 7] Published PaymentFailed event for order {OrderNumber}. Reason: {Reason}",
                payment.OrderNumber, reason);
        }

        private static PaymentDto ToDto(Payment.Domain.Entities.Payment p)
        {
            return new PaymentDto
            {
                Id = p.Id,
                OrderId = p.OrderId,
                Amount = p.Amount,
                Method = p.Method,
                TransactionCode = p.TransactionCode,
                Status = p.Status,
                PaidAt = p.PaidAt,
                CreatedAt = p.CreatedAt
            };
        }
    }
}
