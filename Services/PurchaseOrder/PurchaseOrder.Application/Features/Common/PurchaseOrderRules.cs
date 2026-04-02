using PurchaseOrder.Domain.Enums;
using POEntity = PurchaseOrder.Domain.Entities.PurchaseOrder;

namespace PurchaseOrder.Application.Features.Common;

internal static class PurchaseOrderRules
{
    internal static readonly TimeSpan EditableWindow = TimeSpan.FromMinutes(60);

    /// <summary>
    /// Franchisee self-created PO: editable within 60 minutes, while still Submitted.
    /// </summary>
    internal static bool CanEdit(POEntity purchaseOrder, DateTime utcNow)
    {
        return purchaseOrder.Status == PurchaseOrderStatus.Submitted
            && purchaseOrder.CreatedAt.Add(EditableWindow) >= utcNow;
    }

    /// <summary>
    /// Manager-created PO: Franchisee can edit within 60 minutes of creation,
    /// while status is PendingFranchiseeApproval or Submitted.
    /// </summary>
    internal static bool CanEditManagerCreatedPO(POEntity purchaseOrder, DateTime utcNow)
    {
        return (purchaseOrder.Status == PurchaseOrderStatus.PendingFranchiseeApproval
                || purchaseOrder.Status == PurchaseOrderStatus.Submitted)
            && purchaseOrder.CreatedAt.Add(EditableWindow) >= utcNow;
    }
}
