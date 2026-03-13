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
    public class ConsultantFranchiseService : IConsultantFranchiseService
    {
        private readonly IFranchiseApplicationRepository _applicationRepository;
        private readonly IEmailService _emailService;

        public ConsultantFranchiseService(
            IFranchiseApplicationRepository applicationRepository,
            IEmailService emailService)
        {
            _applicationRepository = applicationRepository;
            _emailService = emailService;
        }

        public async Task<ApiResponse<PagedResult<ApplicationPoolItemResponse>>> GetApplicationPoolAsync(ApplicationPoolFilterDto filter)
        {
            var pagedApplications = await _applicationRepository.GetUnassignedApplicationsAsync(filter);

            var items = pagedApplications.Items.Select(x => new ApplicationPoolItemResponse
            {
                Id = x.Id,
                Code = x.Code,
                FullName = x.FullName,
                Region = x.PreferredRegion,
                Status = x.Status.ToString(),
                CreatedAt = x.CreatedAt
            });

            var result = new PagedResult<ApplicationPoolItemResponse>
            {
                Items = items,
                TotalCount = pagedApplications.TotalCount,
                Page = pagedApplications.Page,
                PageSize = pagedApplications.PageSize
            };

            return ApiResponse<PagedResult<ApplicationPoolItemResponse>>.Success(result);
        }

        public async Task<ApiResponse<PagedResult<ConsultantMyApplicationItemResponse>>> GetMyApplicationsAsync(Guid consultantId, ApplicationFilterDto filter)
        {
            var pagedApplications = await _applicationRepository.GetApplicationsByConsultantIdAsync(consultantId, filter);

            var items = pagedApplications.Items.Select(x => new ConsultantMyApplicationItemResponse
            {
                Code = x.Code,
                FullName = x.FullName,
                Region = x.PreferredRegion,
                Status = x.Status.ToString(),
                AssignedAt = x.AssignedAt
            });

            var result = new PagedResult<ConsultantMyApplicationItemResponse>
            {
                Items = items,
                TotalCount = pagedApplications.TotalCount,
                Page = pagedApplications.Page,
                PageSize = pagedApplications.PageSize
            };

            return ApiResponse<PagedResult<ConsultantMyApplicationItemResponse>>.Success(result);
        }

        public async Task<ApiResponse<string>> AssignApplicationAsync(Guid applicationId, Guid consultantId)
        {
            var application = await _applicationRepository.GetApplicationByIdAsync(applicationId);
            if (application == null)
            {
                return ApiResponse<string>.Fail("Application not found");
            }

            if (application.Status != ApplicationStatus.ApprovedApplication)
            {
                return ApiResponse<string>.Fail("Application is not in ApprovedApplication status. Cannot assign.");
            }

            if (application.AssignedConsultantId.HasValue)
            {
                return ApiResponse<string>.Fail("Application already has a consultant assigned.");
            }

            var assignedAt = DateTime.UtcNow;
            var success = await _applicationRepository.TryAssignConsultantAsync(applicationId, consultantId, assignedAt);
            if (!success)
            {
                return ApiResponse<string>.Fail("Fail assign to consultant");
            }

            var subject = "[Franchise] Hồ sơ của bạn đang được tư vấn";
            var body =
                $"<p>Chào {application.FullName},</p>" +
                $"<p>Hồ sơ franchise với mã <strong>{application.Code}</strong> " +
                $"đã được một Consultant tiếp nhận và đang được xử lý.</p>" +
                "<p>Chúng tôi sẽ sớm liên hệ với bạn để trao đổi chi tiết.</p>";

            await _emailService.SendAsync(application.Email, subject, body);

            return ApiResponse<string>.Success("Application assigned successfully");
        }

        public async Task<ApiResponse<string>> CreateConsultationLogAsync(Guid applicationId, Guid consultantId, CreateConsultationLogRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.ContactMethod))
            {
                return ApiResponse<string>.Fail("ContactMethod is required");
            }

            if (string.IsNullOrWhiteSpace(request.Summary))
            {
                return ApiResponse<string>.Fail("Summary is required");
            }

            if (request.AppointmentDate.HasValue && request.AppointmentDate.Value <= DateTime.UtcNow)
            {
                return ApiResponse<string>.Fail("AppointmentDate must be in the future");
            }

            var application = await _applicationRepository.GetApplicationByIdAsync(applicationId);
            if (application == null)
            {
                return ApiResponse<string>.Fail("Application not found");
            }

            if (application.AssignedConsultantId != consultantId)
            {
                return ApiResponse<string>.Fail("Application does not belong to the current consultant");
            }

            if (application.Status != ApplicationStatus.Assigned)
            {
                return ApiResponse<string>.Fail("Application is not in Assigned status. Cannot create consultation log.");
            }

            var log = new ConsultationLog
            {
                Id = Guid.NewGuid(),
                ApplicationId = applicationId,
                ConsultantId = consultantId,
                ContactMethod = request.ContactMethod.Trim(),
                Summary = request.Summary.Trim(),
                AppointmentDate = request.AppointmentDate,
                AppointmentLocation = request.AppointmentLocation?.Trim(),
                NextAction = request.NextAction?.Trim(),
                CreatedAt = DateTime.UtcNow
            };

            await _applicationRepository.CreateConsultationLogAsync(log);
            await _applicationRepository.UpdateApplicationStatusAsync(applicationId, ApplicationStatus.AppointmentScheduled);

            return ApiResponse<string>.Success("Consultation log created successfully");
        }

        public async Task<ApiResponse<string>> CreateSiteInspectionAsync(Guid applicationId, Guid consultantId, CreateSiteInspectionRequest request)
        {
            if (request.Area <= 0)
            {
                return ApiResponse<string>.Fail("Area must be greater than 0");
            }

            if (request.Images == null || request.Images.Count == 0 || request.Images.All(string.IsNullOrWhiteSpace))
            {
                return ApiResponse<string>.Fail("Images must not be empty");
            }

            if (string.IsNullOrWhiteSpace(request.AddressLine) ||
                string.IsNullOrWhiteSpace(request.City) ||
                string.IsNullOrWhiteSpace(request.Region))
            {
                return ApiResponse<string>.Fail("AddressLine, City, and Region are required");
            }

            var application = await _applicationRepository.GetApplicationByIdAsync(applicationId);
            if (application == null)
            {
                return ApiResponse<string>.Fail("Application not found");
            }

            if (application.AssignedConsultantId != consultantId)
            {
                return ApiResponse<string>.Fail("Application does not belong to the current consultant");
            }

            if (application.Status != ApplicationStatus.AppointmentScheduled)
            {
                return ApiResponse<string>.Fail("Application is not in AppointmentScheduled status. Cannot submit site inspection.");
            }

            var existing = await _applicationRepository.GetSiteInspectionByApplicationIdAsync(applicationId);
            if (existing != null)
            {
                return ApiResponse<string>.Fail("SiteInspection already exists for this application");
            }

            var imagesJson = JsonSerializer.Serialize(request.Images.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()));

            var inspection = new SiteInspection
            {
                Id = Guid.NewGuid(),
                ApplicationId = applicationId,
                InspectionDate = request.InspectionDate,
                AddressLine = request.AddressLine.Trim(),
                City = request.City.Trim(),
                Region = request.Region.Trim(),
                Area = request.Area,
                FrontWidth = request.FrontWidth,
                IsOwnedByApplicant = request.IsOwnedByApplicant,
                MonthlyRent = request.MonthlyRent,
                Notes = request.Notes?.Trim(),
                Images = imagesJson,
                Status = InspectionStatus.Pending,
                InspectedBy = consultantId,
                CreatedAt = DateTime.UtcNow
            };

            await _applicationRepository.CreateSiteInspectionAsync(inspection);
            await _applicationRepository.UpdateApplicationStatusAsync(applicationId, ApplicationStatus.SurveySubmitted);

            return ApiResponse<string>.Success("Site inspection submitted successfully");
        }

        public async Task<ApiResponse<string>> CreatePackageSelectionAsync(Guid applicationId, Guid consultantId, CreatePackageSelectionRequest request)
        {
            if (request.PackageId == Guid.Empty)
            {
                return ApiResponse<string>.Fail("PackageId is required");
            }

            if (request.ProposedRoyaltyRate < 5 || request.ProposedRoyaltyRate > 20)
            {
                return ApiResponse<string>.Fail("ProposedRoyaltyRate must be between 5 and 20");
            }

            if (request.ProposedDurationMonths <= 0)
            {
                return ApiResponse<string>.Fail("ProposedDurationMonths must be greater than 0");
            }

            var application = await _applicationRepository.GetApplicationByIdAsync(applicationId);
            if (application == null)
            {
                return ApiResponse<string>.Fail("Application not found");
            }

            if (application.AssignedConsultantId != consultantId)
            {
                return ApiResponse<string>.Fail("Application does not belong to the current consultant");
            }

            if (application.Status != ApplicationStatus.SurveyApproved)
            {
                return ApiResponse<string>.Fail("Application is not in SurveyApproved status. Cannot select package.");
            }

            var package = await _applicationRepository.GetPackageByIdAsync(request.PackageId);
            if (package == null)
            {
                return ApiResponse<string>.Fail("Package not found");
            }

            if (!package.IsActive)
            {
                return ApiResponse<string>.Fail("Package is not active");
            }

            var inspection = await _applicationRepository.GetSiteInspectionByApplicationIdAsync(applicationId);
            if (inspection == null)
            {
                return ApiResponse<string>.Fail("SiteInspection not found for this application");
            }

            if (inspection.Area < package.MinArea)
            {
                return ApiResponse<string>.Fail($"Diện tích mặt bằng ({inspection.Area}) nhỏ hơn MinArea của gói ({package.MinArea}).");
            }

            var selection = new PackageSelection
            {
                Id = Guid.NewGuid(),
                ApplicationId = applicationId,
                PackageId = request.PackageId,
                ProposedRoyaltyRate = request.ProposedRoyaltyRate,
                ProposedDurationMonths = request.ProposedDurationMonths,
                Notes = request.Notes?.Trim(),
                SelectedBy = consultantId,
                SelectedAt = DateTime.UtcNow,
                CreatedAt = DateTime.UtcNow
            };

            try
            {
                await _applicationRepository.CreatePackageSelectionAsync(selection);
            }
            catch
            {
                return ApiResponse<string>.Fail("PackageSelection already exists for this application");
            }

            await _applicationRepository.UpdateApplicationStatusAsync(applicationId, ApplicationStatus.PackageSelected);

            return ApiResponse<string>.Success("Package selected successfully");
        }

        // ────────────────────────────────────────────
        // Trang 4 — Consultant Dashboard
        // ────────────────────────────────────────────
        public async Task<ApiResponse<ConsultantDashboardResponse>> GetDashboardStatsAsync(Guid consultantId, ApplicationFilterDto filter)
        {
            var pagedApps = await _applicationRepository.GetApplicationsByConsultantIdAsync(consultantId, filter);

            var totalApplications = pagedApps.TotalCount;
            var successfulApplications = pagedApps.Items
                .Count(x => x.Status == ApplicationStatus.Contracted);
            var pendingAppointments = pagedApps.Items
                .Count(x => x.Status == ApplicationStatus.AppointmentScheduled);

            var workloadSummaryItems = pagedApps.Items
                .Select(x => new ConsultantWorkloadItem
                {
                    ApplicationId = x.Id,
                    Code = x.Code,
                    FullName = x.FullName,
                    Status = x.Status.ToString(),
                    Region = x.PreferredRegion,
                    AssignedAt = x.AssignedAt
                });

            var response = new ConsultantDashboardResponse
            {
                TotalApplications = totalApplications,
                SuccessfulApplications = successfulApplications,
                PendingAppointments = pendingAppointments,
                WorkloadSummary = new PagedResult<ConsultantWorkloadItem>
                {
                    Items = workloadSummaryItems,
                    TotalCount = pagedApps.TotalCount,
                    Page = pagedApps.Page,
                    PageSize = pagedApps.PageSize
                }
            };

            return ApiResponse<ConsultantDashboardResponse>.Success(response);
        }

        // ────────────────────────────────────────────
        // Trang 6 — Chi tiết hồ sơ (Consultant view)
        // ────────────────────────────────────────────
        public async Task<ApiResponse<ApplicationDetailResponse>> GetApplicationDetailsAsync(Guid applicationId, Guid consultantId)
        {
            var application = await _applicationRepository.GetApplicationDetailsAsync(applicationId);
            if (application == null)
                return ApiResponse<ApplicationDetailResponse>.Fail("Application not found");

            if (application.AssignedConsultantId != consultantId)
                return ApiResponse<ApplicationDetailResponse>.Fail("Application does not belong to the current consultant");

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
                ProposedRoyaltyRate = application.PackageSelection?.ProposedRoyaltyRate,
                ProposedDurationMonths = application.PackageSelection?.ProposedDurationMonths,
                PackageSelectionNote = application.PackageSelection?.Notes
            };

            return ApiResponse<ApplicationDetailResponse>.Success(response);
        }
    }
}
