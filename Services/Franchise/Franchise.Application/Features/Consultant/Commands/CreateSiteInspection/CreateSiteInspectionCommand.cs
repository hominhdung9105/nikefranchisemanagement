using System.Text.Json;
using Shared.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Domain.Entities;
using Franchise.Domain.Enums;
using MediatR;
using Shared.Common.Exceptions;

namespace Franchise.Application.Features.Consultant.Commands.CreateSiteInspection;

public class CreateSiteInspectionCommand : IRequest<ApiResponse<string>>
{
    public Guid ApplicationId { get; set; }
    public Guid ConsultantId { get; set; }
    public CreateSiteInspectionRequest Dto { get; set; }

    public CreateSiteInspectionCommand(Guid applicationId, Guid consultantId, CreateSiteInspectionRequest dto)
    {
        ApplicationId = applicationId;
        ConsultantId  = consultantId;
        Dto           = dto;
    }
}

public class CreateSiteInspectionCommandHandler : IRequestHandler<CreateSiteInspectionCommand, ApiResponse<string>>
{
    private readonly IFranchiseApplicationRepository _applicationRepo;

    public CreateSiteInspectionCommandHandler(IFranchiseApplicationRepository applicationRepo)
        => _applicationRepo = applicationRepo;

    public async Task<ApiResponse<string>> Handle(CreateSiteInspectionCommand request, CancellationToken cancellationToken)
    {
        if (request.Dto.Area <= 0)
            throw new ApiException(ResponseError.AreaMustBePositive);

        if (request.Dto.Images == null || request.Dto.Images.Count == 0 || request.Dto.Images.All(string.IsNullOrWhiteSpace))
            throw new ApiException(ResponseError.ImagesRequired);

        if (string.IsNullOrWhiteSpace(request.Dto.AddressLine) ||
            string.IsNullOrWhiteSpace(request.Dto.City) ||
            string.IsNullOrWhiteSpace(request.Dto.Region))
            throw new ApiException(ResponseError.AddressFieldsRequired);

        var application = await _applicationRepo.GetApplicationByIdAsync(request.ApplicationId);
        if (application == null)
            throw new ApiException(ResponseError.ApplicationNotFound);

        if (application.AssignedConsultantId != request.ConsultantId)
            throw new ApiException(ResponseError.ApplicationNotBelongToConsultant);

        if (application.Status != ApplicationStatus.AppointmentScheduled)
            throw new ApiException(ResponseError.ApplicationNotAppointmentScheduled);

        var existing = await _applicationRepo.GetSiteInspectionByApplicationIdAsync(request.ApplicationId);
        if (existing != null)
            throw new ApiException(ResponseError.SiteInspectionAlreadyExists);

        var imagesJson = JsonSerializer.Serialize(
            request.Dto.Images.Where(x => !string.IsNullOrWhiteSpace(x)).Select(x => x.Trim()));

        var inspection = new SiteInspection
        {
            Id                 = Guid.NewGuid(),
            ApplicationId      = request.ApplicationId,
            InspectionDate     = request.Dto.InspectionDate,
            AddressLine        = request.Dto.AddressLine.Trim(),
            City               = request.Dto.City.Trim(),
            Region             = request.Dto.Region.Trim(),
            Area               = request.Dto.Area,
            FrontWidth         = request.Dto.FrontWidth,
            IsOwnedByApplicant = request.Dto.IsOwnedByApplicant,
            MonthlyRent        = request.Dto.MonthlyRent,
            Notes              = request.Dto.Notes?.Trim(),
            Images             = imagesJson,
            Status             = InspectionStatus.Pending,
            InspectedBy        = request.ConsultantId,
            CreatedAt          = DateTime.UtcNow
        };

        await _applicationRepo.CreateSiteInspectionAsync(inspection);
        await _applicationRepo.UpdateApplicationStatusAsync(request.ApplicationId, ApplicationStatus.SurveySubmitted);

        return ApiResponse<string>.Success("Site inspection submitted successfully");
    }
}
