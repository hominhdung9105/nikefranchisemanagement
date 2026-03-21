using Shared.Common;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Franchise.Domain.Enums;
using MediatR;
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
        ReviewedBy    = reviewedBy;
    }
}

public class ApproveApplicationCommandHandler : IRequestHandler<ApproveApplicationCommand, ApiResponse<string>>
{
    private readonly IFranchiseApplicationRepository _applicationRepo;
    private readonly IFranchiseeRepository _franchiseeRepo;
    private readonly IEmailService _emailService;

    public ApproveApplicationCommandHandler(
        IFranchiseApplicationRepository applicationRepo,
        IFranchiseeRepository franchiseeRepo,
        IEmailService emailService)
    {
        _applicationRepo = applicationRepo;
        _franchiseeRepo  = franchiseeRepo;
        _emailService    = emailService;
    }

    public async Task<ApiResponse<string>> Handle(ApproveApplicationCommand request, CancellationToken cancellationToken)
    {
        var application = await _applicationRepo.GetApplicationByIdAsync(request.ApplicationId);
        if (application == null)
            throw new ApiException(ResponseError.ApplicationNotFound);

        if (application.Status != ApplicationStatus.Submitted)
            throw new ApiException(ResponseError.ApplicationNotSubmitted);

        await _applicationRepo.UpdateApplicationStatusAsync(
            request.ApplicationId, ApplicationStatus.ApprovedApplication, request.ReviewedBy);

        var franchisee = new FranchiseeEntity
        {
            Id            = Guid.NewGuid(),
            ApplicationId = application.Id,
            FullName      = application.FullName,
            Email         = application.Email,
            PhoneNumber   = application.PhoneNumber,
            NationalId    = application.NationalId,
            Status        = FranchiseeStatus.Active,
            CreatedAt     = DateTime.UtcNow
        };
        await _franchiseeRepo.CreateFranchiseeAsync(franchisee);

        await _emailService.SendAsync(
            application.Email,
            "Thông báo từ hệ thống Nhượng quyền (Franchise)",
            $"<p>Chào {application.FullName},</p><p>Hồ sơ của bạn đã được DUYỆT. Cố vấn nhượng quyền sẽ liên hệ với bạn sớm.</p>");

        return ApiResponse<string>.Success("Application approved successfully");
    }
}
