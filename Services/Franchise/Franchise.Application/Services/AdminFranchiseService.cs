using Franchise.Application.Common;
using Franchise.Application.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Franchise.Domain.Entities;
using Franchise.Domain.Enums;
using Shared.Common.Dtos;

namespace Franchise.Application.Services
{
    public class AdminFranchiseService : IAdminFranchiseService
    {
        private readonly IFranchiseApplicationRepository _applicationRepo;
        private readonly IFranchiseeRepository _franchiseeRepo;
        private readonly IFranchiseContractRepository _contractRepo;
        private readonly IRoyaltyTransactionRepository _royaltyRepo;

        public AdminFranchiseService(
            IFranchiseApplicationRepository applicationRepo,
            IFranchiseeRepository franchiseeRepo,
            IFranchiseContractRepository contractRepo,
            IRoyaltyTransactionRepository royaltyRepo)
        {
            _applicationRepo = applicationRepo;
            _franchiseeRepo = franchiseeRepo;
            _contractRepo = contractRepo;
            _royaltyRepo = royaltyRepo;
        }

        // ────────────────────────────────────────────
        // Task 2.1 — Lấy danh sách hồ sơ đăng ký
        // ────────────────────────────────────────────
        public async Task<ApiResponse<PagedResult<ApplicationListResponse>>> GetApplicationsAsync(ApplicationFilterDto filter)
        {
            var pagedResult = await _applicationRepo.GetApplicationsAsync(filter);

            var items = pagedResult.Items.Select(a => new ApplicationListResponse
            {
                Id = a.Id,
                Code = a.Code,
                FullName = a.FullName,
                Email = a.Email,
                PhoneNumber = a.PhoneNumber,
                PreferredRegion = a.PreferredRegion,
                Status = a.Status.ToString(),
                CreatedAt = a.CreatedAt
            });

            var result = new PagedResult<ApplicationListResponse>
            {
                Items = items,
                TotalCount = pagedResult.TotalCount,
                Page = pagedResult.Page,
                PageSize = pagedResult.PageSize
            };

            return ApiResponse<PagedResult<ApplicationListResponse>>.Success(result);
        }

        // ────────────────────────────────────────────
        // Task 2.2 — Xem chi tiết hồ sơ
        // ────────────────────────────────────────────
        public async Task<ApiResponse<ApplicationDetailResponse>> GetApplicationByIdAsync(Guid id)
        {
            var application = await _applicationRepo.GetApplicationByIdAsync(id);
            if (application == null)
                return ApiResponse<ApplicationDetailResponse>.Fail("Application not found");

            var response = new ApplicationDetailResponse
            {
                Id = application.Id,
                Code = application.Code,
                FullName = application.FullName,
                Email = application.Email,
                PhoneNumber = application.PhoneNumber,
                NationalId = application.NationalId,
                Address = application.Address,
                BusinessExperience = application.BusinessExperience,
                ExpectedCapital = application.ExpectedCapital,
                PreferredRegion = application.PreferredRegion,
                Status = application.Status.ToString(),
                ReviewedBy = application.ReviewedBy,
                ReviewedAt = application.ReviewedAt,
                RejectReason = application.RejectReason,
                CreatedAt = application.CreatedAt,
                UpdatedAt = application.UpdatedAt
            };

            return ApiResponse<ApplicationDetailResponse>.Success(response);
        }

        // ────────────────────────────────────────────
        // Task 2.3 — Duyệt hồ sơ (Approve)
        // ────────────────────────────────────────────
        public async Task<ApiResponse<string>> ApproveApplicationAsync(Guid id, Guid reviewedBy)
        {
            var application = await _applicationRepo.GetApplicationByIdAsync(id);
            if (application == null)
                return ApiResponse<string>.Fail("Application not found");

            if (application.Status != ApplicationStatus.Submitted)
                return ApiResponse<string>.Fail("Application is not in Submitted status. Cannot approve.");

            // Update application status → Approved
            await _applicationRepo.UpdateApplicationStatusAsync(id, ApplicationStatus.Contracted, reviewedBy);

            // Create new Franchisee from application data
            var franchisee = new Franchisee
            {
                Id = Guid.NewGuid(),
                ApplicationId = application.Id,
                UserId = Guid.Parse($"90000000-{application.Id:D}".Substring(0, 36)), // Generate placeholder user ID
                FullName = application.FullName,
                Email = application.Email,
                PhoneNumber = application.PhoneNumber,
                NationalId = application.NationalId,
                Status = FranchiseeStatus.Active,
                CreatedAt = DateTime.UtcNow
            };

            await _franchiseeRepo.CreateFranchiseeAsync(franchisee);

            // TODO: Send email notification to applicant about approval

            return ApiResponse<string>.Success("Application approved successfully");
        }

        // ────────────────────────────────────────────
        // Task 2.4 — Từ chối hồ sơ (Reject)
        // ────────────────────────────────────────────
        public async Task<ApiResponse<string>> RejectApplicationAsync(Guid id, Guid reviewedBy, RejectApplicationRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.RejectReason))
                return ApiResponse<string>.Fail("Reject reason is required");

