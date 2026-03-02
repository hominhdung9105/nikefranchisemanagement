using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace SupplyRequest.Infrastructure.Persistence
{
    public class DataSeeder
    {
        private readonly SupplyRequestDbContext _context;

        public DataSeeder(SupplyRequestDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            // Add seed data for SupplyRequest service if needed
            // Currently no seed data required for SupplyRequest service
            await Task.CompletedTask;
        }
    }
}
