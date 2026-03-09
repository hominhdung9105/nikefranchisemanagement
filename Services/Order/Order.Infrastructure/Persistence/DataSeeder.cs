using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Order.Infrastructure.Persistence
{
    public class DataSeeder
    {
        private readonly OrderDbContext _context;

        public DataSeeder(OrderDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            // Add seed data for Order service if needed
            // Currently no seed data required for Order service
            await Task.CompletedTask;
        }
    }
}
