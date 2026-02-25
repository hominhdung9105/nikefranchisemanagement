using Payment.Domain.Enums;

namespace Payment.Application.Dtos.Payments.Responses
{
    public class PaymentDto
    {
        public Guid Id { get; set; }
        public Guid OrderId { get; set; }
        public PaymentMethod Method { get; set; }
        public decimal Amount { get; set; }
        public string? TransactionCode { get; set; }
        public PaymentTransactionStatus Status { get; set; }
        public DateTime? PaidAt { get; set; }
        public DateTime CreatedAt { get; set; }
    }
}
