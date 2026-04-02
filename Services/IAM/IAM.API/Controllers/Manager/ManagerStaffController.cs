using IAM.Application.Features.User.Queries.GetStaffByStores;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Common.Dtos;
using Shared.Common.Exceptions;
using Shared.Common.Extensions;

namespace IAM.API.Controllers.Manager;

[Route("api/manager/staff")]
[ApiController]
[Authorize(Roles = "Manager")]
public class ManagerStaffController(IMediator mediator) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> GetStoreStaff(
        [FromQuery] string? role = null,
        [FromQuery] PaginationRequest? request = null)
    {
        var storeId = User.GetStoreId();
        if (storeId == Guid.Empty)
            throw new ApiException(ResponseError.StoreIdRequired);

        return Ok(await mediator.Send(new GetStaffByStoresQuery(new List<Guid> { storeId }, role, request)));
    }
}
