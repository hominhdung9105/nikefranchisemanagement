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
    public class ProductVariantController : ControllerBase
    {
        private readonly IProductVariantService _variantService;

        public ProductVariantController(IProductVariantService variantService)
        {
            _variantService = variantService;
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _variantService.GetVariantByIdAsync(id);
            if (result == null)
            {
                return NotFound(new ResponseError("Variant not found"));
            }
            return Ok(result);
        }

        [HttpGet("sku/{sku}")]
        public async Task<IActionResult> GetBySku(string sku)
        {
            var result = await _variantService.GetVariantBySkuAsync(sku);
             if (result == null)
            {
                 return NotFound(new ResponseError("Variant with SKU not found"));
            }
            return Ok(result);
        }

        [HttpPost("{productId}")]
        public async Task<IActionResult> AddVariant(Guid productId, [FromBody] ProductVariant variant)
        {
            try
            {
                await _variantService.AddVariantAsync(productId, variant);
                return CreatedAtAction(nameof(GetById), new { id = variant.Id }, variant);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new ResponseError(ex.Message));
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateVariant(Guid id, [FromBody] ProductVariant variant)
        {
            if (id != variant.Id)
            {
                 return BadRequest(new ResponseError("ID mismatch"));
            }
            try
            {
                await _variantService.UpdateVariantAsync(variant);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new ResponseError(ex.Message));
            }
        }

        [HttpPatch("{id}/stock")]
        public async Task<IActionResult> UpdateStock(Guid id, [FromQuery] int quantityChange)
        {
            try
            {
                await _variantService.UpdateVariantStockAsync(id, quantityChange);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new ResponseError(ex.Message));
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _variantService.RemoveVariantAsync(id);
            return NoContent();
        }
    }
}
