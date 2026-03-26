using Franchise.Application.Features.Common.Dtos;
using Franchise.Domain.Enums;
using MediatR;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Franchise.Application.Features.AdminFranchise.Queries.GetFranchisees;

namespace Franchise.API.Controllers
{
    [Route("api/admin/franchisees")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class AdminFranchiseeController : ControllerBase
    {
        private readonly IMediator _mediator;

        public AdminFranchiseeController(IMediator mediator)
        {
            _mediator = mediator;
        }

        /// <summary>
        /// Xem danh sách Franchisee
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetFranchisees([FromQuery] FranchiseeFilterDto filter)
            => Ok(await _mediator.Send(new GetFranchiseesQuery(filter)));
    }
}
