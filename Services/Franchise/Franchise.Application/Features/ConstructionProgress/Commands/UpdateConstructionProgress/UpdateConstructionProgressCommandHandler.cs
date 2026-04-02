using Franchise.Application.Common.Interfaces.Repositories;
using Franchise.Application.Features.ConstructionProgress.Commands.Dtos;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using MediatR;
using Shared.Common;
using Shared.Common.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace Franchise.Application.Features.ConstructionProgress.Commands.UpdateConstructionProgress;

public class UpdateConstructionProgressCommandHandler : IRequestHandler<UpdateConstructionProgressCommand, ApiResponse<ConstructionProgressResponse>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFranchiseIntegrationService _integrationService;

    public UpdateConstructionProgressCommandHandler(
        IUnitOfWork unitOfWork,
        IFranchiseIntegrationService integrationService)
    {
        _unitOfWork = unitOfWork;
        _integrationService = integrationService;
    }

    public async Task<ApiResponse<ConstructionProgressResponse>> Handle(UpdateConstructionProgressCommand request, CancellationToken cancellationToken)
    {
        var progress = await _unitOfWork.ConstructionProgress.GetByIdAsync(request.Id);
        
        if (progress == null)
            throw new ApiException(ResponseError.ConstructionProgressNotFound);

        if (progress.InspectorId != request.InspectorId)
            throw new ApiException(ResponseError.Unauthorized);

        var isAssigned = await _integrationService.ValidateInspectorStoreAssignmentAsync(
            progress.StoreId,
            request.InspectorId);

        if (!isAssigned)
            throw new ApiException(ResponseError.StoreNotAssignedToInspector);

        progress.StageName = request.StageName.Trim();
        progress.Description = request.Description?.Trim();
        progress.ImageUrl = request.ImageUrl?.Trim();

        await _unitOfWork.ConstructionProgress.UpdateAsync(progress);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        if (request.AdvanceStoreStage)
        {
            var advanced = await _integrationService.AdvanceStoreStageAsync(
                progress.StoreId,
                request.InspectorId,
                request.StageName);

            if (!advanced)
                throw new ApiException(ResponseError.InvalidStoreStatusTransition);
        }

        var response = new ConstructionProgressResponse
        {
            Id = progress.Id,
            StoreId = progress.StoreId,
            StageName = progress.StageName,
            Description = progress.Description,
            ImageUrl = progress.ImageUrl,
            InspectorId = progress.InspectorId,
            CreatedAt = progress.CreatedAt
        };

        return ApiResponse<ConstructionProgressResponse>.Success(response);
    }
}
