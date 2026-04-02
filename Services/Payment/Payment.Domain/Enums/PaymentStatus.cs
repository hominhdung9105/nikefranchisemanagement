namespace Payment.Domain.Enums
{
    public enum PaymentStatus : byte
    {
        Pending = 0,
        Paid = 1,
        Failed = 2
    }
}
