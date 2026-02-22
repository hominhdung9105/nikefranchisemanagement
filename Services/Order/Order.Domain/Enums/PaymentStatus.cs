namespace Order.Domain.Enums
{
    public enum PaymentStatus : byte
    {
        Pending = 1,
        Paid = 2,
        PartiallyRefunded = 3,
        FullyRefunded = 4
    }
}
