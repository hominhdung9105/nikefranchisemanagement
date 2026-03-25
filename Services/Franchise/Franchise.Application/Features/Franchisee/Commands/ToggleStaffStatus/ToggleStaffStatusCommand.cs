//using Shared.Common;
//using Franchise.Application.Features.Common.Dtos;
//using Franchise.Application.Interface.Services;
//using MediatR;
//using Shared.Common.Exceptions;

//namespace Franchise.Application.Features.Franchisee.Commands.ToggleStaffStatus;

//public class ToggleStaffStatusCommand : IRequest<ApiResponse<ToggleStaffStatusResponse>>
//{
//    public Guid UserId { get; set; }
//    public Guid FranchiseeId { get; set; }
//    public Guid CurrentUserId { get; set; }

//    public ToggleStaffStatusCommand(Guid userId, Guid franchiseeId, Guid currentUserId)
//    {
//        UserId = userId;
//        FranchiseeId = franchiseeId;
//        CurrentUserId = currentUserId;
//    }
//}

//public class ToggleStaffStatusCommandHandler : IRequestHandler<ToggleStaffStatusCommand, ApiResponse<ToggleStaffStatusResponse>>
//{
//    private readonly IFranchiseIntegrationService _integrationService;

//    public ToggleStaffStatusCommandHandler(IFranchiseIntegrationService integrationService)
//        => _integrationService = integrationService;

//    public async Task<ApiResponse<ToggleStaffStatusResponse>> Handle(ToggleStaffStatusCommand request, CancellationToken cancellationToken)
//    {
//        var stores   = await _integrationService.GetStoresByFranchiseeAsync(request.FranchiseeId);
//        var storeIds = stores.Select(s => s.Id).ToList();

//        if (!storeIds.Any())
//            throw new ApiException(ResponseError.NoStoresFound);

//        var staffList = await _integrationService.GetStaffByStoresAsync(storeIds, null);
//        var staff     = staffList.FirstOrDefault(s => s.UserId == request.UserId);

//        if (staff == null)
//            throw new ApiException(ResponseError.UserNotFranchiseeStaff);

//        if (request.UserId == request.CurrentUserId)
//            throw new ApiException(ResponseError.CannotDeactivateYourself);

//        var activate = staff.Status.Equals("Inactive", StringComparison.OrdinalIgnoreCase);
//        var success  = await _integrationService.ToggleUserStatusAsync(request.UserId, activate);

//        if (!success)
//            throw new ApiException(ResponseError.StaffToggleFailed);

//        return ApiResponse<ToggleStaffStatusResponse>.Success(new ToggleStaffStatusResponse
//        {
//            UserId    = request.UserId,
//            NewStatus = activate ? "Active" : "Inactive"
//        });
//    }
//}
