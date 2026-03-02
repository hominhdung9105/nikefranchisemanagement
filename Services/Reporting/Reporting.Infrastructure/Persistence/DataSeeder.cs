using Microsoft.EntityFrameworkCore;
using System.Threading.Tasks;

namespace Reporting.Infrastructure.Persistence
{
    public class DataSeeder
    {
        private readonly ReportingDbContext _context;

        public DataSeeder(ReportingDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            // Add seed data for Reporting service if needed
            // Currently no seed data required for Reporting service
            await Task.CompletedTask;
        }
    }
}
