using Inventory.Domain.Enums;
using Shared.Common.Dtos;

namespace Inventory.Application.Features.Common.Dtos;

public class StoreResponse
{
    public Guid Id { get; set; }
    public Guid FranchiseeId { get; set; }
    public Guid ContractId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string AddressLine { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string? Region { get; set; }
    public decimal Area { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
    public Guid? AssignedInspectorId { get; set; }
    public DateTime? AssignedInspectorAt { get; set; }
    public string Status { get; set; } = string.Empty;
    public DateTime CreatedAt { get; set; }
}

public class StoreCountResponse
{
    public int Count { get; set; }
}

public class StoreValidationResponse
{
    public bool IsValid { get; set; }
    public string Message { get; set; } = string.Empty;
}

public class CreateStoreRequest
{
    public Guid FranchiseeId { get; set; }
    public Guid ContractId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string AddressLine { get; set; } = string.Empty;
    public string City { get; set; } = string.Empty;
    public string? Region { get; set; }
    public decimal Area { get; set; }
    public string? Phone { get; set; }
    public string? Email { get; set; }
}

public class UpdateStoreStatusRequest
{
    /// <summary>
    /// Target status. Valid transitions:
    /// Construction → Finishing → Inspection → Operational
    /// Operational ↔ Suspended; Operational/Suspended → Closed
    /// </summary>
    public StoreStatus ToStatus { get; set; }
    public string? Note { get; set; }
}

public class AdminStoreSearchRequest : PaginationRequest
{
    public string? SearchTerm { get; set; }
    public StoreStatus? Status { get; set; }
    public Guid? FranchiseeId { get; set; }

    public AdminStoreSearchRequest()
    {
        PageSize = 10;
    }

    public int PageIndex
    {
        get => Page;
        set => Page = value;
    }
}
