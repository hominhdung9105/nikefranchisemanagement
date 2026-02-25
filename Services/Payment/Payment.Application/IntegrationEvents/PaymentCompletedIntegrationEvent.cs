using Payment.Domain.Enums;
using Shared.EventBus.Abstractions;

namespace Payment.Application.IntegrationEvents
{
    public class PaymentCompletedIntegrationEvent : IntegrationEvent
    {
        public Guid PaymentId { get; set; }
        public Guid OrderId { get; set; }
        public decimal Amount { get; set; }
        public PaymentMethod Method { get; set; }
        public string? TransactionCode { get; set; }
        public DateTime PaidAt { get; set; }
    }
}
