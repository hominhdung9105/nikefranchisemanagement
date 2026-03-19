using Franchise.Application.Features.Common.Dtos;
using MediatR;
using Microsoft.AspNetCore.Mvc;
using Franchise.Application.Features.Public.Commands.CreateApplication;

namespace Franchise.API.Controllers
{
    [Route("api/franchise/applications")]
    [ApiController]
    public class FranchiseApplicationsController : ControllerBase
    {
        private readonly IMediator _mediator;

        public FranchiseApplicationsController(IMediator mediator)
        {
            _mediator = mediator;
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateFranchiseApplicationRequest request)
        {
            if (!ModelState.IsValid)
            {
                return ValidationProblem(ModelState);
            }

            var result = await _mediator.Send(new CreateFranchiseApplicationCommand(request));
            if (!result.Succeeded)
            {
                if (result.Message.Contains("Email already exists", StringComparison.OrdinalIgnoreCase))
                {
                    return Conflict(result);
                }

                return BadRequest(result);
            }

            return StatusCode(StatusCodes.Status201Created, result);
        }
    }
}
