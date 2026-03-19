using Shared.Common.Extensions;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using MediatR;
using Franchise.Application.Features.Consultant.Queries.GetConsultantDashboardStats;

namespace Franchise.API.Controllers
{
    [Authorize(Roles = "Consultant")]
    [Route("api/consultant/dashboard")]
    [ApiController]
    public class ConsultantDashboardController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ConsultantDashboardController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Trang 4 — Consultant Dashboard: Xem thống kê tiến độ công việc
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetDashboardStats(
            [FromQuery] string? region,
            [FromQuery] ApplicationStatus? status,
            [FromQuery] string? search,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdClaim, out var consultantId))
            {
                consultantId = User.GetUserId();
            }

            var filter = new ApplicationFilterDto
            {
                Region = region,
                Status = status,
                Search = search,
                Page = page,
                PageSize = pageSize
            };

            var result = await _mediator.Send(new GetConsultantDashboardStatsQuery(consultantId, filter));
            return Ok(result);
        }
    }
}
