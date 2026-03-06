using Franchise.Domain.Entities;
using Franchise.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Franchise.Infrastructure.Persistence
{
    public class DataSeeder
    {
        private readonly FranchiseDbContext _context;

        // Fixed GUIDs matching Inventory.DataSeeder and IAM.DataSeeder
        private static readonly Guid TestFranchiseeId = Guid.Parse("40000000-0000-0000-0000-000000000001");
        private static readonly Guid TestFranchisee2Id = Guid.Parse("40000000-0000-0000-0000-000000000002");
        private static readonly Guid TestAdminUserId = Guid.Parse("00000000-0000-0000-0000-000000000001");
        private static readonly Guid TestFranchiseeUserId = Guid.Parse("00000000-0000-0000-0000-000000000002");

        public DataSeeder(FranchiseDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            await SeedApplicationsAsync();
            await SeedFranchiseesAsync();
            await SeedContractsAsync();
        }

        private async Task SeedApplicationsAsync()
        {
            if (await _context.FranchiseApplications.AnyAsync()) return;

            var applications = new List<FranchiseApplication>
            {
                new FranchiseApplication
                {
                    Id = Guid.Parse("50000000-0000-0000-0000-000000000001"),
                    Code = "FA-2026-001",
                    FullName = "Nguyen Van A",
                    Email = "franchisee@test.local",
                    PhoneNumber = "+84-901-111-111",
                    NationalId = "001099012345",
                    Address = "123 Le Loi, District 1, HCM City",
                    BusinessExperience = "5 years in retail fashion business",
                    ExpectedCapital = 500000000,
                    PreferredRegion = "South",
                    Status = ApplicationStatus.Approved,
                    ReviewedBy = TestAdminUserId,
                    ReviewedAt = DateTime.UtcNow.AddDays(-30),
                    CreatedAt = DateTime.UtcNow.AddDays(-45)
                },
                new FranchiseApplication
                {
                    Id = Guid.Parse("50000000-0000-0000-0000-000000000002"),
                    Code = "FA-2026-002",
                    FullName = "Tran Thi B",
                    Email = "tranthib@email.com",
                    PhoneNumber = "+84-902-222-222",
                    NationalId = "001099054321",
                    Address = "456 Tran Hung Dao, Da Nang",
                    BusinessExperience = "3 years managing shoe stores",
                    ExpectedCapital = 300000000,
                    PreferredRegion = "Central",
                    Status = ApplicationStatus.Approved,
                    ReviewedBy = TestAdminUserId,
                    ReviewedAt = DateTime.UtcNow.AddDays(-20),
                    CreatedAt = DateTime.UtcNow.AddDays(-35)
                },
                new FranchiseApplication
                {
                    Id = Guid.Parse("50000000-0000-0000-0000-000000000003"),
                    Code = "FA-2026-003",
                    FullName = "Le Van C",
                    Email = "levanc@email.com",
                    PhoneNumber = "+84-903-333-333",
                    NationalId = "001099067890",
                    Address = "789 Hang Bai, Hanoi",
                    BusinessExperience = "2 years in sportswear distribution",
                    ExpectedCapital = 400000000,
                    PreferredRegion = "North",
                    Status = ApplicationStatus.Pending,
                    CreatedAt = DateTime.UtcNow.AddDays(-5)
                },
                new FranchiseApplication
                {
                    Id = Guid.Parse("50000000-0000-0000-0000-000000000004"),
                    Code = "FA-2026-004",
                    FullName = "Pham Thi D",
                    Email = "phamthid@email.com",
                    PhoneNumber = "+84-904-444-444",
                    NationalId = "001099098765",
                    Address = "321 Nguyen Trai, Can Tho",
                    BusinessExperience = "No prior experience",
                    ExpectedCapital = 200000000,
                    PreferredRegion = "South",
                    Status = ApplicationStatus.Rejected,
                    ReviewedBy = TestAdminUserId,
                    ReviewedAt = DateTime.UtcNow.AddDays(-10),
                    RejectReason = "Insufficient capital and business experience",
                    CreatedAt = DateTime.UtcNow.AddDays(-15)
                }
            };

            await _context.FranchiseApplications.AddRangeAsync(applications);
            await _context.SaveChangesAsync();
        }

        private async Task SeedFranchiseesAsync()
        {
            if (await _context.Franchisees.AnyAsync()) return;

            var franchisees = new List<Franchisee>
            {
                new Franchisee
                {
                    Id = TestFranchiseeId,
                    ApplicationId = Guid.Parse("50000000-0000-0000-0000-000000000001"),
                    UserId = TestFranchiseeUserId,
                    FullName = "Nguyen Van A",
                    Email = "franchisee@test.local",
                    PhoneNumber = "+84-901-111-111",
                    NationalId = "001099012345",
                    Status = FranchiseeStatus.Active,
                    CreatedAt = DateTime.UtcNow.AddDays(-30)
                },
                new Franchisee
                {
                    Id = TestFranchisee2Id,
                    ApplicationId = Guid.Parse("50000000-0000-0000-0000-000000000002"),
                    UserId = Guid.NewGuid(), // No IAM user yet for this franchisee
                    FullName = "Tran Thi B",
                    Email = "tranthib@email.com",
                    PhoneNumber = "+84-902-222-222",
                    NationalId = "001099054321",
                    Status = FranchiseeStatus.Active,
                    CreatedAt = DateTime.UtcNow.AddDays(-20)
                }
            };

            await _context.Franchisees.AddRangeAsync(franchisees);
            await _context.SaveChangesAsync();
        }

        private async Task SeedContractsAsync()
        {
            if (await _context.FranchiseContracts.AnyAsync()) return;

            var contracts = new List<FranchiseContract>
            {
                new FranchiseContract
                {
                    Id = Guid.Parse("60000000-0000-0000-0000-000000000001"),
                    Code = "FC-2026-001",
                    FranchiseeId = TestFranchiseeId,
                    RoyaltyRate = 8.00m,
                    StartDate = DateTime.UtcNow.AddDays(-30),
                    EndDate = DateTime.UtcNow.AddYears(3),
                    Region = "South",
                    Status = ContractStatus.Active,
                    SignedAt = DateTime.UtcNow.AddDays(-28),
                    CreatedBy = TestAdminUserId,
                    CreatedAt = DateTime.UtcNow.AddDays(-30)
                },
                new FranchiseContract
                {
                    Id = Guid.Parse("60000000-0000-0000-0000-000000000002"),
                    Code = "FC-2026-002",
                    FranchiseeId = TestFranchisee2Id,
                    RoyaltyRate = 10.00m,
                    StartDate = DateTime.UtcNow.AddDays(-20),
                    EndDate = DateTime.UtcNow.AddYears(3),
                    Region = "Central",
                    Status = ContractStatus.Active,
                    SignedAt = DateTime.UtcNow.AddDays(-18),
                    CreatedBy = TestAdminUserId,
                    CreatedAt = DateTime.UtcNow.AddDays(-20)
                }
            };

            await _context.FranchiseContracts.AddRangeAsync(contracts);
            await _context.SaveChangesAsync();
        }
    }
}
