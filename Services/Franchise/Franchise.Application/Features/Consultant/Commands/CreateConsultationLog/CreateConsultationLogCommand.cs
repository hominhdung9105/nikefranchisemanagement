using Franchise.Application.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Domain.Entities;
using Franchise.Domain.Enums;
using MediatR;
using Shared.Common.Dtos;

namespace Franchise.Application.Features.Consultant.Commands.CreateConsultationLog;

public class CreateConsultationLogCommand : IRequest<ApiResponse<string>>
{
    public Guid ApplicationId { get; set; }
    public Guid ConsultantId { get; set; }
    public CreateConsultationLogRequest Dto { get; set; }

    public CreateConsultationLogCommand(Guid applicationId, Guid consultantId, CreateConsultationLogRequest dto)
    {
        ApplicationId = applicationId;
        ConsultantId = consultantId;
        Dto = dto;
    }
}

public class CreateConsultationLogCommandHandler : IRequestHandler<CreateConsultationLogCommand, ApiResponse<string>>
{
    private readonly IFranchiseApplicationRepository _applicationRepo;

    public CreateConsultationLogCommandHandler(IFranchiseApplicationRepository applicationRepo)
    {
        _applicationRepo = applicationRepo;
    }

    public async Task<ApiResponse<string>> Handle(CreateConsultationLogCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Dto.ContactMethod))
            return ApiResponse<string>.Fail("ContactMethod is required");

        if (string.IsNullOrWhiteSpace(request.Dto.Summary))
            return ApiResponse<string>.Fail("Summary is required");

        if (request.Dto.AppointmentDate.HasValue && request.Dto.AppointmentDate.Value <= DateTime.UtcNow)
            return ApiResponse<string>.Fail("AppointmentDate must be in the future");

        var application = await _applicationRepo.GetApplicationByIdAsync(request.ApplicationId);
        if (application == null)
            return ApiResponse<string>.Fail("Application not found");

        if (application.AssignedConsultantId != request.ConsultantId)
            return ApiResponse<string>.Fail("Application does not belong to the current consultant");

        if (application.Status != ApplicationStatus.Assigned)
            return ApiResponse<string>.Fail("Application is not in Assigned status. Cannot create consultation log.");

        var log = new ConsultationLog
        {
            Id = Guid.NewGuid(),
            ApplicationId = request.ApplicationId,
            ConsultantId = request.ConsultantId,
            ContactMethod = request.Dto.ContactMethod.Trim(),
            Summary = request.Dto.Summary.Trim(),
            AppointmentDate = request.Dto.AppointmentDate,
            AppointmentLocation = request.Dto.AppointmentLocation?.Trim(),
            NextAction = request.Dto.NextAction?.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        await _applicationRepo.CreateConsultationLogAsync(log);
        await _applicationRepo.UpdateApplicationStatusAsync(request.ApplicationId, ApplicationStatus.AppointmentScheduled);

        return ApiResponse<string>.Success("Consultation log created successfully");
    }
}
