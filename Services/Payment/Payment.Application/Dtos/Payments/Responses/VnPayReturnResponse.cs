namespace Payment.Application.Dtos.Payments.Responses
{
    public class VnPayReturnResponse
    {
        public bool IsValidSignature { get; set; }
        public bool IsSuccess { get; set; }
        public string? TransactionRef { get; set; }
        public string? TransactionNo { get; set; }
        public string? ResponseCode { get; set; }
        public string? OrderInfo { get; set; }
        public long? Amount { get; set; }
        public Guid? OrderId { get; set; }
        public string? Message { get; set; }
    }
}
