using Shared.Common.Extensions;
using Franchise.Application.Features.Common.Dtos;
using Franchise.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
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
            var filter = new ApplicationFilterDto
            {
                Status = status,
                Page = page,
                PageSize = pageSize
            };

            var result = await _mediator.Send(new GetMyApplicationsQuery(User.GetUserId(), filter));
            return Ok(result);
        }

        /// <summary>
        /// Task 1.6 — Consultant nhận hồ sơ từ pool
        /// </summary>
        [HttpPatch("{id}/assign")]
        public async Task<IActionResult> AssignApplication(Guid id)
        {
            return Ok(await _mediator.Send(new AssignApplicationCommand(id, User.GetUserId())));
        }

        /// <summary>
        /// Task 1.7 — Consultant ghi log tư vấn & đặt lịch hẹn
        /// </summary>
        [HttpPost("{id}/consultation-logs")]
        public async Task<IActionResult> CreateConsultationLog(Guid id, [FromBody] CreateConsultationLogRequest request)
        {
            var result = await _mediator.Send(new CreateConsultationLogCommand(id, User.GetUserId(), request));
            return CreatedAtAction(nameof(CreateConsultationLog), new { id }, result);
        }

        /// <summary>
        /// Task 1.8 — Consultant nộp kết quả khảo sát địa điểm
        /// </summary>
        [HttpPost("{id}/site-inspection")]
        public async Task<IActionResult> CreateSiteInspection(Guid id, [FromBody] CreateSiteInspectionRequest request)
        {
            var result = await _mediator.Send(new CreateSiteInspectionCommand(id, User.GetUserId(), request));
            return CreatedAtAction(nameof(CreateSiteInspection), new { id }, result);
        }

        /// <summary>
        /// Task 1.9 — Consultant chọn gói Franchise
        /// </summary>
        [HttpPost("{id}/package-selection")]
        public async Task<IActionResult> CreatePackageSelection(Guid id, [FromBody] CreatePackageSelectionRequest request)
        {
            var result = await _mediator.Send(new CreatePackageSelectionCommand(id, User.GetUserId(), request));
            return CreatedAtAction(nameof(CreatePackageSelection), new { id }, result);
        }

        /// <summary>
        /// Trang 6 — Consultant xem chi tiết hồ sơ của mình phụ trách
        /// </summary>
        [HttpGet("{id}")]
        public async Task<IActionResult> GetApplicationDetails(Guid id)
        {
            return Ok(await _mediator.Send(new GetConsultantApplicationDetailsQuery(id, User.GetUserId())));
        }
    }
}
