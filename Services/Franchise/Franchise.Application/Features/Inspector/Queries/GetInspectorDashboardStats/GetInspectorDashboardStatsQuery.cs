using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using MediatR;
using Shared.Common;

namespace Franchise.Application.Features.Inspector.Queries.GetInspectorDashboardStats;

public class GetInspectorDashboardStatsQuery : IRequest<ApiResponse<InspectorDashboardResponse>>
{
    public Guid InspectorId { get; }

    public GetInspectorDashboardStatsQuery(Guid inspectorId)
    {
        InspectorId = inspectorId;
    }
}

public class GetInspectorDashboardStatsQueryHandler : IRequestHandler<GetInspectorDashboardStatsQuery, ApiResponse<InspectorDashboardResponse>>
{
    private readonly IFranchiseIntegrationService _integrationService;
    private readonly IUnitOfWork _unitOfWork;

    public GetInspectorDashboardStatsQueryHandler(
        IFranchiseIntegrationService integrationService,
        IUnitOfWork unitOfWork)
    {
        _integrationService = integrationService;
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<InspectorDashboardResponse>> Handle(GetInspectorDashboardStatsQuery request, CancellationToken cancellationToken)
    {
        var stores = await _integrationService.GetStoresByInspectorAsync(request.InspectorId);
        var storeIds = stores.Select(x => x.Id).ToList();
        var progressItems = await _unitOfWork.ConstructionProgress.GetByStoreIdsAsync(storeIds);

        var progressLookup = progressItems
            .GroupBy(x => x.StoreId)
            .ToDictionary(x => x.Key, x => x.Count());

        var response = new InspectorDashboardResponse
        {
            TotalAssignedStores = stores.Count,
            StoresInConstruction = stores.Count(x =>
                x.Status.Equals("Construction", StringComparison.OrdinalIgnoreCase)
                || x.Status.Equals("Finishing", StringComparison.OrdinalIgnoreCase)),
            StoresAwaitingInspection = stores.Count(x =>
                x.Status.Equals("Inspection", StringComparison.OrdinalIgnoreCase)),
            OperationalStores = stores.Count(x =>
                x.Status.Equals("Operational", StringComparison.OrdinalIgnoreCase)),
            TotalProgressUpdates = progressItems.Count,
            AssignedStores = stores
                .OrderByDescending(x => x.CreatedAt)
                .Select(x => new InspectorAssignedStoreItem
                {
                    StoreId = x.Id,
                    StoreName = x.Name,
                    Status = x.Status,
                    Region = x.Region ?? string.Empty,
                    CreatedAt = x.CreatedAt,
                    ProgressUpdates = progressLookup.GetValueOrDefault(x.Id)
                })
                .ToList()
        };

        return ApiResponse<InspectorDashboardResponse>.Success(response);
    }
}
