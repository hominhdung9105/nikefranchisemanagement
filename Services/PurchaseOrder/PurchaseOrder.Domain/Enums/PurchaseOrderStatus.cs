namespace PurchaseOrder.Domain.Enums
{
    public enum PurchaseOrderStatus : byte
    {
        Draft = 1,
        Submitted = 2,
        Approved = 3,
        Rejected = 4,
        Shipped = 5,
        Delivered = 6
    }
}
