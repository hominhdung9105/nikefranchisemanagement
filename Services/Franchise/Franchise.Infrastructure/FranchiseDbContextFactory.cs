using Franchise.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace Franchise.Infrastructure
{
    /// <summary>
    /// Chỉ dùng bởi EF Core Tools khi chạy `dotnet ef migrations`.
    /// KHÔNG được DI container khởi tạo trong runtime.
    /// </summary>
    public class FranchiseDbContextFactory : IDesignTimeDbContextFactory<FranchiseDbContext>
    {
        public FranchiseDbContext CreateDbContext(string[] args)
        {
            var optionsBuilder = new DbContextOptionsBuilder<FranchiseDbContext>();

            // Connection string dùng để chạy migration (lấy từ appsettings.json local)
            optionsBuilder.UseSqlServer(
                "Server=.;Database=Franchise_DB;User Id=sa;Password=@Dung499;TrustServerCertificate=True");

            return new FranchiseDbContext(optionsBuilder.Options);
        }
    }
}
