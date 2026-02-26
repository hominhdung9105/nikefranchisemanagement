namespace Order.Domain.Enums
{
    public enum OrderStatus : byte
    {
        Pending = 1,
        Confirmed = 2,
        Processing = 3,
        ReadyForPickup = 4,
        Shipped = 5,
        Delivered = 6,
        Cancelled = 7,
        ReturnRequested = 8,
        Returned = 9,
        PaymentFailed = 10
    }
}
