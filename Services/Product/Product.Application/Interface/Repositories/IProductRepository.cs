using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Tasks;
using Product.Application.Dtos.Products.Requests;

namespace Product.Application.Interface.Repositories
{
    public interface IProductRepository : IGenericRepository<Domain.Entities.Product>
    {
        Task<IEnumerable<Domain.Entities.Product>> GetAllWithDetailsAsync();
        Task<(IReadOnlyList<Domain.Entities.Product> Items, int TotalCount)> GetPagedActiveWithDetailsAsync(int page, int pageSize);
        Task<Domain.Entities.Product?> GetProductWithDetailsAsync(Guid id);
        Task<IEnumerable<Domain.Entities.Product>> GetProductsByCategoryAsync(Guid categoryId);
        Task<IEnumerable<Domain.Entities.Product>> SearchProductsAsync(string searchTerm);
        Task<Domain.Entities.Product?> GetByCodeAsync(string code);
        Task<bool> IsProductCodeUniqueAsync(string code);
        Task<(IEnumerable<Domain.Entities.Product> Items, int TotalCount)> SearchAdvancedAsync(ProductSearchRequest request);
    }
}
