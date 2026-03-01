using Product.Application.Dtos.Products.Requests;
using Product.Application.Dtos.Products.Responses;
using Product.Application.Dtos.Categories.Responses;
using Shared.Common.Dtos;

namespace Product.Application.Interface.Services
{
    public interface IProductService
    {
        Task<ProductResponse> CreateProductAsync(CreateProductRequest createProductRequest);
        Task UpdateProductAsync(UpdateProductRequest updateProductRequest);
        Task DeleteProductAsync(Guid id);
        Task<ProductResponse?> GetProductByIdAsync(Guid id);
        Task<PagedResult<ProductListItemResponse>> GetAllProductsAsync(int page = 1, int pageSize = 20);
        Task<IEnumerable<ProductResponse>> SearchProductsAsync(string searchTerm);
        Task<IEnumerable<ProductResponse>> GetProductsByCategoryAsync(Guid categoryId);

        // Advanced search with filters and pagination
        Task<PagedResult<ProductResponse>> SearchProductsAdvancedAsync(ProductSearchRequest request);

        // Update product status only
        Task UpdateProductStatusAsync(Guid id, UpdateProductStatusRequest request);
    }
}
