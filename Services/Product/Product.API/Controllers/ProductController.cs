using Microsoft.AspNetCore.Mvc;
using Product.Application.Dtos.Products.Requests;
using Product.Application.Exceptions.ResponseError;
using Product.Application.Interface.Services;
using System;
using System.Threading.Tasks;

namespace Product.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ProductController : ControllerBase
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll([FromQuery] int page = 1, [FromQuery] int pageSize = 20)
        {
            var result = await _productService.GetAllProductsAsync(page, pageSize);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(Guid id)
        {
            var result = await _productService.GetProductByIdAsync(id);
            if (result == null)
            {
                return NotFound(new ResponseError("Product not found"));
            }
            return Ok(result);
        }

        [HttpGet("category/{categoryId}")]
        public async Task<IActionResult> GetByCategory(Guid categoryId)
        {
            var result = await _productService.GetProductsByCategoryAsync(categoryId);
            return Ok(result);
        }

        /// <summary>
        /// Simple search by term (legacy endpoint, use /search/advanced for better results)
        /// </summary>
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string term)
        {
            var result = await _productService.SearchProductsAsync(term);
            return Ok(result);
        }

        /// <summary>
        /// Advanced search with multiple filters and pagination
        /// </summary>
        /// <param name="request">Search parameters including filters and pagination</param>
        /// <returns>Paginated list of products matching the criteria</returns>
        [HttpGet("search/advanced")]
        public async Task<IActionResult> SearchAdvanced([FromQuery] ProductSearchRequest request)
        {
            var result = await _productService.SearchProductsAdvancedAsync(request);
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] CreateProductRequest request)
        {
            try
            {
                var result = await _productService.CreateProductAsync(request);
                return CreatedAtAction(nameof(GetById), new { id = result.Id }, result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new ResponseError(ex.Message));
            }
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(Guid id, [FromBody] UpdateProductRequest request)
        {
            if (id != request.Id)
            {
                return BadRequest(new ResponseError("ID mismatch"));
            }
            await _productService.UpdateProductAsync(request);
            return NoContent();
        }

        /// <summary>
        /// Update product status only (Active/Discontinued)
        /// </summary>
        [HttpPatch("{id}/status")]
        public async Task<IActionResult> UpdateStatus(Guid id, [FromBody] UpdateProductStatusRequest request)
        {
            try
            {
                await _productService.UpdateProductStatusAsync(id, request);
                return NoContent();
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new ResponseError(ex.Message));
            }
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(Guid id)
        {
            await _productService.DeleteProductAsync(id);
            return NoContent();
        }
    }
}
