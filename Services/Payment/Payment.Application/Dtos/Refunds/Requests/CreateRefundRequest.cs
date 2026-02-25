namespace Payment.Application.Dtos.Refunds.Requests
{
    public class CreateRefundRequest
    {
        public Guid PaymentId { get; set; }
        public Guid ReturnRequestId { get; set; }
        public decimal Amount { get; set; }
        public string Reason { get; set; } = string.Empty;
    }
}
