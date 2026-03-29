using Franchise.Application.Common.Interfaces.Repositories;
using Franchise.Application.Features.ConstructionProgress.Commands.Dtos;
using Franchise.Application.Interface.Repositories;
using MediatR;
using Shared.Common;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace Franchise.Application.Features.ConstructionProgress.Queries.GetProgressByStore
{
    public class GetProgressByStoreQuery : IRequest<ApiResponse<List<ConstructionProgressResponse>>>
    {
        public Guid StoreId { get; }

        public GetProgressByStoreQuery(Guid storeId)
        {
            StoreId = storeId;
        }
    }

    public class GetProgressByStoreQueryHandler : IRequestHandler<GetProgressByStoreQuery, ApiResponse<List<ConstructionProgressResponse>>>
    {
        private readonly IUnitOfWork _unitOfWork;

        public GetProgressByStoreQueryHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<ApiResponse<List<ConstructionProgressResponse>>> Handle(GetProgressByStoreQuery request, CancellationToken cancellationToken)
        {
            var items = await _unitOfWork.ConstructionProgress.GetByStoreIdAsync(request.StoreId);

            var response = items.Select(p => new ConstructionProgressResponse
            {
                Id = p.Id,
                StoreId = p.StoreId,
                StageName = p.StageName,
                Description = p.Description,
                ImageUrl = p.ImageUrl,
                InspectorId = p.InspectorId,
                CreatedAt = p.CreatedAt
            }).ToList();

            return ApiResponse<List<ConstructionProgressResponse>>.Success(response);
        }
    }
}
