using Shared.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Franchise.Domain.Enums;
using MediatR;
using Shared.Common.Exceptions;

namespace Franchise.Application.Features.AdminFranchise.Commands.ApproveSiteInspection;

public class ApproveSiteInspectionCommand : IRequest<ApiResponse<string>>
{
    public Guid InspectionId { get; set; }
    public Guid AdminId { get; set; }
    public ApproveSiteInspectionRequest Dto { get; set; }

    public ApproveSiteInspectionCommand(Guid inspectionId, Guid adminId, ApproveSiteInspectionRequest dto)
    {
        InspectionId = inspectionId;
        AdminId      = adminId;
        Dto          = dto;
    }
}

public class ApproveSiteInspectionCommandHandler : IRequestHandler<ApproveSiteInspectionCommand, ApiResponse<string>>
{
    private readonly ISiteInspectionRepository _siteInspectionRepo;
    private readonly IFranchiseApplicationRepository _applicationRepo;
    private readonly IEmailService _emailService;

    public ApproveSiteInspectionCommandHandler(
        ISiteInspectionRepository siteInspectionRepo,
        IFranchiseApplicationRepository applicationRepo,
        IEmailService emailService)
    {
        _siteInspectionRepo = siteInspectionRepo;
        _applicationRepo    = applicationRepo;
        _emailService       = emailService;
    }

    public async Task<ApiResponse<string>> Handle(ApproveSiteInspectionCommand request, CancellationToken cancellationToken)
    {
        var inspection = await _siteInspectionRepo.GetByIdAsync(request.InspectionId);
        if (inspection == null)
            throw new ApiException(ResponseError.SiteInspectionNotFound);

        if (inspection.Status != InspectionStatus.Pending)
            throw new ApiException(ResponseError.SiteInspectionNotPending);

        await _siteInspectionRepo.UpdateStatusAsync(request.InspectionId, InspectionStatus.ApprovedByAdmin, request.AdminId, request.Dto.Note);
        await _applicationRepo.UpdateApplicationStatusAsync(inspection.ApplicationId, ApplicationStatus.SurveyApproved, request.AdminId);

        var currApp = inspection.Application;
        if (currApp != null && !string.IsNullOrEmpty(currApp.Email))
        {
            await _emailService.SendAsync(
                currApp.Email,
                "Kết quả khảo sát mặt bằng đạt chuẩn",
                $"<p>Chào {currApp.FullName},</p><p>Địa điểm khảo sát của bạn đã được phê duyệt thành công.</p>");
        }

        return ApiResponse<string>.Success("Site inspection approved successfully");
    }
}
