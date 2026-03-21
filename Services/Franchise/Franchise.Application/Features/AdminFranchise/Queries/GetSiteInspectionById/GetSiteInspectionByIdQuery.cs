using Shared.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using MediatR;
using Shared.Common.Dtos;
using Shared.Common.Exceptions;
using System.Text.Json;

namespace Franchise.Application.Features.AdminFranchise.Queries.GetSiteInspectionById;

public class GetSiteInspectionByIdQuery : IRequest<ApiResponse<SiteInspectionDetailResponse>>
{
    public Guid Id { get; set; }

    public GetSiteInspectionByIdQuery(Guid id)
    {
        Id = id;
    }
}

public class GetSiteInspectionByIdQueryHandler : IRequestHandler<GetSiteInspectionByIdQuery, ApiResponse<SiteInspectionDetailResponse>>
{
    private readonly ISiteInspectionRepository _siteInspectionRepo;

    public GetSiteInspectionByIdQueryHandler(ISiteInspectionRepository siteInspectionRepo)
    {
        _siteInspectionRepo = siteInspectionRepo;
    }

    public async Task<ApiResponse<SiteInspectionDetailResponse>> Handle(GetSiteInspectionByIdQuery request, CancellationToken cancellationToken)
    {
        var inspection = await _siteInspectionRepo.GetByIdAsync(request.Id);
        if (inspection == null)
            return ApiResponse<SiteInspectionDetailResponse>.Fail(ResponseError.SiteInspectionNotFound);

        List<string> images;
        try
        {
            images = JsonSerializer.Deserialize<List<string>>(inspection.Images) ?? new List<string>();
        }
        catch
        {
            images = new List<string>();
        }

        var response = new SiteInspectionDetailResponse
        {
            Id = inspection.Id,
            ApplicationId = inspection.ApplicationId,
            ApplicationCode = inspection.Application?.Code ?? string.Empty,
            ApplicantName = inspection.Application?.FullName ?? string.Empty,
            InspectionDate = inspection.InspectionDate,
            AddressLine = inspection.AddressLine,
            City = inspection.City,
            Region = inspection.Region,
            Area = inspection.Area,
            FrontWidth = inspection.FrontWidth,
            IsOwnedByApplicant = inspection.IsOwnedByApplicant,
            MonthlyRent = inspection.MonthlyRent,
            Notes = inspection.Notes,
            Images = images,
            Status = inspection.Status.ToString(),
            InspectedBy = inspection.InspectedBy,
            ReviewedBy = inspection.ReviewedBy,
            ReviewedAt = inspection.ReviewedAt,
            AdminReviewNote = inspection.AdminReviewNote,
            CreatedAt = inspection.CreatedAt
        };

        return ApiResponse<SiteInspectionDetailResponse>.Success(response);
    }
}
