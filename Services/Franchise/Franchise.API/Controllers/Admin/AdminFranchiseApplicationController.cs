using Franchise.Application.Features.Common.Dtos;
using Franchise.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Shared.Common.Extensions;
using Franchise.Application.Features.AdminFranchise.Queries.GetApplications;
using Franchise.Application.Features.AdminFranchise.Queries.GetApplicationById;
using Franchise.Application.Features.AdminFranchise.Commands.ApproveApplication;
using Franchise.Application.Features.AdminFranchise.Commands.RejectApplication;

namespace Franchise.API.Controllers
{
    [Route("api/admin/franchise/applications")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminFranchiseApplicationController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AdminFranchiseApplicationController(IMediator mediator) => _mediator = mediator;

        /// <summary>Lấy danh sách tất cả trạng thái hồ sơ (ApplicationStatus)</summary>
        [HttpGet("statuses")]
        [AllowAnonymous]
        public IActionResult GetStatuses()
        {
            var statuses = Enum.GetValues<ApplicationStatus>()
                .Select(s => new { value = (int)s, name = s.ToString() });
            return Ok(statuses);
        }

        /// <summary>Lấy danh sách hồ sơ đăng ký</summary>
        [HttpGet]
        public async Task<IActionResult> GetApplications(
            [FromQuery] ApplicationStatus? status,
            [FromQuery] string? region,
            [FromQuery] string? search,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var filter = new ApplicationFilterDto { Status = status, Region = region, Search = search, Page = page, PageSize = pageSize };
            return Ok(await _mediator.Send(new GetApplicationsQuery(filter)));
        }

        /// <summary>Xem chi tiết hồ sơ</summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetApplicationById(Guid id)
            => Ok(await _mediator.Send(new GetApplicationByIdQuery(id)));

        /// <summary>Duyệt hồ sơ (Approve)</summary>
        [HttpPatch("{id}/approve")]
        public async Task<IActionResult> ApproveApplication(Guid id)
            => Ok(await _mediator.Send(new ApproveApplicationCommand(id, User.GetUserId())));

        /// <summary>Từ chối hồ sơ (Reject)</summary>
        [HttpPatch("{id}/reject")]
        public async Task<IActionResult> RejectApplication(Guid id, [FromBody] RejectApplicationRequest request)
            => Ok(await _mediator.Send(new RejectApplicationCommand(id, User.GetUserId(), request)));
    }
}
