using PurchaseOrder.Domain.Enums;
using POEntity = PurchaseOrder.Domain.Entities.PurchaseOrder;

namespace PurchaseOrder.Application.Features.Common;

internal static class PurchaseOrderRules
{
    internal static readonly TimeSpan EditableWindow = TimeSpan.FromMinutes(60);

    internal static bool CanEdit(POEntity purchaseOrder, DateTime utcNow)
    {
        return purchaseOrder.Status == PurchaseOrderStatus.Submitted
            && purchaseOrder.CreatedAt.Add(EditableWindow) >= utcNow;
    }
}
