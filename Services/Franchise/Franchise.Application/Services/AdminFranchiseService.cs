using Franchise.Application.Common;
using Franchise.Application.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Franchise.Domain.Entities;
using Franchise.Domain.Enums;
using Shared.Common.Dtos;
using System.Text.Json;

namespace Franchise.Application.Services
{
    public class AdminFranchiseService : IAdminFranchiseService
    {
        private readonly IFranchiseApplicationRepository _applicationRepo;
        private readonly IFranchiseeRepository _franchiseeRepo;
        private readonly IFranchiseContractRepository _contractRepo;
        private readonly IRoyaltyTransactionRepository _royaltyRepo;
        private readonly ISiteInspectionRepository _siteInspectionRepo;
        private readonly IPackageSelectionRepository _packageSelectRepo;
        private readonly IPdfGeneratorService _pdfGeneratorService;
        private readonly ICloudinaryService _imageStorageService;
        private readonly IEmailService _emailService;
        private readonly IFranchiseIntegrationService _integrationService;

        public AdminFranchiseService(
            IFranchiseApplicationRepository applicationRepo,
            IFranchiseeRepository franchiseeRepo,
            IFranchiseContractRepository contractRepo,
            IRoyaltyTransactionRepository royaltyRepo,
            ISiteInspectionRepository siteInspectionRepo,
            IPackageSelectionRepository packageSelectRepo,
            IPdfGeneratorService pdfGeneratorService,
            ICloudinaryService imageStorageService,
            IEmailService emailService,
            IFranchiseIntegrationService integrationService)
        {
            _applicationRepo = applicationRepo;
            _franchiseeRepo = franchiseeRepo;
            _contractRepo = contractRepo;
            _royaltyRepo = royaltyRepo;
            _siteInspectionRepo = siteInspectionRepo;
            _packageSelectRepo = packageSelectRepo;
            _pdfGeneratorService = pdfGeneratorService;
            _imageStorageService = imageStorageService;
            _emailService = emailService;
            _integrationService = integrationService;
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
            var application = await _applicationRepo.GetApplicationDetailsAsync(id);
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
                UpdatedAt = application.UpdatedAt,
                FranchiseeId = application.Franchisee?.Id,
                ProposedRoyaltyRate = application.PackageSelection?.ProposedRoyaltyRate,
                ProposedDurationMonths = application.PackageSelection?.ProposedDurationMonths,
                PackageSelectionNote = application.PackageSelection?.Notes,
                PackageSelectionSelectedBy = application.PackageSelection?.SelectedBy,
                PackageSelectionSelectedAt = application.PackageSelection?.SelectedAt,
                PackageSelectionCreatedAt = application.PackageSelection?.CreatedAt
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

            // Create new Franchisee from application data
            var franchisee = new Franchisee
            {
                Id = Guid.NewGuid(),
                ApplicationId = application.Id,
                UserId = Guid.NewGuid(),// TODO: MAtch to user IAM service   //Guid.Parse($"90000000-{application.Id:D}".Substring(0, 36)), // Generate placeholder user ID
                FullName = application.FullName,
                Email = application.Email,
                PhoneNumber = application.PhoneNumber,
                NationalId = application.NationalId,
                Status = FranchiseeStatus.Active,//NOTE: approve = active, khi kí xong mới tạo tài khoản user và gửi email, nếu có vấn đề gì thì suspend sau cũng được
                CreatedAt = DateTime.UtcNow
            };

            await _franchiseeRepo.CreateFranchiseeAsync(franchisee);

            // Update application status → Approved
            await _applicationRepo.UpdateApplicationStatusAsync(id, ApplicationStatus.ApprovedApplication, reviewedBy);

            await _emailService.SendAsync(
                application.Email,
                "Đơn đăng ký Nhượng quyền đã được duyệt sơ bộ!",
                $"<p>Chào {application.FullName},</p><p>Hồ sơ của bạn đã được Admin phê duyệt bước sơ bộ. Vui lòng chờ Consultant liên hệ để xác nhận lịch hẹn (Site Inspection)!</p>");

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

            await _applicationRepo.UpdateApplicationStatusAsync(id, ApplicationStatus.RejectedApplication, reviewedBy, request.RejectReason);

            await _emailService.SendAsync(
                application.Email,
                "Thông báo từ hệ thống Nhượng quyền (Franchise)",
                $"<p>Chào {application.FullName},</p><p>Rất tiếc hồ sơ của bạn tạm thời chưa phù hợp. Lý do được ghi chú: <strong>{request.RejectReason}</strong></p>");

            return ApiResponse<string>.Success("Application rejected successfully");
        }

