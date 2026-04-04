using Franchise.Application.Features.Common.Dtos;
using Shared.Common.Dtos;

namespace Franchise.Application.Interface.Services
{
    public interface IFranchiseIntegrationService
    {
        // Order Service calls
        Task<decimal> GetFranchiseeRevenueAsync(Guid franchiseeId, string period);
        Task<List<MonthlyRevenue>> GetMonthlyRevenueBreakdownAsync(Guid franchiseeId, int monthsBack);

        // Inventory Service calls
        Task<int> GetOperationalStoresCountAsync(Guid franchiseeId);
        Task<Dictionary<Guid, int>> GetOperationalStoresCountMapAsync(IReadOnlyCollection<Guid> franchiseeIds);
        Task<List<StoreInfoDto>> GetStoresByFranchiseeAsync(Guid franchiseeId);
        Task<List<StoreInfoDto>> GetStoresByInspectorAsync(Guid inspectorId);
        Task<bool> ValidateStoreOwnershipAsync(Guid storeId, Guid franchiseeId);
        Task<bool> ValidateInspectorStoreAssignmentAsync(Guid storeId, Guid inspectorId);
        Task<bool> IsStoreOperationalAsync(Guid storeId);
        Task<bool> AdvanceStoreStageAsync(Guid storeId, Guid changedBy, string? note);

        // Purchase Order Service calls
        Task<int> GetPendingPurchaseOrdersCountAsync(Guid franchiseeId);
        Task<CreatePurchaseOrderResponseDto?> CreatePurchaseOrderAsync(CreatePORequestDto request);
        Task<PagedResult<PurchaseOrderDto>> GetPurchaseOrdersByFranchiseeAsync(Guid franchiseeId, PurchaseOrderFilterDto filter);
        Task<PurchaseOrderDto?> GetPurchaseOrderByIdAsync(Guid id);

        // Product Service calls
        Task<bool> ValidateProductVariantsAsync(List<Guid> variantIds);
        Task<ProductVariantDetailsDto?> GetProductVariantDetailsAsync(Guid variantId);

        // IAM Service calls
        Task<List<StaffInfoDto>> GetStaffByStoresAsync(List<Guid> storeIds, string? role);
        Task<bool> ToggleUserStatusAsync(Guid userId, bool activate);
        Task<bool> CreateUserAccountAsync(CreateStaffAccountDto request);
        Task<bool> UpdateUserAccountAsync(Guid userId, UpdateStaffAccountDto request);
        Task ProvisionFranchiseeAccountAsync(Guid franchiseeId, Guid contractId);//TODO: Check later
    }

    // DTOs for integration
    public class StoreInfoDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string? Region { get; set; }
        public Guid? ManagerUserId { get; set; }
        public Guid? AssignedInspectorId { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ProductVariantDetailsDto
    {
        public string ProductName { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public decimal CurrentPrice { get; set; }
        public bool IsActive { get; set; }
    }

    public class StaffInfoDto
    {
        public Guid UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public Guid StoreId { get; set; }
        public List<string> Roles { get; set; } = new();
    }

    public class CreateStaffAccountDto
    {
        public string FullName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public Guid StoreId { get; set; }
    }

    public class UpdateStaffAccountDto
    {
        public string? Email { get; set; }
        public Guid? StoreId { get; set; }
        public string? Role { get; set; }
    }

    public class CreatePORequestDto
    {
        public Guid FranchiseeId { get; set; }
        public Guid StoreId { get; set; }
        public string? Note { get; set; }
        public List<POItemDto> Items { get; set; } = new();
    }

    public class POItemDto
    {
        public Guid ProductVariantId { get; set; }
        public int RequestedQuantity { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
    }

    public class CreatePurchaseOrderResponseDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
    }

    public class PurchaseOrderDto
    {
        public Guid Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public Guid StoreId { get; set; }
        public string StoreName { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public decimal TotalAmount { get; set; }
        public DateTime CreatedAt { get; set; }
        public List<PurchaseOrderItemDto> Items { get; set; } = new();
    }

    public class PurchaseOrderItemDto
    {
        public Guid ProductVariantId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public string SKU { get; set; } = string.Empty;
        public int RequestedQuantity { get; set; }
        public decimal UnitPrice { get; set; }
    }
}
