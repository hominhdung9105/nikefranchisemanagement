using Franchise.Application.Common.Interfaces.Repositories;
using Franchise.Application.Interface.Repositories;
using MediatR;
using Shared.Common;
using Shared.Common.Exceptions;
using System.Threading;
using System.Threading.Tasks;

namespace Franchise.Application.Features.ConstructionProgress.Commands.DeleteConstructionProgress;

public class DeleteConstructionProgressCommandHandler : IRequestHandler<DeleteConstructionProgressCommand, ApiResponse<bool>>
{
    private readonly IUnitOfWork _unitOfWork;

    public DeleteConstructionProgressCommandHandler(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    public async Task<ApiResponse<bool>> Handle(DeleteConstructionProgressCommand request, CancellationToken cancellationToken)
    {
        var progress = await _unitOfWork.ConstructionProgress.GetByIdAsync(request.Id);
        
        if (progress == null)
            throw new ApiException(ResponseError.ConstructionProgressNotFound);

        if (progress.InspectorId != request.InspectorId)
            throw new ApiException(ResponseError.Unauthorized);

        await _unitOfWork.ConstructionProgress.DeleteAsync(progress);
        await _unitOfWork.SaveChangesAsync(cancellationToken);

        return ApiResponse<bool>.Success(true);
    }
}
