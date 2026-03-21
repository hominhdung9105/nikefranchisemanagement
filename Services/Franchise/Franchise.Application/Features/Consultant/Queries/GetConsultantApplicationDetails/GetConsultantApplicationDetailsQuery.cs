using Shared.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using MediatR;
using Shared.Common.Exceptions;

namespace Franchise.Application.Features.Consultant.Queries.GetConsultantApplicationDetails;

public class GetConsultantApplicationDetailsQuery : IRequest<ApiResponse<ApplicationDetailResponse>>
{
    public Guid ApplicationId { get; set; }
    public Guid ConsultantId { get; set; }

    public GetConsultantApplicationDetailsQuery(Guid applicationId, Guid consultantId)
    {
        ApplicationId = applicationId;
        ConsultantId  = consultantId;
    }
}

public class GetConsultantApplicationDetailsQueryHandler : IRequestHandler<GetConsultantApplicationDetailsQuery, ApiResponse<ApplicationDetailResponse>>
{
    private readonly IFranchiseApplicationRepository _applicationRepo;

    public GetConsultantApplicationDetailsQueryHandler(IFranchiseApplicationRepository applicationRepo)
        => _applicationRepo = applicationRepo;

    public async Task<ApiResponse<ApplicationDetailResponse>> Handle(GetConsultantApplicationDetailsQuery request, CancellationToken cancellationToken)
    {
        var application = await _applicationRepo.GetApplicationDetailsAsync(request.ApplicationId);
        if (application == null)
            throw new ApiException(ResponseError.ApplicationNotFound);

        if (application.AssignedConsultantId != request.ConsultantId)
            throw new ApiException(ResponseError.ApplicationNotBelongToConsultant);

        return ApiResponse<ApplicationDetailResponse>.Success(new ApplicationDetailResponse
        {
            Id                     = application.Id,
            Code                   = application.Code,
            FullName               = application.FullName,
            Email                  = application.Email,
            PhoneNumber            = application.PhoneNumber,
            NationalId             = application.NationalId,
            Address                = application.Address,
            BusinessExperience     = application.BusinessExperience,
            ExpectedCapital        = application.ExpectedCapital,
            PreferredRegion        = application.PreferredRegion,
            Status                 = application.Status.ToString(),
            ReviewedBy             = application.ReviewedBy,
            ReviewedAt             = application.ReviewedAt,
            RejectReason           = application.RejectReason,
            CreatedAt              = application.CreatedAt,
            UpdatedAt              = application.UpdatedAt,
            ProposedRoyaltyRate    = application.PackageSelection?.ProposedRoyaltyRate,
            ProposedDurationMonths = application.PackageSelection?.ProposedDurationMonths,
            PackageSelectionNote   = application.PackageSelection?.Notes
        });
    }
}
