namespace PurchaseOrder.Domain.Enums
{
    public enum PurchaseOrderStatus : byte
    {
        Draft = 1,
        Submitted = 2,
        Approved = 3,
        Rejected = 6,    // ← Status 6 cho reject
        Shipped = 4,     // ← Status 4 cho shipped
        Delivered = 5    // ← Status 5 cho delivered
    }
}
