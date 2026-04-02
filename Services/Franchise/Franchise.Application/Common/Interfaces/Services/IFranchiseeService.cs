//using Shared.Common;
//using Franchise.Application.Features.Common.Dtos;
////using Franchise.Application.Features.Franchisee.Commands.CreateStaff;
//using Franchise.Application.Features.Franchisee.Commands.FranchiseeRejectContract;
////using Franchise.Application.Features.Franchisee.Commands.FranchiseeSignContract;
//using Shared.Common.Dtos;

//namespace Franchise.Application.Interface.Services
//{
//    public interface IFranchiseeService
//    {
//        //Task<ApiResponse<string>> SignContractAsync(Guid contractId, SignContractRequest request, Guid franchiseeId);
//        Task<ApiResponse<string>> RejectContractAsync(Guid contractId, RejectContractRequest request, Guid franchiseeId);
//        Task<ApiResponse<FranchiseeDashboardResponse>> GetDashboardAsync(Guid franchiseeId);
//        Task<ApiResponse<PagedResult<FranchiseeStoreResponse>>> GetStoresAsync(Guid franchiseeId, StoreFilterDto filter);
//        //Task<ApiResponse<string>> CreateStaffAsync(CreateStaffRequest request, Guid franchiseeId);
//        Task<ApiResponse<PagedResult<FranchiseeStaffResponse>>> GetStaffAsync(Guid franchiseeId, StaffFilterDto filter);
//        Task<ApiResponse<ToggleStaffStatusResponse>> ToggleStaffStatusAsync(Guid userId, Guid franchiseeId);
//        Task<ApiResponse<CreatePurchaseOrderResponse>> CreatePurchaseOrderAsync(CreatePurchaseOrderRequest request, Guid franchiseeId);
//        Task<ApiResponse<PagedResult<FranchiseePurchaseOrderResponse>>> GetPurchaseOrdersAsync(Guid franchiseeId, PurchaseOrderFilterDto filter);
//        Task<ApiResponse<FranchiseePurchaseOrderResponse>> GetPurchaseOrderByIdAsync(Guid id, Guid franchiseeId);
//        Task<ApiResponse<PagedResult<FranchiseeContractResponse>>> GetContractsAsync(Guid franchiseeId, ContractFilterDto filter);
//        Task<ApiResponse<FranchiseeContractResponse>> GetContractByIdAsync(Guid id, Guid franchiseeId);
//        Task<ApiResponse<string>> GetContractFileUrlByIdAsync(Guid id);
//    }
//}
