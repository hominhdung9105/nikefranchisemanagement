//using MediatR;
//using Microsoft.AspNetCore.Authorization;
//using Microsoft.AspNetCore.Mvc;
//using Franchise.Application.Features.AdminFranchise.Queries.GetDashboard;

//namespace Franchise.API.Controllers
//{
//    [Route("api/admin/franchise/dashboard")]
//    [ApiController]
//    [Authorize(Roles = "Admin")]
//    public class AdminDashboardController : ControllerBase
//    {
//        private readonly IMediator _mediator;

//        public AdminDashboardController(IMediator mediator)
//        {
//            _mediator = mediator;
//        }

//        /// <summary>
//        /// Task 2.7 — Admin Dashboard thống kê
//        /// </summary>
//        [HttpGet]
//        public async Task<IActionResult> GetDashboard()
//        {
//            var result = await _mediator.Send(new GetDashboardQuery());
//            return Ok(result);
//        }
//    }
//}
