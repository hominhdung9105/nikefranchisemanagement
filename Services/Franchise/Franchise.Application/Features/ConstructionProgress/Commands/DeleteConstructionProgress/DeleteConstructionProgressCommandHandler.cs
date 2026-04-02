using Franchise.Application.Common.Interfaces.Repositories;
using Franchise.Application.Interface.Repositories;
using Franchise.Application.Interface.Services;
using MediatR;
using Shared.Common;
using Shared.Common.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace Franchise.Application.Features.ConstructionProgress.Commands.DeleteConstructionProgress;

public class DeleteConstructionProgressCommandHandler : IRequestHandler<DeleteConstructionProgressCommand, ApiResponse<bool>>
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IFranchiseIntegrationService _integrationService;

    public DeleteConstructionProgressCommandHandler(
        IUnitOfWork unitOfWork,
        IFranchiseIntegrationService integrationService)
    {
        _unitOfWork = unitOfWork;
        _integrationService = integrationService;
    }

    public async Task<ApiResponse<bool>> Handle(DeleteConstructionProgressCommand request, CancellationToken cancellationToken)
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

        await _unitOfWork.ConstructionProgress.DeleteAsync(progress);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ApiResponse<bool>.Success(true);
    }
}
