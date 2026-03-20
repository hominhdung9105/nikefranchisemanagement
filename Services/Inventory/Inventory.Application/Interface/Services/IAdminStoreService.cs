using Inventory.Application.DTOs;

namespace Inventory.Application.Interface.Services
{
    public interface IAdminStoreService
    {
        /// <summary>Task 2.7 — Tạo Store mới sau khi hợp đồng FullySigned</summary>
        Task<OperationResult<StoreResponse>> CreateStoreAsync(CreateStoreRequest request, Guid adminUserId);

        /// <summary>Task 2.8 — Cập nhật giai đoạn Store (Construction → Finishing → … → Operational)</summary>
        Task<OperationResult<string>> UpdateStoreStatusAsync(Guid storeId, UpdateStoreStatusRequest request, Guid adminUserId);

        /// <summary>Get stores by franchisee ID</summary>
        Task<OperationResult<List<StoreResponse>>> GetStoresByFranchiseeAsync(Guid franchiseeId);

        /// <summary>Count operational stores for a franchisee</summary>
        Task<OperationResult<StoreCountResponse>> CountOperationalStoresByFranchiseeAsync(Guid franchiseeId);

        /// <summary>Validate store ownership by franchisee</summary>
        Task<OperationResult<StoreValidationResponse>> ValidateStoreOwnershipAsync(Guid storeId, Guid franchiseeId);

        /// <summary>Get all stores for admin</summary>
        Task<OperationResult<List<StoreResponse>>> GetAllStoresAsync();
    }
}
