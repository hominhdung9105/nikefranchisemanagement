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
        Task<ApiResponse<PagedResult<FranchiseeListResponse>>> GetAllFranchiseesAsync(int page = 1, int pageSize = 20);

        // Task 2.7 — Admin Dashboard thống kê
        Task<ApiResponse<DashboardResponse>> GetDashboardAsync();

        // ── Site Inspection ──────────────────────────────────────────────
        // Task 2.1 (V3.2) — Danh sách Site Inspections
        Task<ApiResponse<PagedResult<SiteInspectionListResponse>>> GetSiteInspectionsAsync(SiteInspectionFilterDto filter);

        // Task 2.1 (V3.2) — Chi tiết Site Inspection
        Task<ApiResponse<SiteInspectionDetailResponse>> GetSiteInspectionByIdAsync(Guid id);

        // Task 2.2 (V3.2) — Duyệt Site Inspection
        Task<ApiResponse<string>> ApproveSiteInspectionAsync(Guid id, Guid adminId, ApproveSiteInspectionRequest request);

        // Task 2.3 (V3.2) — Từ chối Site Inspection
        Task<ApiResponse<string>> RejectSiteInspectionAsync(Guid id, Guid adminId, RejectSiteInspectionRequest request);

        // ── Contract Lifecycle ───────────────────────────────────────────
        // Task 2.5 (V3.2) — Gửi hợp đồng cho Franchisee
        Task<ApiResponse<string>> SendContractAsync(Guid contractId);

        // Task 2.6 (V3.2) — Admin ký hợp đồng (FullySigned)
        Task<ApiResponse<string>> AdminSignContractAsync(Guid contractId, Guid adminId, AdminSignContractRequest request);
    }
}
