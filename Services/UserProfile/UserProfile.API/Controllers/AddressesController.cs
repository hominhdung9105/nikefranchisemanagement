using Microsoft.AspNetCore.Mvc;
using UserProfile.Application.Dtos;
using UserProfile.Application.Interfaces;

namespace UserProfile.API.Controllers
{
    [ApiController]
    [Route("api/user-profiles/{userId:guid}/addresses")]
    public sealed class AddressesController : ControllerBase
    {
        private readonly IAddressService _addressService;

        public AddressesController(IAddressService addressService)
        {
            _addressService = addressService;
        }

        [HttpGet]
        public async Task<ActionResult<IReadOnlyList<AddressDto>>> GetByUser(
            Guid userId,
            CancellationToken cancellationToken)
        {
            var result = await _addressService.GetByUserIdAsync(userId, cancellationToken);
            return Ok(result);
        }

        [HttpPost]
        public async Task<ActionResult<AddressDto>> Create(
            Guid userId,
            [FromBody] CreateAddressRequest request,
            CancellationToken cancellationToken)
        {
            request.UserId = userId;
            try
            {
                var created = await _addressService.CreateAsync(request, cancellationToken);
                return CreatedAtAction(nameof(GetByUser), new { userId }, created);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        [HttpPut("{addressId:guid}")]
        public async Task<ActionResult<AddressDto>> Update(
            Guid userId,
            Guid addressId,
            [FromBody] UpdateAddressRequest request,
            CancellationToken cancellationToken)
        {
            var updated = await _addressService.UpdateAsync(addressId, request, cancellationToken);
            return updated is null ? NotFound() : Ok(updated);
        }

        [HttpDelete("{addressId:guid}")]
        public async Task<IActionResult> Delete(
            Guid userId,
            Guid addressId,
            CancellationToken cancellationToken)
        {
            var deleted = await _addressService.DeleteAsync(addressId, cancellationToken);
            return deleted ? NoContent() : NotFound();
        }

        [HttpPatch("{addressId:guid}/set-default")]
        public async Task<IActionResult> SetDefault(
            Guid userId,
            Guid addressId,
            CancellationToken cancellationToken)
        {
            var result = await _addressService.SetDefaultAsync(userId, addressId, cancellationToken);
            return result ? NoContent() : NotFound();
        }
    }
}
