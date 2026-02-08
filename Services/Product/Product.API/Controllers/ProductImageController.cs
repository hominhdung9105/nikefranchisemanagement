using Microsoft.AspNetCore.Mvc;
using Product.Application.Exceptions.ResponseError;
using Product.Application.Interface.Services;
using Product.Domain.Entities;
using System;
using System.Threading.Tasks;

namespace Product.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductImageController : ControllerBase
    {
        private readonly IProductImageService _imageService;

        public ProductImageController(IProductImageService imageService)
        {
            _imageService = imageService;
        }

        [HttpPost("{productId}")]
        public async Task<IActionResult> AddImage(Guid productId, [FromBody] ProductImage image)
        {
            await _imageService.AddImageAsync(productId, image);
            return Ok(image);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> RemoveImage(Guid id)
        {
            await _imageService.RemoveImageAsync(id);
            return NoContent();
        }

        [HttpPut("{id}/primary")]
        public async Task<IActionResult> SetPrimary(Guid id)
        {
            await _imageService.SetPrimaryImageAsync(id);
            return NoContent();
        }
    }
}
