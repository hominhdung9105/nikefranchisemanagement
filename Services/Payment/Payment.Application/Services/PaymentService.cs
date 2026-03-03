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

        /// <summary>
        /// Internal API: Create payment record for an order (called by Order Service after checkout)
        /// This replaces the event-driven approach for simpler development/testing
        /// </summary>
        public async Task<PaymentDto> CreatePaymentRecordAsync(CreatePaymentRecordRequest request)
        {
            _logger.LogInformation("📝 Creating payment record for order {OrderNumber} (ID: {OrderId})",
                request.OrderNumber, request.OrderId);

            // Idempotency: Check if payment already exists
            var existing = await _uow.Payments.GetByOrderIdAsync(request.OrderId);
            if (existing is not null)
            {
                _logger.LogWarning("⚠️ Payment already exists for order {OrderId}. Returning existing.", request.OrderId);
                return ToDto(existing);
            }

            // Map PaymentMethod string to enum
            PaymentMethod paymentMethod = request.PaymentMethod?.ToUpperInvariant() switch
            {
                "COD" or "CASHONDELIVERY" => PaymentMethod.COD,
                "MOMO" => PaymentMethod.Momo,
                _ => PaymentMethod.VNPay // Default to VNPay for "Online", "VNPay", etc.
            };

            var payment = new Payment.Domain.Entities.Payment
            {
                Id = Guid.NewGuid(),
                OrderId = request.OrderId,
                OrderNumber = request.OrderNumber,
                Amount = request.Amount,
                Method = paymentMethod,
                Status = PaymentTransactionStatus.Pending,
                CreatedAt = DateTime.UtcNow,
                ExpiresAt = DateTime.UtcNow.AddMinutes(15)
            };

            // For COD, set transaction code immediately
            if (paymentMethod == PaymentMethod.COD)
            {
                payment.TransactionCode = $"COD-{request.OrderNumber}";
            }

            await _uow.Payments.AddAsync(payment);
            await _uow.SaveChangesAsync();

            _logger.LogInformation("✅ Payment {PaymentId} created for order {OrderNumber}. Method: {Method}",
                payment.Id, request.OrderNumber, paymentMethod);

            return ToDto(payment);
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
            // SECURITY: Check if payment record exists for this order
            // Payment record is created by OrderPlacedEventHandler when order is placed
            var existing = await _uow.Payments.GetByOrderIdAsync(request.OrderId);

            if (existing is null)
            {
                _logger.LogWarning("⚠️ Payment creation rejected: No payment record found for OrderId {OrderId}. " +
                    "Payment record should be created by OrderPlacedEventHandler.", request.OrderId);
                throw new InvalidOperationException($"Order {request.OrderId} not found or not ready for payment. " +
                    "Please ensure the order was created successfully.");
            }

            // SECURITY: Verify amount matches the order amount (with small tolerance for floating point)
            // VND has no decimal, so we round both values before comparing
            var expectedAmount = Math.Round(existing.Amount, 0);
            var requestAmount = Math.Round(request.Amount, 0);

            if (expectedAmount != requestAmount)
            {
                _logger.LogWarning("⚠️ Payment creation rejected: Amount mismatch for OrderId {OrderId}. " +
                    "Expected: {Expected}, Received: {Received}", 
                    request.OrderId, existing.Amount, request.Amount);
                throw new InvalidOperationException($"Amount mismatch. Expected {existing.Amount:N0} VND.");
            }

            // If payment already has transaction code (already initiated), return existing
            if (!string.IsNullOrEmpty(existing.TransactionCode))
            {
                _logger.LogInformation("Payment already initiated for OrderId {OrderId}, returning existing URL", request.OrderId);
                return new CreateVnPayPaymentResponse
                {
                    PaymentId = existing.Id,
                    TransactionCode = existing.TransactionCode,
                    PaymentUrl = _vnPay.CreatePaymentUrl(
                        existing.TransactionCode,
                        existing.Amount,
                        request.OrderInfo,
                        request.ReturnUrl ?? _vnPayOptions.ReturnUrl,
                        clientIp,
                        existing.CreatedAt)
                };
            }

            // Generate new transaction code and update payment
            var transactionRef = Guid.NewGuid().ToString("N");
            existing.TransactionCode = transactionRef;

            await _uow.Payments.UpdateAsync(existing);
            await _uow.SaveChangesAsync();

            var url = _vnPay.CreatePaymentUrl(
                transactionRef,
                existing.Amount, // Use amount from payment record, not from request
                request.OrderInfo,
                request.ReturnUrl ?? _vnPayOptions.ReturnUrl,
                clientIp,
                existing.CreatedAt);

            _logger.LogInformation("VNPay payment URL created for OrderId {OrderId}, TransactionCode: {TxnRef}", 
                request.OrderId, transactionRef);

            return new CreateVnPayPaymentResponse
            {
                PaymentId = existing.Id,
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

        public async Task<VnPayReturnResponse> VerifyVnPayReturnAsync(IReadOnlyDictionary<string, string?> queryParams)
        {
            var response = new VnPayReturnResponse();

            var isValid = _vnPay.ValidateSignature(queryParams);
            response.IsValidSignature = isValid;

            if (!isValid)
            {
                _logger.LogWarning("❌ Invalid VNPay return signature");
                response.Message = "Invalid signature";
                return response;
            }

            response.TransactionRef = _vnPay.GetTransactionRef(queryParams);
            response.TransactionNo = _vnPay.GetTransactionNo(queryParams);
            response.ResponseCode = _vnPay.GetResponseCode(queryParams);
            response.IsSuccess = _vnPay.IsSuccess(queryParams);

            if (queryParams.TryGetValue("vnp_OrderInfo", out var orderInfo))
                response.OrderInfo = orderInfo;

            if (queryParams.TryGetValue("vnp_Amount", out var amountStr) && long.TryParse(amountStr, out var vnpAmount))
                response.Amount = vnpAmount / 100;

            if (!string.IsNullOrWhiteSpace(response.TransactionRef))
            {
                var payment = await _uow.Payments.GetByTransactionCodeAsync(response.TransactionRef);
                if (payment is not null)
                    response.OrderId = payment.OrderId;
            }

            response.Message = response.IsSuccess
                ? "Payment completed successfully"
                : $"Payment failed. Response code: {response.ResponseCode}";

            _logger.LogInformation("VNPay return verified: TxnRef={TxnRef}, Success={Success}, ResponseCode={Code}",
                response.TransactionRef, response.IsSuccess, response.ResponseCode);

            return response;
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
