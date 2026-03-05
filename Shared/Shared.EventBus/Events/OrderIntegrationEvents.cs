using Shared.EventBus.Abstractions;

namespace Shared.EventBus.Events
{
    // TODO: Define new integration events for Franchise Management flows
    // For now, the old online-order flow events have been removed.
    // New events to consider:
    // - POS order completed → trigger inventory deduction, royalty calculation
    // - PurchaseOrder approved → notify franchisee
    // - PurchaseOrder delivered → update inventory
}