        // ────────────────────────────────────────────
        // Task 2.5 — Tạo và gửi hợp đồng
        // ────────────────────────────────────────────
        public async Task<ApiResponse<ContractResponse>> CreateContractAsync(CreateContractRequest request, Guid createdBy)
        {
            //// Validate RoyaltyRate range
            //if (request.RoyaltyRate < 1 || request.RoyaltyRate > 100)
            //    return ApiResponse<ContractResponse>.Fail("RoyaltyRate must be between 1 and 100");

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


            //Get package selection info from application to determine duration and royalty rate, for now use defaults
            var packageSelection = await _packageSelectRepo.GetPackageByApplicationId(request.ApplicationId);
            if (packageSelection == null)
                return ApiResponse<ContractResponse>.Fail("Package selection not found for this application");

            var application = await _applicationRepo.GetApplicationByIdAsync(request.ApplicationId);
            if (application == null)
                return ApiResponse<ContractResponse>.Fail("Application not found");

            var contract = new FranchiseContract
            {
                Id = Guid.NewGuid(),
                Code = code,
                FranchiseeId = request.FranchiseeId,
                RoyaltyRate = packageSelection.ProposedRoyaltyRate,
                StartDate = request.StartDate,
                EndDate = request.StartDate.AddMonths(packageSelection.ProposedDurationMonths),
                Region = application.PreferredRegion,
                Status = ContractStatus.Drafted,
                CreatedBy = createdBy,
                DurationMonths = packageSelection.ProposedDurationMonths, // Default; will be overridden when PackageSelection is linked
                PackageSelectionId = packageSelection.Id, // Generate placeholder package selection ID
                CreatedAt = DateTime.UtcNow
            };

            await _contractRepo.CreateContractAsync(contract);

            // Generate PDF contract
            try
            {
                var pdfBytes = await _pdfGeneratorService.GenerateContractPdfAsync(contract.Id);

                // Upload PDF to storage (Cloudinary or similar)
                using var pdfStream = new MemoryStream(pdfBytes);
                var fileName = $"contract_{contract.Code}_{DateTime.UtcNow:yyyyMMddHHmmss}.pdf";
                var pdfUrl = await _imageStorageService.UploadImageAsync(pdfStream, fileName, "application/pdf");

                // Update contract with PDF URL
                contract.ContractFileUrl = pdfUrl;
                await _contractRepo.UpdateContractAsync(contract);
            }
            catch (Exception ex)
            {
                // Log error but don't fail the contract creation
                // TODO: Add proper logging
                Console.WriteLine($"Error generating PDF: {ex.Message}");
            }


            // Send email notification to Franchisee with contract signing link
            try
            {
                await _emailService.SendContractNotificationAsync(
                    franchisee.Email,
                    franchisee.FullName,
                    contract.Code,
                    contract.RoyaltyRate,
                    contract.StartDate,
                    contract.EndDate,
                    contract.Region,
                    contract.Id);
            }
            catch (Exception ex)
            {
                // Log error but don't fail the contract creation
                // TODO: Add proper logging
                Console.WriteLine($"Error sending email: {ex.Message}");
            }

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

        public async Task<ApiResponse<PagedResult<FranchiseeListResponse>>> GetAllFranchiseesAsync(int page = 1, int pageSize = 20)
        {
            var filter = new FranchiseeFilterDto
            {
                Page = page,
                PageSize = pageSize
            };

            var pagedResult = await _franchiseeRepo.GetFranchiseesAsync(filter);

            var items = pagedResult.Items.Select(f => new FranchiseeListResponse
            {
                Id = f.Id,
                FullName = f.FullName,
                Email = f.Email,
                Status = f.Status.ToString(),
                RoyaltyRate = f.Contracts?
                    .FirstOrDefault(c => c.Status == ContractStatus.FullySigned)?.RoyaltyRate,
                TotalStores = 0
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

        // ════════════════════════════════════════════
        // SITE INSPECTION TASKS (V3.2)
        // ════════════════════════════════════════════

        // ────────────────────────────────────────────
        // Task 2.1 (V3.2) — Danh sách Site Inspections
        // ────────────────────────────────────────────
        public async Task<ApiResponse<PagedResult<SiteInspectionListResponse>>> GetSiteInspectionsAsync(SiteInspectionFilterDto filter)
        {
            var pagedResult = await _siteInspectionRepo.GetSiteInspectionsAsync(filter);

            var items = pagedResult.Items.Select(si => new SiteInspectionListResponse
            {
                Id = si.Id,
                ApplicationId = si.ApplicationId,
                ApplicationCode = si.Application?.Code ?? string.Empty,
                ApplicantName = si.Application?.FullName ?? string.Empty,
                Region = si.Region,
                Area = si.Area,
                InspectionDate = si.InspectionDate,
                InspectedBy = si.InspectedBy,
                Status = si.Status.ToString(),
                CreatedAt = si.CreatedAt
            });

            var result = new PagedResult<SiteInspectionListResponse>
            {
                Items = items,
                TotalCount = pagedResult.TotalCount,
                Page = pagedResult.Page,
                PageSize = pagedResult.PageSize
            };

            return ApiResponse<PagedResult<SiteInspectionListResponse>>.Success(result);
        }

        // ────────────────────────────────────────────
        // Task 2.2 (V3.2) — Duyệt Site Inspection
        // ────────────────────────────────────────────
        public async Task<ApiResponse<string>> ApproveSiteInspectionAsync(Guid id, Guid adminId, ApproveSiteInspectionRequest request)
        {
            var inspection = await _siteInspectionRepo.GetByIdAsync(id);
            if (inspection == null)
                return ApiResponse<string>.Fail("Site inspection not found");

            if (inspection.Status != InspectionStatus.Pending)
                return ApiResponse<string>.Fail("Site inspection is not in Pending status");

            // Update inspection status
            await _siteInspectionRepo.UpdateStatusAsync(id, InspectionStatus.ApprovedByAdmin, adminId, request.Note);

            // Update application status → SurveyApproved
            await _applicationRepo.UpdateApplicationStatusAsync(
                inspection.ApplicationId,
                ApplicationStatus.SurveyApproved,
                adminId);

            var currApp = inspection.Application;
            if (currApp != null && !string.IsNullOrEmpty(currApp.Email))
            {
                await _emailService.SendAsync(
                    currApp.Email,
                    "Kết quả khảo sát mặt bằng đạt chuẩn",
                    $"<p>Chào {currApp.FullName},</p><p>Địa điểm khảo sát của bạn đã được phê duyệt thành công. Vui lòng đăng nhập hệ thống cùng Consultant để chốt Gói Phí Nhượng Quyền mong muốn.</p>");
            }

            return ApiResponse<string>.Success("Site inspection approved successfully");
        }

        // ────────────────────────────────────────────
        // Task 2.3 (V3.2) — Từ chối Site Inspection
        // ────────────────────────────────────────────
        public async Task<ApiResponse<string>> RejectSiteInspectionAsync(Guid id, Guid adminId, RejectSiteInspectionRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.AdminReviewNote))
                return ApiResponse<string>.Fail("adminReviewNote is required");

            var inspection = await _siteInspectionRepo.GetByIdAsync(id);
            if (inspection == null)
                return ApiResponse<string>.Fail("Site inspection not found");

            if (inspection.Status != InspectionStatus.Pending)
                return ApiResponse<string>.Fail("Site inspection is not in Pending status");

            // Update inspection status
            await _siteInspectionRepo.UpdateStatusAsync(id, InspectionStatus.RejectedByAdmin, adminId, request.AdminReviewNote);

            // Update application status → SurveyRejected
            await _applicationRepo.UpdateApplicationStatusAsync(
                inspection.ApplicationId,
                ApplicationStatus.SurveyRejected,
                adminId);

            var currApp = inspection.Application;
            if (currApp != null && !string.IsNullOrEmpty(currApp.Email))
            {
                await _emailService.SendAsync(
                    currApp.Email,
                    "Kết quả khảo sát mặt bằng",
                    $"<p>Chào {currApp.FullName},</p><p>Chúng tôi rất tiếc khi phải báo mặt bằng đăng ký của bạn không đạt chỉ tiêu. Lý do hệ thống nêu rõ: <strong>{request.AdminReviewNote}</strong></p>");
            }

            return ApiResponse<string>.Success("Site inspection rejected successfully");
        }

        // ────────────────────────────────────────────
        // Task 2.1 (V3.2) — Chi tiết Site Inspection
        // ────────────────────────────────────────────
        public async Task<ApiResponse<SiteInspectionDetailResponse>> GetSiteInspectionByIdAsync(Guid id)
        {
            var inspection = await _siteInspectionRepo.GetByIdAsync(id);
            if (inspection == null)
                return ApiResponse<SiteInspectionDetailResponse>.Fail("Site inspection not found");

            List<string> images;
            try
            {
                images = JsonSerializer.Deserialize<List<string>>(inspection.Images) ?? new List<string>();
            }
            catch
            {
                images = new List<string>();
            }

            var response = new SiteInspectionDetailResponse
            {
                Id = inspection.Id,
                ApplicationId = inspection.ApplicationId,
                ApplicationCode = inspection.Application?.Code ?? string.Empty,
                ApplicantName = inspection.Application?.FullName ?? string.Empty,
                InspectionDate = inspection.InspectionDate,
                AddressLine = inspection.AddressLine,
                City = inspection.City,
                Region = inspection.Region,
                Area = inspection.Area,
                FrontWidth = inspection.FrontWidth,
                IsOwnedByApplicant = inspection.IsOwnedByApplicant,
                MonthlyRent = inspection.MonthlyRent,
                Notes = inspection.Notes,
                Images = images,
                Status = inspection.Status.ToString(),
                InspectedBy = inspection.InspectedBy,
                ReviewedBy = inspection.ReviewedBy,
                ReviewedAt = inspection.ReviewedAt,
                AdminReviewNote = inspection.AdminReviewNote,
                CreatedAt = inspection.CreatedAt
            };

            return ApiResponse<SiteInspectionDetailResponse>.Success(response);
        }

        // ════════════════════════════════════════════
        // CONTRACT LIFECYCLE TASKS (V3.2)
        // ════════════════════════════════════════════

        // ────────────────────────────────────────────
        // Task 2.5 (V3.2) — Gửi hợp đồng cho Franchisee
        // ────────────────────────────────────────────
        public async Task<ApiResponse<string>> SendContractAsync(Guid contractId)
        {
            var contract = await _contractRepo.GetContractByIdAsync(contractId);
            if (contract == null)
                return ApiResponse<string>.Fail("Contract not found");

            if (contract.Status != ContractStatus.Drafted)
                return ApiResponse<string>.Fail("Contract must be in Drafted status to be sent");

            contract.Status = ContractStatus.Sent;
            await _contractRepo.UpdateContractAsync(contract);

            var cF = contract.Franchisee ?? await _franchiseeRepo.GetFranchiseeByIdAsync(contract.FranchiseeId);
            if (cF != null && !string.IsNullOrEmpty(cF.Email))
            {
                await _emailService.SendContractNotificationAsync(
                    cF.Email,
                    cF.FullName,
                    contract.Code,
                    contract.RoyaltyRate,
                    contract.StartDate,
                    contract.EndDate,
                    contract.Region,
                    contract.Id);
            }

            return ApiResponse<string>.Success("Contract sent to franchisee successfully");
        }

        // ────────────────────────────────────────────
        // Task 2.6 (V3.2) — Admin ký hợp đồng
        // ────────────────────────────────────────────
        public async Task<ApiResponse<string>> AdminSignContractAsync(Guid contractId, Guid adminId, AdminSignContractRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.SignatureData))
                return ApiResponse<string>.Fail("signatureData is required");

            var contract = await _contractRepo.GetContractByIdAsync(contractId);
            if (contract == null)
                return ApiResponse<string>.Fail("Contract not found");

            if (contract.Status != ContractStatus.FranchiseeSigned)
                return ApiResponse<string>.Fail("Contract must be in FranchiseeSigned status before admin can sign");

            contract.AdminSignedAt = DateTime.UtcNow;
            contract.AdminSignatureData = request.SignatureData;
            contract.SignedBy = adminId;
            contract.Status = ContractStatus.FullySigned;
            await _contractRepo.UpdateContractAsync(contract);

            // Update application status → Contracted
            await _applicationRepo.UpdateApplicationStatusAsync(
                contract.Franchisee.ApplicationId,
                ApplicationStatus.Contracted,
                adminId);

            var franchiseeDetail = contract.Franchisee ?? await _franchiseeRepo.GetFranchiseeByIdAsync(contract.FranchiseeId);

            // Call IAM Service to create Franchisee user account
            var staffDto = new CreateStaffAccountDto
            {
                FullName = franchiseeDetail?.FullName ?? "Franchisee",
                Email = franchiseeDetail?.Email ?? string.Empty,
                Role = "Franchisee",
                StoreId = Guid.Empty
            };

            var (isCreated, password) = await _integrationService.CreateUserAccountAsync(staffDto);
            
            if (isCreated && !string.IsNullOrEmpty(password) && franchiseeDetail != null)
            {
                var subject = "Tài khoản đăng nhập hệ thống Quản lý Nhượng quyền";
                var body = $@"<p>Chúc mừng {franchiseeDetail.FullName} đã chính thức trở thành Đối tác của hệ thống Nike!</p>
                             <p>Tài khoản để bạn truy cập vào Portal Franchisee:</p>
                             <ul>
                                <li>Email truy cập: <strong>{franchiseeDetail.Email}</strong></li>
                                <li>Mật khẩu tạm thời: <strong>{password}</strong></li>
                             </ul>
                             <p>Vui lòng đăng nhập trên hệ thống và thao tác đổi mật khẩu ngay lập tức.</p>";
                await _emailService.SendAsync(franchiseeDetail.Email, subject, body);
            }
            else
            {
                Console.WriteLine($"IAM user creation failed for franchisee {contract.FranchiseeId}");
            }

            return ApiResponse<string>.Success("Contract fully signed successfully");
        }
    }
}
