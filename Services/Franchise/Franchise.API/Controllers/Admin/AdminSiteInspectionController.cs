using Franchise.Application.Features.Common.Dtos;
using Franchise.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Common.Extensions;
using Franchise.Application.Features.AdminFranchise.Queries.GetSiteInspections;
using Franchise.Application.Features.AdminFranchise.Queries.GetSiteInspectionById;
using Franchise.Application.Features.AdminFranchise.Commands.ApproveSiteInspection;
using Franchise.Application.Features.AdminFranchise.Commands.RejectSiteInspection;

namespace Franchise.API.Controllers
{
    [Route("api/admin/site-inspections")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminSiteInspectionController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AdminSiteInspectionController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Danh sách kết quả khảo sát địa điểm
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetSiteInspections(
            [FromQuery] InspectionStatus? status,
            [FromQuery] string? region,
            [FromQuery] string? search,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var filter = new SiteInspectionFilterDto
            {
                Status = status, 
                Region = region,
                Search = search,
                Page = page,
                PageSize = pageSize
            };

            var result = await _mediator.Send(new GetSiteInspectionsQuery(filter));
            return Ok(result);
        }

        /// <summary>
        /// Lấy danh sách các trạng thái InspectionStatus
        /// </summary>
        [HttpGet("statuses")]
        public IActionResult GetInspectionStatuses()
        {
            var statuses = Enum.GetValues(typeof(InspectionStatus))
                               .Cast<InspectionStatus>()
                               .Select(s => new {
                                   Value = (int)s,
                                   Name = s.ToString()
                               })
                               .ToList();
            return Ok(statuses);
        }

        /// <summary>
        /// Chi tiết kết quả khảo sát địa điểm
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetSiteInspectionById(Guid id)
        {
            var result = await _mediator.Send(new GetSiteInspectionByIdQuery(id));
            if (!result.Succeeded)
            {
                if (result.Message.Contains("not found", StringComparison.OrdinalIgnoreCase))
                    return NotFound(result);

                return BadRequest(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Admin duyệt địa điểm khảo sát
        /// </summary>
        [HttpPatch("{id}/approve")]
        public async Task<IActionResult> ApproveSiteInspection(Guid id, [FromBody] ApproveSiteInspectionRequest request)
        {
            var adminId = User.GetUserId();

            var result = await _mediator.Send(new ApproveSiteInspectionCommand(id, adminId, request));
            if (!result.Succeeded)
            {
                if (result.Message.Contains("not found"))
                    return NotFound(result);
                return Conflict(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Admin từ chối địa điểm khảo sát
        /// </summary>
        [HttpPatch("{id}/reject")]
        public async Task<IActionResult> RejectSiteInspection(Guid id, [FromBody] RejectSiteInspectionRequest request)
        {
            var adminId = User.GetUserId();

            var result = await _mediator.Send(new RejectSiteInspectionCommand(id, adminId, request));
            if (!result.Succeeded)
            {
                if (result.Message.Contains("not found"))
                    return NotFound(result);
                if (result.Message.Contains("required"))
                    return BadRequest(result);
                return Conflict(result);
            }

            return Ok(result);
        }
    }
}
