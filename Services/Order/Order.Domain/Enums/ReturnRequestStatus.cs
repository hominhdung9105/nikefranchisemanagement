namespace Order.Domain.Enums
{
    public enum ReturnRequestStatus : byte
    {
        Pending = 1,
        Approved = 2,
        Rejected = 3,
        Completed = 4
    }
}
