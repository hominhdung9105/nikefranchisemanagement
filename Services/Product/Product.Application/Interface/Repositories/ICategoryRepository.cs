using Product.Domain.Entities;
using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Interface.Repositories
{
    public interface ICategoryRepository : IGenericRepository<Category>
    {
        Task<IEnumerable<Category>> GetRootCategoriesAsync();
        Task<Category?> GetCategoryWithSubCategoriesAsync(Guid id);
    }
}
