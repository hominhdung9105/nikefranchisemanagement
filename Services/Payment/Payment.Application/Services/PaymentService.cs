using Payment.Application.Dtos.Payments.Responses;
using Payment.Application.Interface.Repositories;
using Payment.Domain.Enums;
using Payment.Application.Interfaces.Services;
using Microsoft.Extensions.Logging;

namespace Payment.Application.Services
{
    public class PaymentService : IPaymentService
    {
        private readonly IUnitOfWork _uow;
        private readonly ILogger<PaymentService> _logger;

        public PaymentService(IUnitOfWork uow, ILogger<PaymentService> logger)
        {
            _uow = uow;
            _logger = logger;
        }

        public async Task<PaymentDto?> GetByIdAsync(Guid id)
        {
            var payment = await _uow.Payments.GetByIdAsync(id);
            return payment == null ? null : ToDto(payment);
        }

        public async Task<PaymentDto?> GetByOrderIdAsync(Guid orderId)
        {
            var payment = await _uow.Payments.GetByOrderIdAsync(orderId);
            return payment == null ? null : ToDto(payment);
        }

        /// <summary>
        /// Create POS payment record — payment is always immediate and Paid
        /// </summary>
        public async Task<PaymentDto> CreatePosPaymentAsync(
            Guid orderId, string orderCode, Guid storeId,
            PaymentMethod method, decimal amount, Guid createdBy,
            string? transactionCode = null)
        {
            var payment = new Payment.Domain.Entities.Payment
            {
                OrderId = orderId,
                OrderCode = orderCode,
                StoreId = storeId,
                Method = method,
                Amount = amount,
                Status = PaymentStatus.Paid,
                TransactionCode = transactionCode,
                CreatedBy = createdBy,
                PaidAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };

            await _uow.Payments.AddAsync(payment);
            await _uow.SaveChangesAsync();

            _logger.LogInformation("POS Payment created: {PaymentId} for Order: {OrderCode}", payment.Id, orderCode);

            return ToDto(payment);
        }

        private PaymentDto ToDto(Payment.Domain.Entities.Payment payment)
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
}
