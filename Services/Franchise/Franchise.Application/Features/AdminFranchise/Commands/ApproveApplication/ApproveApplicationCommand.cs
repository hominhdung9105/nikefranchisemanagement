using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Franchise.Domain.Enums;
using MediatR;
using Shared.Common;
using Shared.Common.Exceptions;
using FranchiseeEntity = Franchise.Domain.Entities.Franchisee;

namespace Franchise.Application.Features.AdminFranchise.Commands.ApproveApplication;

public class ApproveApplicationCommand : IRequest<ApiResponse<string>>
{
    public Guid ApplicationId { get; set; }
    public Guid ReviewedBy { get; set; }

    public ApproveApplicationCommand(Guid applicationId, Guid reviewedBy)
    {
        ApplicationId = applicationId;
        ReviewedBy = reviewedBy;
    }
}

public class ApproveApplicationCommandHandler : IRequestHandler<ApproveApplicationCommand, ApiResponse<string>>
{
    private readonly IFranchiseApplicationRepository _applicationRepo;
    private readonly IFranchiseeRepository _franchiseeRepo;
    private readonly IProfileServiceClient _profileServiceClient;
    private readonly IEmailService _emailService;

    public ApproveApplicationCommandHandler(
        IFranchiseApplicationRepository applicationRepo,
        IFranchiseeRepository franchiseeRepo,
        IProfileServiceClient profileServiceClient,
        IEmailService emailService)
    {
        _applicationRepo = applicationRepo;
        _franchiseeRepo = franchiseeRepo;
        _profileServiceClient = profileServiceClient;
        _emailService = emailService;
    }

    public async Task<ApiResponse<string>> Handle(ApproveApplicationCommand request, CancellationToken cancellationToken)
    {
        var application = await _applicationRepo.GetApplicationByIdAsync(request.ApplicationId);
        if (application == null)
            throw new ApiException(ResponseError.ApplicationNotFound);

        if (application.Status != ApplicationStatus.Submitted)
            throw new ApiException(ResponseError.ApplicationNotSubmitted);

        var franchisee = new FranchiseeEntity
        {
            Id = Guid.NewGuid(),
            ApplicationId = application.Id,
            FullName = application.FullName,
            Email = application.Email,
            PhoneNumber = application.PhoneNumber,
            NationalId = application.NationalId,
            Status = FranchiseeStatus.Active,
            CreatedAt = DateTime.UtcNow
        };
        await _franchiseeRepo.CreateFranchiseeAsync(franchisee);

        await _applicationRepo.UpdateApplicationStatusAsync(
            request.ApplicationId, ApplicationStatus.ApprovedApplication, request.ReviewedBy);

        await _emailService.PublishApplicationApprovedAsync(application.Email, application.FullName, application.Code);

        var consultants = await _profileServiceClient.GetActiveConsultantProfilesByRegionAsync(
            application.PreferredRegion,
            cancellationToken);

        if (consultants.Count > 0)
        {
            var consultantLoads = new List<(Guid ConsultantId, int ActiveCount)>();
            foreach (var consultant in consultants)
            {
                var activeCount = await _applicationRepo.GetConsultantActiveApplicationsCountAsync(consultant.UserId);
                if (activeCount < consultant.MaxActiveApplications)
                {
                    consultantLoads.Add((consultant.UserId, activeCount));
                }
            }

            var bestConsultant = consultantLoads
                .OrderBy(x => x.ActiveCount)
                .ThenBy(x => x.ConsultantId)
                .FirstOrDefault();

            if (bestConsultant.ConsultantId != Guid.Empty)
            {
                var assignedAt = DateTime.UtcNow;
                var assigned = await _applicationRepo.TryAssignConsultantAsync(
                    request.ApplicationId,
                    bestConsultant.ConsultantId,
                    assignedAt);

                if (assigned)
                {
                    await _emailService.PublishConsultantAssignedAsync(application.Email, application.FullName, application.Code);
                }
            }
        }

        return ApiResponse<string>.Success("Application approved successfully");
    }
}
