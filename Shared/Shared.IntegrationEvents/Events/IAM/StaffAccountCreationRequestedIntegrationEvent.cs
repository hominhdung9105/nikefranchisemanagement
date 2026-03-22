using Shared.EventBus.Abstractions;

namespace Shared.IntegrationEvents.Events.IAM;

/// <summary>
/// Franchise service publishes this event khi franchisee tạo staff/manager account.
/// IAM service sẽ xử lý: tạo user account và trả về FranchiseeStaffCreatedIntegrationEvent.
/// </summary>
public sealed class StaffAccountCreationRequestedIntegrationEvent : IntegrationEvent
{
    public Guid FranchiseeId  { get; init; }
    public Guid StoreId       { get; init; }
    public string FullName    { get; init; } = string.Empty;
    public string Email       { get; init; } = string.Empty;
    public string Role        { get; init; } = string.Empty;   // "Manager" | "Staff"
}
