using Shared.Common.Extensions;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using MediatR;
using Franchise.Application.Features.Consultant.Queries.GetApplicationPool;
using Franchise.Application.Features.Consultant.Queries.GetMyApplications;
using Franchise.Application.Features.Consultant.Commands.AssignApplication;
using Franchise.Application.Features.Consultant.Commands.CreateConsultationLog;
using Franchise.Application.Features.Consultant.Commands.CreateSiteInspection;
using Franchise.Application.Features.Consultant.Commands.CreatePackageSelection;
using Franchise.Application.Features.Consultant.Queries.GetConsultantApplicationDetails;

namespace Franchise.API.Controllers
{
    [Authorize(Roles = "Consultant")]
    [Route("api/consultant/applications")]
    [ApiController]
    public class ConsultantApplicationsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public ConsultantApplicationsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Task 1.5 — Consultant xem pool hồ sơ chờ
        /// </summary>
        [HttpGet("pool")]
        public async Task<IActionResult> GetPool(
            [FromQuery] string? region,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var filter = new ApplicationPoolFilterDto
            {
                Region = region,
                Page = page,
                PageSize = pageSize
            };

            if (!TryValidateModel(filter))
            {
                return ValidationProblem(ModelState);
            }

            var result = await _mediator.Send(new GetApplicationPoolQuery(filter));
            return Ok(result);
        }

        /// <summary>
        /// Task 1.10 — Consultant xem danh sách hồ sơ của mình
        /// </summary>
        [HttpGet("mine")]
        public async Task<IActionResult> GetMyApplications(
            [FromQuery] ApplicationStatus? status,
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
                Status = status,
                Page = page,
                PageSize = pageSize
            };

            var result = await _mediator.Send(new GetMyApplicationsQuery(consultantId, filter));
            return Ok(result);
        }

        /// <summary>
        /// Task 1.6 — Consultant nhận hồ sơ từ pool
        /// </summary>
        [HttpPatch("{id}/assign")]
        public async Task<IActionResult> AssignApplication(Guid id)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;

            if (!Guid.TryParse(userIdClaim, out var consultantId))
            {
                consultantId = User.GetUserId();
            }

            var result = await _mediator.Send(new AssignApplicationCommand(id, consultantId));
            if (!result.Succeeded)
            {
                if (result.Message.Contains("not found", StringComparison.OrdinalIgnoreCase))
                {
                    return NotFound(result);
                }

                return Conflict(result);
            }

            return Ok(result);
        }

        /// <summary>
        /// Task 1.7 — Consultant ghi log tư vấn & đặt lịch hẹn
        /// </summary>
        [HttpPost("{id}/consultation-logs")]
        public async Task<IActionResult> CreateConsultationLog(Guid id, [FromBody] CreateConsultationLogRequest request)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdClaim, out var consultantId))
            {
                consultantId = User.GetUserId();
            }

            var result = await _mediator.Send(new CreateConsultationLogCommand(id, consultantId, request));
            if (!result.Succeeded)
            {
                if (result.Message.Contains("not found", StringComparison.OrdinalIgnoreCase)) return NotFound(result);
                if (result.Message.Contains("does not belong", StringComparison.OrdinalIgnoreCase)) return Forbid();
                if (result.Message.Contains("future", StringComparison.OrdinalIgnoreCase)) return BadRequest(result);
                if (result.Message.Contains("Assigned status", StringComparison.OrdinalIgnoreCase)) return Conflict(result);
                if (result.Message.Contains("required", StringComparison.OrdinalIgnoreCase)) return BadRequest(result);

                return BadRequest(result);
            }

            return CreatedAtAction(nameof(CreateConsultationLog), new { id }, result);
        }

        /// <summary>
        /// Task 1.8 — Consultant nộp kết quả khảo sát địa điểm
        /// </summary>
        [HttpPost("{id}/site-inspection")]
        public async Task<IActionResult> CreateSiteInspection(Guid id, [FromBody] CreateSiteInspectionRequest request)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdClaim, out var consultantId))
            {
                consultantId = User.GetUserId();
            }

            var result = await _mediator.Send(new CreateSiteInspectionCommand(id, consultantId, request));
            if (!result.Succeeded)
            {
                if (result.Message.Contains("not found", StringComparison.OrdinalIgnoreCase)) return NotFound(result);
                if (result.Message.Contains("does not belong", StringComparison.OrdinalIgnoreCase)) return Forbid();
                if (result.Message.Contains("AppointmentScheduled", StringComparison.OrdinalIgnoreCase) ||
                    result.Message.Contains("already exists", StringComparison.OrdinalIgnoreCase))
                {
                    return Conflict(result);
                }

                return BadRequest(result);
            }

            return CreatedAtAction(nameof(CreateSiteInspection), new { id }, result);
        }

        /// <summary>
        /// Task 1.9 — Consultant chọn gói Franchise
        /// </summary>
        [HttpPost("{id}/package-selection")]
        public async Task<IActionResult> CreatePackageSelection(Guid id, [FromBody] CreatePackageSelectionRequest request)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdClaim, out var consultantId))
            {
                consultantId = User.GetUserId();
            }

            var result = await _mediator.Send(new CreatePackageSelectionCommand(id, consultantId, request));
            if (!result.Succeeded)
            {
                if (result.Message.Contains("not found", StringComparison.OrdinalIgnoreCase)) return NotFound(result);
                if (result.Message.Contains("does not belong", StringComparison.OrdinalIgnoreCase)) return Forbid();
                if (result.Message.Contains("SurveyApproved", StringComparison.OrdinalIgnoreCase) ||
                    result.Message.Contains("already exists", StringComparison.OrdinalIgnoreCase))
                {
                    return Conflict(result);
                }

                return BadRequest(result);
            }

            return CreatedAtAction(nameof(CreatePackageSelection), new { id }, result);
        }

        /// <summary>
        /// Trang 6 — Consultant xem chi tiết hồ sơ của mình phụ trách
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetApplicationDetails(Guid id)
        {
            var userIdClaim = User.FindFirst(ClaimTypes.NameIdentifier)?.Value;
            if (!Guid.TryParse(userIdClaim, out var consultantId))
            {
                consultantId = User.GetUserId();
            }

            var result = await _mediator.Send(new GetConsultantApplicationDetailsQuery(id, consultantId));
            if (!result.Succeeded)
            {
                if (result.Message.Contains("not found", StringComparison.OrdinalIgnoreCase)) return NotFound(result);
                if (result.Message.Contains("does not belong", StringComparison.OrdinalIgnoreCase)) return Forbid();

                return BadRequest(result);
            }

            return Ok(result);
        }
    }
}
