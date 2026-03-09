using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Payment.Infrastructure.Persistence
{
    public class DataSeeder
    {
        private readonly PaymentDbContext _context;

        public DataSeeder(PaymentDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            // Add seed data for Payment service if needed
            // Currently no seed data required for Payment service
            await Task.CompletedTask;
        }
    }
}
