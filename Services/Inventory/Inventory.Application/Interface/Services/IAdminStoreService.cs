using Inventory.Application.DTOs;

namespace Inventory.Application.Interface.Services
{
    public interface IAdminStoreService
    {
        /// <summary>Task 2.7 — Tạo Store mới sau khi hợp đồng FullySigned</summary>
        Task<OperationResult<StoreResponse>> CreateStoreAsync(CreateStoreRequest request, Guid adminUserId);

        /// <summary>Task 2.8 — Cập nhật giai đoạn Store (Construction → Finishing → … → Operational)</summary>
        Task<OperationResult<string>> UpdateStoreStatusAsync(Guid storeId, UpdateStoreStatusRequest request, Guid adminUserId);
    }
}
