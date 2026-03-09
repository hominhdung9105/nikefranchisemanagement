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

        // Task 1.6 — Consultant nhận hồ sơ từ pool
        public async Task<ApiResponse<string>> AssignApplicationAsync(Guid applicationId, Guid consultantId)
        {
            var application = await _applicationRepository.GetApplicationByIdAsync(applicationId);
            if (application == null)
            {
                return ApiResponse<string>.Fail("Application not found");
            }

            if (application.Status != ApplicationStatus.Submitted)
            {
                return ApiResponse<string>.Fail("Application is not in Submitted status. Cannot assign.");
            }

            if (application.AssignedConsultantId.HasValue)
            {
                return ApiResponse<string>.Fail("Application already has a consultant assigned.");
            }

            var assignedAt = DateTime.UtcNow;

            // Optimistic lock – will only succeed if another consultant hasn't taken it in the meantime
            var success = await _applicationRepository.TryAssignConsultantAsync(applicationId, consultantId, assignedAt);
            if (!success)
            {
                return ApiResponse<string>.Fail("Application has been assigned by another consultant.");
            }

            // Send notification email to applicant
            var subject = "[Franchise] Hồ sơ của bạn đang được tư vấn";
            var body =
                $"<p>Chào {application.FullName},</p>" +
                $"<p>Hồ sơ franchise với mã <strong>{application.Code}</strong> " +
                $"đã được một Consultant tiếp nhận và đang được xử lý.</p>" +
                "<p>Chúng tôi sẽ sớm liên hệ với bạn để trao đổi chi tiết.</p>";

            await _emailService.SendAsync(application.Email, subject, body);

            return ApiResponse<string>.Success("Application assigned successfully");
        }

        // Task 1.7 — Consultant ghi log tư vấn & đặt lịch hẹn
        public async Task<ApiResponse<string>> CreateConsultationLogAsync(Guid applicationId, Guid consultantId, CreateConsultationLogRequest request)
        {
            // Basic validate input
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

            // Cập nhật application status -> AppointmentScheduled
            await _applicationRepository.UpdateApplicationStatusAsync(applicationId, ApplicationStatus.AppointmentScheduled);

            return ApiResponse<string>.Success("Consultation log created successfully");
        }

        // Task 1.8 — Consultant nộp kết quả khảo sát địa điểm
        public async Task<ApiResponse<string>> CreateSiteInspectionAsync(Guid applicationId, Guid consultantId, CreateSiteInspectionRequest request)
        {
            // Validate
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

            // Update application status -> SurveySubmitted
            await _applicationRepository.UpdateApplicationStatusAsync(applicationId, ApplicationStatus.SurveySubmitted);

            // TODO: Notify Admin (no notification module currently wired in this service)

            return ApiResponse<string>.Success("Site inspection submitted successfully");
        }
    }
}
