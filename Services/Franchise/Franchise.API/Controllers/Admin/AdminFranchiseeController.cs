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

        ///// <summary>
        ///// Admin lấy toàn bộ Franchisee (có phân trang)
        ///// </summary>
        //[HttpGet("all")]
        //public async Task<IActionResult> GetAllFranchisees(
        //    [FromQuery] FranchiseeStatus? status,
        //    [FromQuery] string? search,
        //    [FromQuery] int page = 1,
        //    [FromQuery] int pageSize = 20)
        //{
        //    var filter = new FranchiseeFilterDto
        //    {
        //        Status = status,
        //        Search = search,
        //        Page = page,
        //        PageSize = pageSize
        //    };
        //    var result = await _mediator.Send(new GetFranchiseesQuery(filter));
        //    return Ok(result);
        //}

        /// <summary>
        /// Xem danh sách Franchisee
        /// </summary>
        [HttpGet]
        public async Task<IActionResult> GetFranchisees(
            [FromQuery] FranchiseeStatus? status,
            [FromQuery] string? search,
            [FromQuery] int page = 1,
            [FromQuery] int pageSize = 20)
        {
            var filter = new FranchiseeFilterDto
            {
                Status = status,
                Search = search,
                Page = page,
                PageSize = pageSize
            };

            var result = await _mediator.Send(new GetFranchiseesQuery(filter));
            return Ok(result);
        }
    }
}
