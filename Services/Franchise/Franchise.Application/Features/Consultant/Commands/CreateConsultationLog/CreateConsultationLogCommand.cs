using Shared.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Domain.Enums;
using MediatR;
using Shared.Common.Exceptions;

namespace Franchise.Application.Features.Consultant.Commands.CreateConsultationLog;

public class CreateConsultationLogCommand : IRequest<ApiResponse<string>>
{
    public Guid ApplicationId { get; set; }
    public Guid ConsultantId { get; set; }
    public CreateConsultationLogRequest Dto { get; set; }

    public CreateConsultationLogCommand(Guid applicationId, Guid consultantId, CreateConsultationLogRequest dto)
    {
        ApplicationId = applicationId;
        ConsultantId  = consultantId;
        Dto           = dto;
    }
}

public class CreateConsultationLogCommandHandler : IRequestHandler<CreateConsultationLogCommand, ApiResponse<string>>
{
    private readonly IFranchiseApplicationRepository _applicationRepo;

    public CreateConsultationLogCommandHandler(IFranchiseApplicationRepository applicationRepo)
        => _applicationRepo = applicationRepo;

    public async Task<ApiResponse<string>> Handle(CreateConsultationLogCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Dto.ContactMethod))
            throw new ApiException(ResponseError.ContactMethodRequired);

        if (string.IsNullOrWhiteSpace(request.Dto.Summary))
            throw new ApiException(ResponseError.SummaryRequired);

        if (request.Dto.AppointmentDate.HasValue && request.Dto.AppointmentDate.Value <= DateTime.UtcNow)
            throw new ApiException(ResponseError.AppointmentDateMustBeFuture);

        var application = await _applicationRepo.GetApplicationByIdAsync(request.ApplicationId);
        if (application == null)
            throw new ApiException(ResponseError.ApplicationNotFound);

        if (application.AssignedConsultantId != request.ConsultantId)
            throw new ApiException(ResponseError.ApplicationNotBelongToConsultant);

        if (application.Status != ApplicationStatus.Assigned)
            throw new ApiException(ResponseError.ApplicationNotAssigned);

        var log = new Franchise.Domain.Entities.ConsultationLog
        {
            Id                  = Guid.NewGuid(),
            ApplicationId       = request.ApplicationId,
            ConsultantId        = request.ConsultantId,
            ContactMethod       = request.Dto.ContactMethod.Trim(),
            Summary             = request.Dto.Summary.Trim(),
            AppointmentDate     = request.Dto.AppointmentDate,
            AppointmentLocation = request.Dto.AppointmentLocation?.Trim(),
            NextAction          = request.Dto.NextAction?.Trim(),
            CreatedAt           = DateTime.UtcNow
        };

        await _applicationRepo.CreateConsultationLogAsync(log);
        await _applicationRepo.UpdateApplicationStatusAsync(request.ApplicationId, ApplicationStatus.AppointmentScheduled);

        return ApiResponse<string>.Success("Consultation log created successfully");
    }
}
