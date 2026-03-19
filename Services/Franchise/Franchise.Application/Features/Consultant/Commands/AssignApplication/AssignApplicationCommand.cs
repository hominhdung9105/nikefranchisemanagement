using Franchise.Application.Common;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Franchise.Domain.Enums;
using MediatR;
using Shared.Common.Dtos;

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
    private readonly IEmailService _emailService;

    public AssignApplicationCommandHandler(
        IFranchiseApplicationRepository applicationRepo,
        IEmailService emailService)
    {
        _applicationRepo = applicationRepo;
        _emailService = emailService;
    }

    public async Task<ApiResponse<string>> Handle(AssignApplicationCommand request, CancellationToken cancellationToken)
    {
        var application = await _applicationRepo.GetApplicationByIdAsync(request.ApplicationId);
        if (application == null)
            return ApiResponse<string>.Fail("Application not found");

        if (application.Status != ApplicationStatus.ApprovedApplication)
            return ApiResponse<string>.Fail("Application is not in ApprovedApplication status. Cannot assign.");

        if (application.AssignedConsultantId.HasValue)
            return ApiResponse<string>.Fail("Application already has a consultant assigned.");

        var assignedAt = DateTime.UtcNow;
        var success = await _applicationRepo.TryAssignConsultantAsync(request.ApplicationId, request.ConsultantId, assignedAt);
        if (!success)
            return ApiResponse<string>.Fail("Fail assign to consultant");

        var subject = "[Franchise] Hồ sơ của bạn đang được tư vấn";
        var body =
            $"<p>Chào {application.FullName},</p>" +
            $"<p>Hồ sơ franchise với mã <strong>{application.Code}</strong> " +
            $"đã được một Consultant tiếp nhận và đang được xử lý.</p>" +
            "<p>Chúng tôi sẽ sớm liên hệ với bạn để trao đổi chi tiết.</p>";

        await _emailService.SendAsync(application.Email, subject, body);

        return ApiResponse<string>.Success("Application assigned successfully");
    }
}
