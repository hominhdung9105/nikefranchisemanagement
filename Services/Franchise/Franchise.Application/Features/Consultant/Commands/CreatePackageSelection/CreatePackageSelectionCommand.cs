using Shared.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Domain.Entities;
using Franchise.Domain.Enums;
using MediatR;
using Shared.Common.Exceptions;

namespace Franchise.Application.Features.Consultant.Commands.CreatePackageSelection;

public class CreatePackageSelectionCommand : IRequest<ApiResponse<string>>
{
    public Guid ApplicationId { get; set; }
    public Guid ConsultantId { get; set; }
    public CreatePackageSelectionRequest Dto { get; set; }

    public CreatePackageSelectionCommand(Guid applicationId, Guid consultantId, CreatePackageSelectionRequest dto)
    {
        ApplicationId = applicationId;
        ConsultantId  = consultantId;
        Dto           = dto;
    }
}

public class CreatePackageSelectionCommandHandler : IRequestHandler<CreatePackageSelectionCommand, ApiResponse<string>>
{
    private readonly IFranchiseApplicationRepository _applicationRepo;

    public CreatePackageSelectionCommandHandler(IFranchiseApplicationRepository applicationRepo)
        => _applicationRepo = applicationRepo;

    public async Task<ApiResponse<string>> Handle(CreatePackageSelectionCommand request, CancellationToken cancellationToken)
    {
        if (request.Dto.PackageId == Guid.Empty)
            throw new ApiException(ResponseError.PackageIdRequired);

        if (request.Dto.ProposedRoyaltyRate < 5 || request.Dto.ProposedRoyaltyRate > 20)
            throw new ApiException(ResponseError.InvalidRoyaltyRate);

        if (request.Dto.ProposedDurationMonths <= 0)
            throw new ApiException(ResponseError.InvalidDurationMonths);

        var application = await _applicationRepo.GetApplicationByIdAsync(request.ApplicationId);
        if (application == null)
            throw new ApiException(ResponseError.ApplicationNotFound);

        if (application.AssignedConsultantId != request.ConsultantId)
            throw new ApiException(ResponseError.ApplicationNotBelongToConsultant);

        if (application.Status != ApplicationStatus.SurveyApproved)
            throw new ApiException(ResponseError.ApplicationNotSurveyApproved);

        var package = await _applicationRepo.GetPackageByIdAsync(request.Dto.PackageId);
        if (package == null)
            throw new ApiException(ResponseError.PackageNotFound);

        if (!package.IsActive)
            throw new ApiException(ResponseError.PackageNotActive);

        var inspection = await _applicationRepo.GetSiteInspectionByApplicationIdAsync(request.ApplicationId);
        if (inspection == null)
            throw new ApiException(ResponseError.SiteInspectionNotFound);

        if (inspection.Area < package.MinArea)
            throw new ApiException(ResponseError.AreaBelowPackageMinimum);

        var selection = new PackageSelection
        {
            Id                     = Guid.NewGuid(),
            ApplicationId          = request.ApplicationId,
            PackageId              = request.Dto.PackageId,
            ProposedRoyaltyRate    = request.Dto.ProposedRoyaltyRate,
            ProposedDurationMonths = request.Dto.ProposedDurationMonths,
            Notes                  = request.Dto.Notes?.Trim(),
            SelectedBy             = request.ConsultantId,
            SelectedAt             = DateTime.UtcNow,
            CreatedAt              = DateTime.UtcNow
        };

        try
        {
            await _applicationRepo.CreatePackageSelectionAsync(selection);
        }
        catch
        {
            throw new ApiException(ResponseError.PackageSelectionAlreadyExists);
        }

        await _applicationRepo.UpdateApplicationStatusAsync(request.ApplicationId, ApplicationStatus.PackageSelected);

        return ApiResponse<string>.Success("Package selected successfully");
    }
}
