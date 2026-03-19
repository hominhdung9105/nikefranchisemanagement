using Franchise.Application.Common;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Application.Interface.Services;
using MediatR;
using Shared.Common.Dtos;

namespace Franchise.Application.Features.Franchisee.Commands.ToggleStaffStatus;

public class ToggleStaffStatusCommand : IRequest<ApiResponse<ToggleStaffStatusResponse>>
{
    public Guid UserId { get; set; }
    public Guid FranchiseeId { get; set; }

    public ToggleStaffStatusCommand(Guid userId, Guid franchiseeId)
    {
        UserId = userId;
        FranchiseeId = franchiseeId;
    }
}

public class ToggleStaffStatusCommandHandler : IRequestHandler<ToggleStaffStatusCommand, ApiResponse<ToggleStaffStatusResponse>>
{
    private readonly IFranchiseIntegrationService _integrationService;

    public ToggleStaffStatusCommandHandler(IFranchiseIntegrationService integrationService)
    {
        _integrationService = integrationService;
    }

    public async Task<ApiResponse<ToggleStaffStatusResponse>> Handle(ToggleStaffStatusCommand request, CancellationToken cancellationToken)
    {
        var stores = await _integrationService.GetStoresByFranchiseeAsync(request.FranchiseeId);
        var storeIds = stores.Select(s => s.Id).ToList();

        if (!storeIds.Any())
            return ApiResponse<ToggleStaffStatusResponse>.Fail("No stores found for franchisee");

        var staffList = await _integrationService.GetStaffByStoresAsync(storeIds, null);
        var staff = staffList.FirstOrDefault(s => s.UserId == request.UserId);

        if (staff == null)
            return ApiResponse<ToggleStaffStatusResponse>.Fail("User does not belong to franchisee's staff");

        if (request.UserId == request.FranchiseeId)
            return ApiResponse<ToggleStaffStatusResponse>.Fail("Cannot deactivate yourself");

        var activate = staff.Status.Equals("Inactive", StringComparison.OrdinalIgnoreCase);
        var success = await _integrationService.ToggleUserStatusAsync(request.UserId, activate);

        if (!success)
            return ApiResponse<ToggleStaffStatusResponse>.Fail("Failed to toggle user status");

        var response = new ToggleStaffStatusResponse
        {
            UserId = request.UserId,
            NewStatus = activate ? "Active" : "Inactive"
        };

        return ApiResponse<ToggleStaffStatusResponse>.Success(response);
    }
}
