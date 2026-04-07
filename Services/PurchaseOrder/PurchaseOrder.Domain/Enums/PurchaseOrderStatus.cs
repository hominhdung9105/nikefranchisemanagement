namespace PurchaseOrder.Domain.Enums
{
    public enum PurchaseOrderStatus : byte
    {
        Draft = 1,
        Submitted = 2,
        Approved = 3,
        Shipped = 4,
        Delivered = 5,
        Rejected = 6,
        PendingFranchiseeApproval = 7,
        CancelledByFranchisee = 8,
        AwaitingPayment = 9,
        Paid = 10
    }
}
