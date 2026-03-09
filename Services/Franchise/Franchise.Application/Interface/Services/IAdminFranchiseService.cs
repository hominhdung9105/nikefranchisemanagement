using Franchise.Application.Common;
using Franchise.Application.Dtos;
using Shared.Common.Dtos;

namespace Franchise.Application.Interface.Services
{
    public interface IAdminFranchiseService
    {
        // Task 2.1 — Lấy danh sách hồ sơ đăng ký
        Task<ApiResponse<PagedResult<ApplicationListResponse>>> GetApplicationsAsync(ApplicationFilterDto filter);

        // Task 2.2 — Xem chi tiết hồ sơ
        Task<ApiResponse<ApplicationDetailResponse>> GetApplicationByIdAsync(Guid id);

        // Task 2.3 — Duyệt hồ sơ (Approve)
        Task<ApiResponse<string>> ApproveApplicationAsync(Guid id, Guid reviewedBy);

        // Task 2.4 — Từ chối hồ sơ (Reject)
        Task<ApiResponse<string>> RejectApplicationAsync(Guid id, Guid reviewedBy, RejectApplicationRequest request);

        // Task 2.5 — Tạo và gửi hợp đồng
        Task<ApiResponse<ContractResponse>> CreateContractAsync(CreateContractRequest request, Guid createdBy);

        // Task 2.6 — Xem danh sách Franchisee
        Task<ApiResponse<PagedResult<FranchiseeListResponse>>> GetFranchiseesAsync(FranchiseeFilterDto filter);

        // Task 2.7 — Admin Dashboard thống kê
        Task<ApiResponse<DashboardResponse>> GetDashboardAsync();
    }
}
