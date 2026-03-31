using Inventory.Domain.Entities;

namespace Inventory.Application.Features.Common.Dtos;

public static class StoreExtensions
{
    public static StoreResponse ToResponse(this Store store) => new()
    {
        Id          = store.Id,
        FranchiseeId = store.FranchiseeId,
        ContractId  = store.ContractId,
        Name        = store.Name,
        AddressLine = store.AddressLine,
        City        = store.City,
        Region      = store.Region,
        Area        = store.Area,
        Phone       = store.Phone,
        Email       = store.Email,
        AssignedInspectorId = store.AssignedInspectorId,
        AssignedInspectorAt = store.AssignedInspectorAt,
        Status      = store.Status.ToString(),
        CreatedAt   = store.CreatedAt
    };
}
