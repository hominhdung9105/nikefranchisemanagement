using Payment.Application.Dtos.Refunds.Requests;
using Payment.Application.Dtos.Refunds.Responses;
using Payment.Application.Interfaces.Services;
using Payment.Application.Interface.Repositories;
using Payment.Domain.Entities;
using Payment.Domain.Enums;

namespace Payment.Application.Services
{
    public class RefundService : IRefundService
    {
        private readonly IUnitOfWork _uow;

        public RefundService(IUnitOfWork uow)
        {
            _uow = uow;
        }

        public async Task<RefundDto?> GetByIdAsync(Guid id)
        {
            var refund = await _uow.Refunds.GetByIdAsync(id);
            return refund is null ? null : ToDto(refund);
        }

        public async Task<IReadOnlyList<RefundDto>> GetByPaymentIdAsync(Guid paymentId)
        {
            var refunds = await _uow.Refunds.GetRefundsByPaymentIdAsync(paymentId);
            return refunds.Select(ToDto).ToList();
        }

        public async Task<RefundDto> CreateRefundAsync(CreateRefundRequest request)
        {
            var payment = await _uow.Payments.GetPaymentWithRefundsAsync(request.PaymentId);
            if (payment is null)
                throw new InvalidOperationException("Payment not found");
            if (payment.Status != PaymentTransactionStatus.Success)
                throw new InvalidOperationException("Only successful payments can be refunded");

            var existingRefund = await _uow.Refunds.GetRefundByReturnRequestIdAsync(request.ReturnRequestId);
            if (existingRefund is not null)
                return ToDto(existingRefund);

            var refundedAmount = payment.Refunds
                .Where(r => r.Status != RefundStatus.Failed)
                .Sum(r => r.Amount);

            if (refundedAmount + request.Amount > payment.Amount)
                throw new InvalidOperationException("Refund amount exceeds payment amount");

            var refund = new Refund
            {
                PaymentId = payment.Id,
                ReturnRequestId = request.ReturnRequestId,
                Amount = request.Amount,
                Reason = request.Reason,
                Status = RefundStatus.Processed,
                ProcessedAt = DateTime.UtcNow
            };

            await _uow.Refunds.AddAsync(refund);
            await _uow.SaveChangesAsync();

            return ToDto(refund);
        }

        private static RefundDto ToDto(Refund r)
        {
            return new RefundDto
            {
                Id = r.Id,
                PaymentId = r.PaymentId,
                ReturnRequestId = r.ReturnRequestId,
                Amount = r.Amount,
                Reason = r.Reason,
                Status = r.Status,
                ProcessedAt = r.ProcessedAt,
                CreatedAt = r.CreatedAt
            };
        }
    }
}
