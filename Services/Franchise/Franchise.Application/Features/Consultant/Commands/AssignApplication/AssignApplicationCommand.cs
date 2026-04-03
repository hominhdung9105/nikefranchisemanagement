using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Franchise.Domain.Enums;
using MediatR;
using Shared.Common;
using Shared.Common.Exceptions;

namespace Franchise.Application.Features.Consultant.Commands.AssignApplication;

public class AssignApplicationCommand : IRequest<ApiResponse<string>>
{
    public Guid ApplicationId { get; set; }
    public Guid ConsultantId { get; set; }

    public AssignApplicationCommand(Guid applicationId, Guid consultantId)
    {
        ApplicationId = applicationId;
        ConsultantId = consultantId;
    }
}

public class AssignApplicationCommandHandler : IRequestHandler<AssignApplicationCommand, ApiResponse<string>>
{
    private readonly IFranchiseApplicationRepository _applicationRepo;
    private readonly IProfileServiceClient _profileServiceClient;
    private readonly IEmailService _emailService;

    public AssignApplicationCommandHandler(
        IFranchiseApplicationRepository applicationRepo,
        IProfileServiceClient profileServiceClient,
        IEmailService emailService)
    {
        _applicationRepo = applicationRepo;
        _profileServiceClient = profileServiceClient;
        _emailService = emailService;
    }

    public async Task<ApiResponse<string>> Handle(AssignApplicationCommand request, CancellationToken cancellationToken)
    {
        var application = await _applicationRepo.GetApplicationByIdAsync(request.ApplicationId);
        if (application == null)
            throw new ApiException(ResponseError.ApplicationNotFound);

        if (application.Status != ApplicationStatus.ApprovedApplication)
            throw new ApiException(ResponseError.ApplicationNotApprovedForAssignment);

        if (application.AssignedConsultantId.HasValue)
            throw new ApiException(ResponseError.ConsultantAlreadyAssigned);

        var profile = await _profileServiceClient.GetConsultantProfileAsync(request.ConsultantId, cancellationToken);

        if (profile == null || !profile.IsActive)
            throw new ApiException(ResponseError.ConsultantProfileNotFound);

        if (!string.Equals(application.PreferredRegion, profile.Region, StringComparison.OrdinalIgnoreCase))
            throw new ApiException(ResponseError.RegionMismatch);

        var activeCount = await _applicationRepo.GetConsultantActiveApplicationsCountAsync(request.ConsultantId);

        if (activeCount >= profile.MaxActiveApplications)
            throw new ApiException(ResponseError.MaximumActiveApplicationsReached);

        var success = await _applicationRepo.TryAssignConsultantAsync(request.ApplicationId, request.ConsultantId, DateTime.UtcNow);
        if (!success)
            throw new ApiException(ResponseError.AssignConsultantFailed);

        await _emailService.PublishConsultantAssignedAsync(application.Email, application.FullName, application.Code);

        return ApiResponse<string>.Success("Application assigned successfully");
    }
}
