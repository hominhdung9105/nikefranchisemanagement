using Product.Application.Interface.Repositories;
using Product.Infrastructure.Persistence;
using System;
using System.Threading.Tasks;

namespace Product.Infrastructure.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly ProductDbContext _context;
        private IProductRepository? _products;
        private ICategoryRepository? _categories;
        private IProductVariantRepository? _productVariants;
        private IProductImageRepository? _productImages;

        public UnitOfWork(ProductDbContext context)
        {
            _context = context;
        }

        public IProductRepository Products => _products ??= new ProductRepository(_context);

        public ICategoryRepository Categories => _categories ??= new CategoryRepository(_context);

        public IProductVariantRepository ProductVariants => _productVariants ??= new ProductVariantRepository(_context);

        public IProductImageRepository ProductImages => _productImages ??= new ProductImageRepository(_context);

        public void Dispose()
        {
            _context.Dispose();
            GC.SuppressFinalize(this);
        }

        public async Task<int> SaveChangesAsync()
        {
            return await _context.SaveChangesAsync();
        }
    }
}
