using Shared.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using MediatR;
using Shared.Common.Exceptions;

namespace Franchise.Application.Features.AdminFranchise.Queries.GetApplicationById;

public class GetApplicationByIdQuery : IRequest<ApiResponse<ApplicationDetailResponse>>
{
    public Guid Id { get; set; }

    public GetApplicationByIdQuery(Guid id) => Id = id;
}

public class GetApplicationByIdQueryHandler : IRequestHandler<GetApplicationByIdQuery, ApiResponse<ApplicationDetailResponse>>
{
    private readonly IFranchiseApplicationRepository _applicationRepo;

    public GetApplicationByIdQueryHandler(IFranchiseApplicationRepository applicationRepo)
        => _applicationRepo = applicationRepo;

    public async Task<ApiResponse<ApplicationDetailResponse>> Handle(GetApplicationByIdQuery request, CancellationToken cancellationToken)
    {
        var application = await _applicationRepo.GetApplicationDetailsAsync(request.Id);
        if (application == null)
            throw new ApiException(ResponseError.ApplicationNotFound);

        var response = new ApplicationDetailResponse
        {
            Id                          = application.Id,
            Code                        = application.Code,
            FullName                    = application.FullName,
            Email                       = application.Email,
            PhoneNumber                 = application.PhoneNumber,
            NationalId                  = application.NationalId,
            Address                     = application.Address,
            BusinessExperience          = application.BusinessExperience,
            ExpectedCapital             = application.ExpectedCapital,
            PreferredRegion             = application.PreferredRegion,
            Status                      = application.Status.ToString(),
            ReviewedBy                  = application.ReviewedBy,
            ReviewedAt                  = application.ReviewedAt,
            RejectReason                = application.RejectReason,
            CreatedAt                   = application.CreatedAt,
            UpdatedAt                   = application.UpdatedAt,
            FranchiseeId                = application.Franchisee?.Id,
            ProposedRoyaltyRate         = application.PackageSelection?.ProposedRoyaltyRate,
            ProposedDurationMonths      = application.PackageSelection?.ProposedDurationMonths,
            PackageSelectionNote        = application.PackageSelection?.Notes,
            PackageSelectionSelectedBy  = application.PackageSelection?.SelectedBy,
            PackageSelectionSelectedAt  = application.PackageSelection?.SelectedAt,
            PackageSelectionCreatedAt   = application.PackageSelection?.CreatedAt
        };

        return ApiResponse<ApplicationDetailResponse>.Success(response);
    }
}
