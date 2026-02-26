namespace Payment.Domain.Enums
{
    public enum RefundStatus : byte
    {
        Pending = 1,
        Processed = 2,
        Failed = 3
    }
}
