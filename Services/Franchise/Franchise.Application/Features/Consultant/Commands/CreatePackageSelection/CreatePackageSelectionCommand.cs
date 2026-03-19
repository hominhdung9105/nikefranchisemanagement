using Franchise.Application.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Domain.Entities;
using Franchise.Domain.Enums;
using MediatR;
using Shared.Common.Dtos;

namespace Franchise.Application.Features.Consultant.Commands.CreatePackageSelection;

public class CreatePackageSelectionCommand : IRequest<ApiResponse<string>>
{
    public Guid ApplicationId { get; set; }
    public Guid ConsultantId { get; set; }
    public CreatePackageSelectionRequest Dto { get; set; }

    public CreatePackageSelectionCommand(Guid applicationId, Guid consultantId, CreatePackageSelectionRequest dto)
    {
        ApplicationId = applicationId;
        ConsultantId = consultantId;
        Dto = dto;
    }
}

public class CreatePackageSelectionCommandHandler : IRequestHandler<CreatePackageSelectionCommand, ApiResponse<string>>
{
    private readonly IFranchiseApplicationRepository _applicationRepo;

    public CreatePackageSelectionCommandHandler(IFranchiseApplicationRepository applicationRepo)
    {
        _applicationRepo = applicationRepo;
    }

    public async Task<ApiResponse<string>> Handle(CreatePackageSelectionCommand request, CancellationToken cancellationToken)
    {
        if (request.Dto.PackageId == Guid.Empty)
            return ApiResponse<string>.Fail("PackageId is required");

        if (request.Dto.ProposedRoyaltyRate < 5 || request.Dto.ProposedRoyaltyRate > 20)
            return ApiResponse<string>.Fail("ProposedRoyaltyRate must be between 5 and 20");

        if (request.Dto.ProposedDurationMonths <= 0)
            return ApiResponse<string>.Fail("ProposedDurationMonths must be greater than 0");

        var application = await _applicationRepo.GetApplicationByIdAsync(request.ApplicationId);
        if (application == null)
            return ApiResponse<string>.Fail("Application not found");

        if (application.AssignedConsultantId != request.ConsultantId)
            return ApiResponse<string>.Fail("Application does not belong to the current consultant");

        if (application.Status != ApplicationStatus.SurveyApproved)
            return ApiResponse<string>.Fail("Application is not in SurveyApproved status. Cannot select package.");

        var package = await _applicationRepo.GetPackageByIdAsync(request.Dto.PackageId);
        if (package == null)
            return ApiResponse<string>.Fail("Package not found");

        if (!package.IsActive)
            return ApiResponse<string>.Fail("Package is not active");

        var inspection = await _applicationRepo.GetSiteInspectionByApplicationIdAsync(request.ApplicationId);
        if (inspection == null)
            return ApiResponse<string>.Fail("SiteInspection not found for this application");

        if (inspection.Area < package.MinArea)
            return ApiResponse<string>.Fail($"Diện tích mặt bằng ({inspection.Area}) nhỏ hơn MinArea của gói ({package.MinArea}).");

        var selection = new PackageSelection
        {
            Id = Guid.NewGuid(),
            ApplicationId = request.ApplicationId,
            PackageId = request.Dto.PackageId,
            ProposedRoyaltyRate = request.Dto.ProposedRoyaltyRate,
            ProposedDurationMonths = request.Dto.ProposedDurationMonths,
            Notes = request.Dto.Notes?.Trim(),
            SelectedBy = request.ConsultantId,
            SelectedAt = DateTime.UtcNow,
            CreatedAt = DateTime.UtcNow
        };

        try
        {
            await _applicationRepo.CreatePackageSelectionAsync(selection);
        }
        catch
        {
            return ApiResponse<string>.Fail("PackageSelection already exists for this application");
        }

        await _applicationRepo.UpdateApplicationStatusAsync(request.ApplicationId, ApplicationStatus.PackageSelected);

        return ApiResponse<string>.Success("Package selected successfully");
    }
}