            var application = await _applicationRepo.GetApplicationByIdAsync(id);
            if (application == null)
                return ApiResponse<string>.Fail("Application not found");

            if (application.Status != ApplicationStatus.Submitted)
                return ApiResponse<string>.Fail("Application is not in Submitted status. Cannot reject.");

            await _applicationRepo.UpdateApplicationStatusAsync(id, ApplicationStatus.Withdrawn, reviewedBy, request.RejectReason);

            // TODO: Send email notification to applicant about rejection with reason

            return ApiResponse<string>.Success("Application rejected successfully");
        }

        // ────────────────────────────────────────────
        // Task 2.5 — Tạo và gửi hợp đồng
        // ────────────────────────────────────────────
        public async Task<ApiResponse<ContractResponse>> CreateContractAsync(CreateContractRequest request, Guid createdBy)
        {
            // Validate RoyaltyRate range
            if (request.RoyaltyRate < 1 || request.RoyaltyRate > 100)
                return ApiResponse<ContractResponse>.Fail("RoyaltyRate must be between 1 and 100");

            // Check Franchisee exists and is Active
            var franchisee = await _franchiseeRepo.GetFranchiseeByIdAsync(request.FranchiseeId);
            if (franchisee == null)
                return ApiResponse<ContractResponse>.Fail("Franchisee not found");

            if (franchisee.Status != FranchiseeStatus.Active)
                return ApiResponse<ContractResponse>.Fail("Franchisee is not Active");

            // Check no existing active contract
            var hasActiveContract = await _contractRepo.HasActiveContractAsync(request.FranchiseeId);
            if (hasActiveContract)
                return ApiResponse<ContractResponse>.Fail("Franchisee already has an active contract");

            // Generate contract code
            var year = DateTime.UtcNow.Year;
            var seq = await _contractRepo.GetNextSequenceAsync(year);
            var code = $"FC-{year}-{seq:D3}";

            var contract = new FranchiseContract
            {
                Id = Guid.NewGuid(),
                Code = code,
                FranchiseeId = request.FranchiseeId,
                RoyaltyRate = request.RoyaltyRate,
                StartDate = request.StartDate,
                EndDate = request.EndDate,
                Region = request.Region,
                Status = ContractStatus.Drafted,
                CreatedBy = createdBy,
                DurationMonths = 36, // Default; will be overridden when PackageSelection is linked
                PackageSelectionId = Guid.NewGuid(), // Generate placeholder package selection ID
                CreatedAt = DateTime.UtcNow
            };

            await _contractRepo.CreateContractAsync(contract);

            // TODO: Send email with contract signing link to Franchisee

            var response = new ContractResponse
            {
                Id = contract.Id,
                Code = contract.Code,
                FranchiseeId = contract.FranchiseeId,
                FranchiseeName = franchisee.FullName,
                RoyaltyRate = contract.RoyaltyRate,
                StartDate = contract.StartDate,
                EndDate = contract.EndDate,
                Region = contract.Region,
                Status = contract.Status.ToString(),
                CreatedAt = contract.CreatedAt
            };

            return ApiResponse<ContractResponse>.Success(response, "Contract created successfully");
        }

        // ────────────────────────────────────────────
        // Task 2.6 — Xem danh sách Franchisee
        // ────────────────────────────────────────────
        public async Task<ApiResponse<PagedResult<FranchiseeListResponse>>> GetFranchiseesAsync(FranchiseeFilterDto filter)
        {
            var pagedResult = await _franchiseeRepo.GetFranchiseesAsync(filter);

            var items = pagedResult.Items.Select(f => new FranchiseeListResponse
            {
                Id = f.Id,
                FullName = f.FullName,
                Email = f.Email,
                Status = f.Status.ToString(),
                RoyaltyRate = f.Contracts?
                    .FirstOrDefault(c => c.Status == ContractStatus.FullySigned)?.RoyaltyRate,
                TotalStores = 0 // Cross-service: would need Inventory Service call
            });

            var result = new PagedResult<FranchiseeListResponse>
            {
                Items = items,
                TotalCount = pagedResult.TotalCount,
                Page = pagedResult.Page,
                PageSize = pagedResult.PageSize
            };

            return ApiResponse<PagedResult<FranchiseeListResponse>>.Success(result);
        }

        // ────────────────────────────────────────────
        // Task 2.7 — Admin Dashboard thống kê
        // ────────────────────────────────────────────
        public async Task<ApiResponse<DashboardResponse>> GetDashboardAsync()
        {
            var activeFranchisees = await _franchiseeRepo.CountByStatusAsync(FranchiseeStatus.Active);
            var pendingApplications = await _applicationRepo.CountByStatusAsync(ApplicationStatus.Submitted);

            var currentPeriod = DateTime.UtcNow.ToString("yyyy-MM");
            var totalRoyalty = await _royaltyRepo.GetTotalRoyaltyByPeriodAsync(currentPeriod);

            var response = new DashboardResponse
            {
                TotalActiveFranchisees = activeFranchisees,
                TotalPendingApplications = pendingApplications,
                TotalRoyaltyThisMonth = totalRoyalty
            };

            return ApiResponse<DashboardResponse>.Success(response);
        }
    }
}
