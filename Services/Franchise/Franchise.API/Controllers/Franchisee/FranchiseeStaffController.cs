using Shared.Common.Extensions;
using Franchise.Application.Features.Common.Dtos;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using MediatR;
using Franchise.Application.Features.Franchisee.Commands.CreateStaff;
using Franchise.Application.Features.Franchisee.Queries.GetFranchiseeStaff;
using Franchise.Application.Features.Franchisee.Commands.ToggleStaffStatus;

namespace Franchise.API.Controllers
{
    [Route("api/franchisee/staff")]
    [ApiController]
    [Authorize(Roles = "Franchisee")]
    public class FranchiseeStaffController : ControllerBase
    {
        private readonly IMediator _mediator;

        public FranchiseeStaffController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Task 3.5 — Franchisee tạo tài khoản Manager / Staff
        /// </summary>
        [HttpPost]
        public async Task<IActionResult> CreateStaff([FromBody] CreateStaffRequest request)
        {
            var franchiseeId = User.GetUserId();

            var result = await _mediator.Send(new CreateStaffCommand(franchiseeId, request));
            if (!result.Succeeded)
            {
                if (result.Message.Contains("storeId") || result.Message.Contains("belongs")) return Forbid();
                if (result.Message.Contains("Operational") || result.Message.Contains("role")) return BadRequest(result);
                if (result.Message.Contains("exists") || result.Message.Contains("email")) return Conflict(result);

                return BadRequest(result);
            }

            return CreatedAtAction(null, result);
        }

        /// <summary>
        /// Task 3.5 — Franchisee sửa tài khoản Manager / Staff
        /// </summary>
        [HttpPut("{userId:guid}")]
        public async Task<IActionResult> UpdateStaff(Guid userId, [FromBody] Franchise.Application.Features.Franchisee.Commands.UpdateStaff.UpdateStaffRequest request)
        {
            var franchiseeId = User.GetUserId();

            var result = await _mediator.Send(new Franchise.Application.Features.Franchisee.Commands.UpdateStaff.UpdateStaffCommand(franchiseeId, userId, request));
            if (!result.Succeeded)
            {
                if (result.Message.Contains("storeId") || result.Message.Contains("belongs") || result.Message.Contains("not found")) return Forbid();
                if (result.Message.Contains("Operational") || result.Message.Contains("role")) return BadRequest(result);

                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Task 3.6 — Franchisee xem danh sách nhân sự
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetStaff(
            [FromQuery] Guid? storeId,
            [FromQuery] string? role,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var franchiseeId = User.GetUserId();

            var filter = new StaffFilterDto
            {
                StoreId = storeId,
                Role = role,
                Page = page,
                PageSize = pageSize
            };

            var result = await _mediator.Send(new GetFranchiseeStaffQuery(franchiseeId, filter));
            if (!result.Succeeded)
            {
                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Task 3.6 — Franchisee vô hiệu hóa nhân sự
        /// </summary>
        [HttpPatch("{userId}/toggle-status")]
        public async Task<IActionResult> ToggleStaffStatus(Guid userId)
        {
            var franchiseeId = User.GetUserId();

            var result = await _mediator.Send(new ToggleStaffStatusCommand(userId, franchiseeId));
            if (!result.Succeeded)
            {
                if (result.Message.Contains("belongs") || result.Message.Contains("staff")) return Forbid();
                if (result.Message.Contains("yourself")) return BadRequest(result);

                return BadRequest(result);
            }

            return Ok(result);
        }
    }
}
