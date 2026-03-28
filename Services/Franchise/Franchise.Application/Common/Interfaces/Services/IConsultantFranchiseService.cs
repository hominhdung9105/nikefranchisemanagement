//using Shared.Common;
//using Franchise.Application.Features.Common.Dtos;
//using Franchise.Application.Features.Consultant.Commands.CreateConsultationLog;
//using Franchise.Application.Features.Consultant.Commands.CreatePackageSelection;
//using Franchise.Application.Features.Consultant.Commands.CreateSiteInspection;
//using Shared.Common.Dtos;

//namespace Franchise.Application.Interface.Services
//{
//    public interface IConsultantFranchiseService
//    {
//        Task<ApiResponse<PagedResult<ApplicationPoolItemResponse>>> GetApplicationPoolAsync(ApplicationPoolFilterDto filter);

//        // Task 1.10 — Consultant xem danh sách hồ sơ của mình
//        Task<ApiResponse<PagedResult<ConsultantMyApplicationItemResponse>>> GetMyApplicationsAsync(Guid consultantId, ApplicationFilterDto filter);

//        // Task 1.6 — Consultant nhận hồ sơ từ pool
//        Task<ApiResponse<string>> AssignApplicationAsync(Guid applicationId, Guid consultantId);

//        // Task 1.7 — Consultant ghi log tư vấn & đặt lịch hẹn
//        Task<ApiResponse<string>> CreateConsultationLogAsync(Guid applicationId, Guid consultantId, CreateConsultationLogRequest request);

//        // Task 1.8 — Consultant nộp kết quả khảo sát địa điểm
//        Task<ApiResponse<string>> CreateSiteInspectionAsync(Guid applicationId, Guid consultantId, CreateSiteInspectionRequest request);

//        // Task 1.9 — Consultant chọn gói Franchise
//        Task<ApiResponse<string>> CreatePackageSelectionAsync(Guid applicationId, Guid consultantId, CreatePackageSelectionRequest request);

//        // Trang 4 — Consultant Dashboard: Thống kê workload
//        Task<ApiResponse<ConsultantDashboardResponse>> GetDashboardStatsAsync(Guid consultantId, ApplicationFilterDto filter);

//        // Trang 6 — Chi tiết hồ sơ (Consultant view)
//        Task<ApiResponse<ApplicationDetailResponse>> GetApplicationDetailsAsync(Guid applicationId, Guid consultantId);
//    }
//}
