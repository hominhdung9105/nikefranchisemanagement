namespace Payment.Domain.Enums
{
    public enum PaymentTransactionStatus : byte
    {
        Pending = 1,
        Success = 2,
        Failed = 3,
        Cancelled = 4
    }
}
