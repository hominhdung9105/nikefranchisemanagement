using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Interface.Repositories
{
    public interface IProductRepository : IGenericRepository<Domain.Entities.Product>
    {
        Task<IEnumerable<Domain.Entities.Product>> GetAllWithDetailsAsync();
        Task<Domain.Entities.Product?> GetProductWithDetailsAsync(Guid id);
        Task<IEnumerable<Domain.Entities.Product>> GetProductsByCategoryAsync(Guid categoryId);
        Task<IEnumerable<Domain.Entities.Product>> SearchProductsAsync(string searchTerm);
        Task<Domain.Entities.Product?> GetByCodeAsync(string code);
        Task<bool> IsProductCodeUniqueAsync(string code);
    }
}
