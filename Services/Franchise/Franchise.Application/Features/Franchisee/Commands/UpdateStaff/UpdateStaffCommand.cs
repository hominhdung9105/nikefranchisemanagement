//using Shared.Common;
//using Franchise.Application.Interface.Services;
//using MediatR;
//using Shared.Common.Exceptions;

//namespace Franchise.Application.Features.Franchisee.Commands.UpdateStaff;

//public class UpdateStaffCommand : IRequest<ApiResponse<string>>
//{
//    public Guid FranchiseeId { get; set; }
//    public Guid UserId { get; set; }
//    public UpdateStaffRequest Dto { get; set; }

//    public UpdateStaffCommand(Guid franchiseeId, Guid userId, UpdateStaffRequest dto)
//    {
//        FranchiseeId = franchiseeId;
//        UserId       = userId;
//        Dto          = dto;
//    }
//}

//public class UpdateStaffCommandHandler : IRequestHandler<UpdateStaffCommand, ApiResponse<string>>
//{
//    private readonly IFranchiseIntegrationService _integrationService;

//    public UpdateStaffCommandHandler(IFranchiseIntegrationService integrationService)
//        => _integrationService = integrationService;

//    public async Task<ApiResponse<string>> Handle(UpdateStaffCommand request, CancellationToken cancellationToken)
//    {
//        if (!string.IsNullOrWhiteSpace(request.Dto.Role) && request.Dto.Role != "Manager" && request.Dto.Role != "Staff")
//            throw new ApiException(ResponseError.InvalidStaffRole);

//        if (request.Dto.StoreId.HasValue)
//        {
//            var isOwner = await _integrationService.ValidateStoreOwnershipAsync(request.Dto.StoreId.Value, request.FranchiseeId);
//            if (!isOwner)
//                throw new ApiException(ResponseError.StoreNotBelongToFranchisee);

//            var isOperational = await _integrationService.IsStoreOperationalAsync(request.Dto.StoreId.Value);
//            if (!isOperational)
//                throw new ApiException(ResponseError.FranchiseeNotActive);
//        }

//        var staffAccount = new UpdateStaffAccountDto
//        {
//            Email    = request.Dto.Email,
//            Role     = request.Dto.Role,
//            StoreId  = request.Dto.StoreId
//        };

//        var updated = await _integrationService.UpdateUserAccountAsync(request.UserId, staffAccount);
//        if (!updated)
//            throw new ApiException(ResponseError.InternalError);

//        return ApiResponse<string>.Success("Staff account updated successfully");
//    }
//}
