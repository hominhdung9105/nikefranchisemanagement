using Shared.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using Franchise.Domain.Enums;
using MediatR;
using Shared.Common.Exceptions;

namespace Franchise.Application.Features.AdminFranchise.Commands.RejectApplication;

public class RejectApplicationCommand : IRequest<ApiResponse<string>>
{
    public Guid ApplicationId { get; set; }
    public Guid ReviewedBy { get; set; }
    public RejectApplicationRequest Dto { get; set; }

    public RejectApplicationCommand(Guid applicationId, Guid reviewedBy, RejectApplicationRequest dto)
    {
        ApplicationId = applicationId;
        ReviewedBy    = reviewedBy;
        Dto           = dto;
    }
}

public class RejectApplicationCommandHandler : IRequestHandler<RejectApplicationCommand, ApiResponse<string>>
{
    private readonly IFranchiseApplicationRepository _applicationRepo;
    private readonly IEmailService _emailService;

    public RejectApplicationCommandHandler(
        IFranchiseApplicationRepository applicationRepo,
        IEmailService emailService)
    {
        _applicationRepo = applicationRepo;
        _emailService    = emailService;
    }

    public async Task<ApiResponse<string>> Handle(RejectApplicationCommand request, CancellationToken cancellationToken)
    {
        if (string.IsNullOrWhiteSpace(request.Dto.RejectReason))
            throw new ApiException(ResponseError.RejectReasonRequired);

        var application = await _applicationRepo.GetApplicationByIdAsync(request.ApplicationId);
        if (application == null)
            throw new ApiException(ResponseError.ApplicationNotFound);

        if (application.Status != ApplicationStatus.Submitted)
            throw new ApiException(ResponseError.ApplicationNotSubmittedForRejection);

        await _applicationRepo.UpdateApplicationStatusAsync(
            request.ApplicationId, ApplicationStatus.RejectedApplication,
            request.ReviewedBy, request.Dto.RejectReason);

        await _emailService.SendAsync(
            application.Email,
            "Thông báo từ hệ thống Nhượng quyền (Franchise)",
            $"<p>Chào {application.FullName},</p><p>Rất tiếc hồ sơ của bạn tạm thời chưa phù hợp. Lý do được ghi chú: <strong>{request.Dto.RejectReason}</strong></p>");

        return ApiResponse<string>.Success("Application rejected successfully");
    }
}
