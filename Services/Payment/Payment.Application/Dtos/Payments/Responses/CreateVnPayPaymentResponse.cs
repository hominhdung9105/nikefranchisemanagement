namespace Payment.Application.Dtos.Payments.Responses
{
    public class CreateVnPayPaymentResponse
    {
        public Guid PaymentId { get; set; }
        public string PaymentUrl { get; set; } = string.Empty;
        public string TransactionCode { get; set; } = string.Empty;
    }
}
