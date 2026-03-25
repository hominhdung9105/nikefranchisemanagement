//using Shared.Common.Extensions;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using MediatR;
//using Franchise.Application.Features.Franchisee.Queries.GetFranchiseeDashboardStats;

//namespace Franchise.API.Controllers
//{
//    [Route("api/franchisee/franchise/dashboard")]
//    [ApiController]
//    [Authorize(Roles = "Franchisee")]
//    public class FranchiseeDashboardController : ControllerBase
//    {
//        private readonly IMediator _mediator;

//        public FranchiseeDashboardController(IMediator mediator)
//        {
//            _mediator = mediator;
//        }

//        /// <summary>
//        /// Task 3.3 — Franchisee Dashboard thống kê
//        /// </summary>
//        [HttpGet]
//        public async Task<IActionResult> GetDashboard()
//        {
//            return Ok(await _mediator.Send(new GetFranchiseeDashboardStatsQuery(User.GetFranchiseeId())));
//        }
//    }
//}
