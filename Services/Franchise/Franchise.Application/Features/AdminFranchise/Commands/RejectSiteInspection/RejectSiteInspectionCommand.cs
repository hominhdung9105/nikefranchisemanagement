using Shared.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Franchise.Domain.Enums;
using MediatR;
using Shared.Common.Exceptions;

namespace Franchise.Application.Features.AdminFranchise.Commands.RejectSiteInspection;

public class RejectSiteInspectionCommand : IRequest<ApiResponse<string>>
{
    public Guid InspectionId { get; set; }
    public Guid AdminId { get; set; }
    public RejectSiteInspectionRequest Dto { get; set; }

    public RejectSiteInspectionCommand(Guid inspectionId, Guid adminId, RejectSiteInspectionRequest dto)
    {
        InspectionId = inspectionId;
        AdminId      = adminId;
        Dto          = dto;
    }
}

public class RejectSiteInspectionCommandHandler : IRequestHandler<RejectSiteInspectionCommand, ApiResponse<string>>
{
    private readonly ISiteInspectionRepository _siteInspectionRepo;
    private readonly IFranchiseApplicationRepository _applicationRepo;
    private readonly IEmailService _emailService;

    public RejectSiteInspectionCommandHandler(
        ISiteInspectionRepository siteInspectionRepo,
        IFranchiseApplicationRepository applicationRepo,
        IEmailService emailService)
    {
        _siteInspectionRepo = siteInspectionRepo;
        _applicationRepo    = applicationRepo;
        _emailService       = emailService;
    }

    public async Task<ApiResponse<string>> Handle(RejectSiteInspectionCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Dto.AdminReviewNote))
            throw new ApiException(ResponseError.AdminReviewNoteRequired);

        var inspection = await _siteInspectionRepo.GetByIdAsync(request.InspectionId);
        if (inspection == null)
            throw new ApiException(ResponseError.SiteInspectionNotFound);

        if (inspection.Status != InspectionStatus.Pending)
            throw new ApiException(ResponseError.SiteInspectionNotPending);

        await _siteInspectionRepo.UpdateStatusAsync(request.InspectionId, InspectionStatus.RejectedByAdmin, request.AdminId, request.Dto.AdminReviewNote);
        await _applicationRepo.UpdateApplicationStatusAsync(inspection.ApplicationId, ApplicationStatus.SurveyRejected, request.AdminId);

        var currApp = inspection.Application;
        if (currApp != null && !string.IsNullOrEmpty(currApp.Email))
        {
            await _emailService.SendAsync(
                currApp.Email,
                "Kết quả khảo sát mặt bằng",
                $"<p>Chào {currApp.FullName},</p><p>Mặt bằng không đạt chỉ tiêu. Lý do: <strong>{request.Dto.AdminReviewNote}</strong></p>");
        }

        return ApiResponse<string>.Success("Site inspection rejected successfully");
    }
}
