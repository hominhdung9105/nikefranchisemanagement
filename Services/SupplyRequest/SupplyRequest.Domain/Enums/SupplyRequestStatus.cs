namespace SupplyRequest.Domain.Enums
{
    public enum SupplyRequestStatus : byte
    {
        Draft = 1,
        Submitted = 2,
        Approved = 3,
        Rejected = 4,
        Fulfilled = 5
    }
}
