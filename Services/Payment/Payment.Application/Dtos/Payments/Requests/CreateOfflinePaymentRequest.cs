namespace Payment.Application.Dtos.Payments.Requests
{
    public class CreateOfflinePaymentRequest
    {
        public Guid OrderId { get; set; }
        public decimal Amount { get; set; }
        public byte Method { get; set; }
        public string? TransactionCode { get; set; }
    }
}
