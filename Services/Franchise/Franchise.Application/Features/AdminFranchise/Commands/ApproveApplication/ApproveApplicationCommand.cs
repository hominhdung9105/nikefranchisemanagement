using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Franchise.Domain.Enums;
using MediatR;
using Shared.Common;
using Shared.Common.Exceptions;
using Shared.EventBus.Abstractions;
using Shared.IntegrationEvents.Events.Franchise;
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
    private readonly IEmailService _emailService;
    private readonly IEventBus _eventBus;

    public ApproveApplicationCommandHandler(
        IFranchiseApplicationRepository applicationRepo,
        IFranchiseeRepository franchiseeRepo,
        IEmailService emailService,
        IEventBus eventBus)
    {
        _applicationRepo = applicationRepo;
        _franchiseeRepo = franchiseeRepo;
        _emailService = emailService;
        _eventBus = eventBus;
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
        await _eventBus.PublishAsync(new FranchiseApplicationApprovedIntegrationEvent
        {
            ApplicationId = application.Id,
            ApplicationCode = application.Code,
            FullName = application.FullName,
            Email = application.Email,
            PreferredRegion = application.PreferredRegion
        });

        return ApiResponse<string>.Success("Application approved successfully");
    }
}
