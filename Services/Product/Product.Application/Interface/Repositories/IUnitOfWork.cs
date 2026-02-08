using System;
using System.Collections.Generic;
using System.Text;

namespace Product.Application.Interface.Repositories
{
    public interface IUnitOfWork : IDisposable
    {
        IProductRepository Products { get; }
        ICategoryRepository Categories { get; }
        IProductVariantRepository ProductVariants { get; }
        IProductImageRepository ProductImages { get; }
        Task<int> SaveChangesAsync();
    }
}
