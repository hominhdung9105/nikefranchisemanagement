using Franchise.Application.Common;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Franchise.Domain.Entities;
using Franchise.Domain.Enums;
using MediatR;
using Shared.Common.Dtos;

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

    public ApproveApplicationCommandHandler(
        IFranchiseApplicationRepository applicationRepo,
        IFranchiseeRepository franchiseeRepo,
        IEmailService emailService)
    {
        _applicationRepo = applicationRepo;
        _franchiseeRepo = franchiseeRepo;
        _emailService = emailService;
    }

    public async Task<ApiResponse<string>> Handle(ApproveApplicationCommand request, CancellationToken cancellationToken)
    {
        var application = await _applicationRepo.GetApplicationByIdAsync(request.ApplicationId);
        if (application == null)
            return ApiResponse<string>.Fail("Application not found");

        if (application.Status != ApplicationStatus.Submitted)
            return ApiResponse<string>.Fail("Application is not in Submitted status. Cannot approve.");

        // Create new Franchisee from application data
        var franchisee = new Franchise.Domain.Entities.Franchisee
        {
            Id = Guid.NewGuid(),
            ApplicationId = application.Id,
            UserId = Guid.NewGuid(),
            FullName = application.FullName,
            Email = application.Email,
            PhoneNumber = application.PhoneNumber,
            NationalId = application.NationalId,
            Status = FranchiseeStatus.Active,
            CreatedAt = DateTime.UtcNow
        };

        await _franchiseeRepo.CreateFranchiseeAsync(franchisee);

        // Update application status → Approved
        await _applicationRepo.UpdateApplicationStatusAsync(request.ApplicationId, ApplicationStatus.ApprovedApplication, request.ReviewedBy);

        await _emailService.SendAsync(
            application.Email,
            "Đơn đăng ký Nhượng quyền đã được duyệt sơ bộ!",
            $"<p>Chào {application.FullName},</p><p>Hồ sơ của bạn đã được Admin phê duyệt bước sơ bộ. Vui lòng chờ Consultant liên hệ để xác nhận lịch hẹn (Site Inspection)!</p>");

        return ApiResponse<string>.Success("Application approved successfully");
    }
}
