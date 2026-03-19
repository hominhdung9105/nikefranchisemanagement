using System.Text.Json;
using Franchise.Application.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Domain.Entities;
using Franchise.Domain.Enums;
using MediatR;
using Shared.Common.Dtos;

namespace Franchise.Application.Features.Consultant.Commands.CreateSiteInspection;

public class CreateSiteInspectionCommand : IRequest<ApiResponse<string>>
{
    public Guid ApplicationId { get; set; }
    public Guid ConsultantId { get; set; }
    public CreateSiteInspectionRequest Dto { get; set; }

    public CreateSiteInspectionCommand(Guid applicationId, Guid consultantId, CreateSiteInspectionRequest dto)
    {
        ApplicationId = applicationId;
        ConsultantId = consultantId;
        Dto = dto;
    }
}

public class CreateSiteInspectionCommandHandler : IRequestHandler<CreateSiteInspectionCommand, ApiResponse<string>>
{
    private readonly IFranchiseApplicationRepository _applicationRepo;

    public CreateSiteInspectionCommandHandler(IFranchiseApplicationRepository applicationRepo)
    {
        _applicationRepo = applicationRepo;
    }

    public async Task<ApiResponse<string>> Handle(CreateSiteInspectionCommand request, CancellationToken cancellationToken)
    {
        if (request.Dto.Area <= 0)
            return ApiResponse<string>.Fail("Area must be greater than 0");

        if (request.Dto.Images == null || request.Dto.Images.Count == 0 || request.Dto.Images.All(string.IsNullOrWhiteSpace))
            return ApiResponse<string>.Fail("Images must not be empty");

        if (string.IsNullOrWhiteSpace(request.Dto.AddressLine) ||
            string.IsNullOrWhiteSpace(request.Dto.City) ||
            string.IsNullOrWhiteSpace(request.Dto.Region))
        {
            return ApiResponse<string>.Fail("AddressLine, City, and Region are required");
        }

        var application = await _applicationRepo.GetApplicationByIdAsync(request.ApplicationId);
        if (application == null)
            return ApiResponse<string>.Fail("Application not found");

        if (application.AssignedConsultantId != request.ConsultantId)
            return ApiResponse<string>.Fail("Application does not belong to the current consultant");

        if (application.Status != ApplicationStatus.AppointmentScheduled)
            return ApiResponse<string>.Fail("Application is not in AppointmentScheduled status. Cannot submit site inspection.");

        var existing = await _applicationRepo.GetSiteInspectionByApplicationIdAsync(request.ApplicationId);
        if (existing != null)
            return ApiResponse<string>.Fail("SiteInspection already exists for this application");

        var imagesJson = JsonSerializer.Serialize(request.Dto.Images.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()));

        var inspection = new SiteInspection
        {
            Id = Guid.NewGuid(),
            ApplicationId = request.ApplicationId,
            InspectionDate = request.Dto.InspectionDate,
            AddressLine = request.Dto.AddressLine.Trim(),
            City = request.Dto.City.Trim(),
            Region = request.Dto.Region.Trim(),
            Area = request.Dto.Area,
            FrontWidth = request.Dto.FrontWidth,
            IsOwnedByApplicant = request.Dto.IsOwnedByApplicant,
            MonthlyRent = request.Dto.MonthlyRent,
            Notes = request.Dto.Notes?.Trim(),
            Images = imagesJson,
            Status = InspectionStatus.Pending,
            InspectedBy = request.ConsultantId,
            CreatedAt = DateTime.UtcNow
        };

        await _applicationRepo.CreateSiteInspectionAsync(inspection);
        await _applicationRepo.UpdateApplicationStatusAsync(request.ApplicationId, ApplicationStatus.SurveySubmitted);

        return ApiResponse<string>.Success("Site inspection submitted successfully");
    }
}
