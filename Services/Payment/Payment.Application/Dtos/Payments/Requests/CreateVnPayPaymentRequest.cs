namespace Payment.Application.Dtos.Payments.Requests
{
    public class CreateVnPayPaymentRequest
    {
        public Guid OrderId { get; set; }
        public decimal Amount { get; set; }
        public string OrderInfo { get; set; } = string.Empty;
        public string? ReturnUrl { get; set; }
    }
}
