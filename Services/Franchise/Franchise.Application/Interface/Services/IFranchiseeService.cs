using Franchise.Application.Common;
using Franchise.Application.Dtos;
using Shared.Common.Dtos;

namespace Franchise.Application.Interface.Services
{
    public interface IFranchiseeService
    {
        Task<ApiResponse<string>> SignContractAsync(Guid contractId, SignContractRequest request, Guid franchiseeId);
        Task<ApiResponse<string>> RejectContractAsync(Guid contractId, RejectContractRequest request, Guid franchiseeId);
        Task<ApiResponse<FranchiseeDashboardResponse>> GetDashboardAsync(Guid franchiseeId);
        Task<ApiResponse<List<FranchiseeStoreResponse>>> GetStoresAsync(Guid franchiseeId);
        Task<ApiResponse<string>> CreateStaffAsync(CreateStaffRequest request, Guid franchiseeId);
        Task<ApiResponse<List<FranchiseeStaffResponse>>> GetStaffAsync(Guid franchiseeId, StaffFilterDto filter);
        Task<ApiResponse<ToggleStaffStatusResponse>> ToggleStaffStatusAsync(Guid userId, Guid franchiseeId);
        Task<ApiResponse<CreatePurchaseOrderResponse>> CreatePurchaseOrderAsync(CreatePurchaseOrderRequest request, Guid franchiseeId);
        Task<ApiResponse<PagedResult<FranchiseePurchaseOrderResponse>>> GetPurchaseOrdersAsync(Guid franchiseeId, PurchaseOrderFilterDto filter);
        Task<ApiResponse<FranchiseePurchaseOrderResponse>> GetPurchaseOrderByIdAsync(Guid id, Guid franchiseeId);
        Task<ApiResponse<List<FranchiseeContractResponse>>> GetContractsAsync(Guid franchiseeId);
        Task<ApiResponse<FranchiseeContractResponse>> GetContractByIdAsync(Guid id, Guid franchiseeId);
    }
}
