using Franchise.Application.Common.Interfaces.Repositories;
using Franchise.Application.Features.ConstructionProgress.Commands.CreateConstructionProgress;
using Franchise.Application.Features.ConstructionProgress.Commands.DeleteConstructionProgress;
using Franchise.Application.Features.ConstructionProgress.Commands.UpdateConstructionProgress;
using Franchise.Application.Features.ConstructionProgress.Commands.Dtos;
using Franchise.Application.Features.ConstructionProgress.Queries.GetProgressByStore;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Common;
using Shared.Common.Exceptions;
using Shared.Common.Extensions;
using System;
using System.Threading.Tasks;

namespace Franchise.API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ConstructionProgressController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ConstructionProgressController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        [Authorize(Roles = "Inspector")]
        public async Task<IActionResult> Create([FromBody] CreateConstructionProgressRequest request)
        {
            // InspectorId should be extracted from current user token
            var inspectorId = User.GetUserId(); // assuming extension exists to extract UserId from claims
            if (inspectorId == Guid.Empty)
                return BadRequest(ApiResponse<object>.Fail(ResponseError.Unauthorized));

            var command = new CreateConstructionProgressCommand(inspectorId, request);
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpPut("{id:guid}")]
        [Authorize(Roles = "Inspector")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateConstructionProgressRequest request)
        {
            var inspectorId = User.GetUserId();
            if (inspectorId == Guid.Empty)
                return BadRequest(ApiResponse<object>.Fail(ResponseError.Unauthorized));

            var command = new UpdateConstructionProgressCommand(id, inspectorId, request);
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpDelete("{id:guid}")]
        [Authorize(Roles = "Inspector")]
        public async Task<IActionResult> Delete(Guid id)
        {
            var inspectorId = User.GetUserId();
            if (inspectorId == Guid.Empty)
                return BadRequest(ApiResponse<object>.Fail(ResponseError.Unauthorized));

            var command = new DeleteConstructionProgressCommand(id, inspectorId);
            var result = await _mediator.Send(command);
            return Ok(result);
        }

        [HttpGet("by-store/{storeId:guid}")]
        [Authorize(Roles = "Inspector,Admin,Franchisee")]
        public async Task<IActionResult> GetByStore(Guid storeId)
        {
            var query = new GetProgressByStoreQuery(storeId);
            var result = await _mediator.Send(query);
            return Ok(result);
        }
    }
}
