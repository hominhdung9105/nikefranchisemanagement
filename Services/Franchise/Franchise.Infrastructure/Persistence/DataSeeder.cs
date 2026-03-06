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
        private static readonly Guid TestConsultantUserId = Guid.Parse("00000000-0000-0000-0000-000000000003");
        private static readonly Guid TestFranchiseeUserId = Guid.Parse("00000000-0000-0000-0000-000000000002");

        // Package IDs
        private static readonly Guid BasicPackageId = Guid.Parse("70000000-0000-0000-0000-000000000001");
        private static readonly Guid StandardPackageId = Guid.Parse("70000000-0000-0000-0000-000000000002");
        private static readonly Guid PremiumPackageId = Guid.Parse("70000000-0000-0000-0000-000000000003");

        // Application IDs
        private static readonly Guid Application1Id = Guid.Parse("50000000-0000-0000-0000-000000000001");
        private static readonly Guid Application2Id = Guid.Parse("50000000-0000-0000-0000-000000000002");
        private static readonly Guid Application3Id = Guid.Parse("50000000-0000-0000-0000-000000000003");
        private static readonly Guid Application4Id = Guid.Parse("50000000-0000-0000-0000-000000000004");

        // PackageSelection IDs
        private static readonly Guid PackageSelection1Id = Guid.Parse("80000000-0000-0000-0000-000000000001");
        private static readonly Guid PackageSelection2Id = Guid.Parse("80000000-0000-0000-0000-000000000002");

        // Contract IDs
        private static readonly Guid Contract1Id = Guid.Parse("60000000-0000-0000-0000-000000000001");
        private static readonly Guid Contract2Id = Guid.Parse("60000000-0000-0000-0000-000000000002");

        public DataSeeder(FranchiseDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            await SeedFranchisePackagesAsync();
            await SeedApplicationsAsync();
            await SeedFranchiseesAsync();
            await SeedPackageSelectionsAsync();
            await SeedContractsAsync();
        }

        private async Task SeedFranchisePackagesAsync()
        {
            if (await _context.FranchisePackages.AnyAsync()) return;

            var packages = new List<FranchisePackage>
            {
                new FranchisePackage
                {
                    Id = BasicPackageId,
                    Name = "Nike Basic",
                    Description = "Gói cơ bản dành cho cửa hàng vừa, phù hợp thành phố nhỏ hoặc huyện",
                    MinArea = 50m,
                    MinCapital = 300_000_000m,
                    FranchiseFee = 50_000_000m,
                    RoyaltyRate = 8.0m,
                    ContractDurationMonths = 24,
                    AllowedRegions = "[\"South\",\"Central\",\"North\"]",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-90)
                },
                new FranchisePackage
                {
                    Id = StandardPackageId,
                    Name = "Nike Standard",
                    Description = "Gói tiêu chuẩn dành cho cửa hàng tại thành phố lớn",
                    MinArea = 100m,
                    MinCapital = 500_000_000m,
                    FranchiseFee = 100_000_000m,
                    RoyaltyRate = 8.0m,
                    ContractDurationMonths = 36,
                    AllowedRegions = "[\"South\",\"Central\",\"North\"]",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-90)
                },
                new FranchisePackage
                {
                    Id = PremiumPackageId,
                    Name = "Nike Premium",
                    Description = "Gói cao cấp dành cho cửa hàng flagship tại trung tâm thương mại",
                    MinArea = 200m,
                    MinCapital = 1_000_000_000m,
                    FranchiseFee = 200_000_000m,
                    RoyaltyRate = 6.0m,
                    ContractDurationMonths = 48,
                    AllowedRegions = "[\"South\",\"North\"]",
                    IsActive = true,
                    CreatedAt = DateTime.UtcNow.AddDays(-90)
                }
            };

            await _context.FranchisePackages.AddRangeAsync(packages);
            await _context.SaveChangesAsync();
        }

        private async Task SeedApplicationsAsync()
        {
            if (await _context.FranchiseApplications.AnyAsync()) return;

            var applications = new List<FranchiseApplication>
            {
                // Application 1: fully contracted (Nguyen Van A)
                new FranchiseApplication
                {
                    Id = Application1Id,
                    Code = "FA-2026-001",
                    FullName = "Nguyen Van A",
                    Email = "franchisee@test.local",
                    PhoneNumber = "+84-901-111-111",
                    NationalId = "001099012345",
                    Address = "123 Le Loi, District 1, HCM City",
                    BusinessExperience = "5 years in retail fashion business",
                    ExpectedCapital = 500_000_000m,
                    PreferredRegion = "South",
                    Status = ApplicationStatus.Contracted,
                    AssignedConsultantId = TestConsultantUserId,
                    AssignedAt = DateTime.UtcNow.AddDays(-44),
                    CreatedAt = DateTime.UtcNow.AddDays(-45)
                },
                // Application 2: contracted (Tran Thi B)
                new FranchiseApplication
                {
                    Id = Application2Id,
                    Code = "FA-2026-002",
                    FullName = "Tran Thi B",
                    Email = "tranthib@email.com",
                    PhoneNumber = "+84-902-222-222",
                    NationalId = "001099054321",
                    Address = "456 Tran Hung Dao, Da Nang",
                    BusinessExperience = "3 years managing shoe stores",
                    ExpectedCapital = 300_000_000m,
                    PreferredRegion = "Central",
                    Status = ApplicationStatus.Contracted,
                    AssignedConsultantId = TestConsultantUserId,
                    AssignedAt = DateTime.UtcNow.AddDays(-34),
                    CreatedAt = DateTime.UtcNow.AddDays(-35)
                },
                // Application 3: new, waiting consultant
                new FranchiseApplication
                {
                    Id = Application3Id,
                    Code = "FA-2026-003",
                    FullName = "Le Van C",
                    Email = "levanc@email.com",
                    PhoneNumber = "+84-903-333-333",
                    NationalId = "001099067890",
                    Address = "789 Hang Bai, Hanoi",
                    BusinessExperience = "2 years in sportswear distribution",
                    ExpectedCapital = 400_000_000m,
                    PreferredRegion = "North",
                    Status = ApplicationStatus.Submitted,
                    CreatedAt = DateTime.UtcNow.AddDays(-5)
                },
                // Application 4: survey submitted, waiting admin approval
                new FranchiseApplication
                {
                    Id = Application4Id,
                    Code = "FA-2026-004",
                    FullName = "Pham Thi D",
                    Email = "phamthid@email.com",
                    PhoneNumber = "+84-904-444-444",
                    NationalId = "001099098765",
                    Address = "321 Nguyen Trai, Can Tho",
                    BusinessExperience = "4 years in retail management",
                    ExpectedCapital = 450_000_000m,
                    PreferredRegion = "South",
                    Status = ApplicationStatus.SurveySubmitted,
                    AssignedConsultantId = TestConsultantUserId,
                    AssignedAt = DateTime.UtcNow.AddDays(-14),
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
                    ApplicationId = Application1Id,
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
                    ApplicationId = Application2Id,
                    UserId = Guid.Parse("00000000-0000-0000-0000-000000000004"),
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

        private async Task SeedPackageSelectionsAsync()
        {
            if (await _context.PackageSelections.AnyAsync()) return;

            var selections = new List<PackageSelection>
            {
                new PackageSelection
                {
                    Id = PackageSelection1Id,
                    ApplicationId = Application1Id,
                    PackageId = StandardPackageId,
                    ProposedRoyaltyRate = 8.0m,
                    ProposedDurationMonths = 36,
                    Notes = "Vị trí đắc địa tại Quận 1, diện tích phù hợp gói Standard",
                    SelectedBy = TestConsultantUserId,
                    SelectedAt = DateTime.UtcNow.AddDays(-40),
                    CreatedAt = DateTime.UtcNow.AddDays(-40)
                },
                new PackageSelection
                {
                    Id = PackageSelection2Id,
                    ApplicationId = Application2Id,
                    PackageId = BasicPackageId,
                    ProposedRoyaltyRate = 8.0m,
                    ProposedDurationMonths = 24,
                    Notes = "Khu vực Đà Nẵng, gói Basic phù hợp với quy mô",
                    SelectedBy = TestConsultantUserId,
                    SelectedAt = DateTime.UtcNow.AddDays(-25),
                    CreatedAt = DateTime.UtcNow.AddDays(-25)
                }
            };

            await _context.PackageSelections.AddRangeAsync(selections);
            await _context.SaveChangesAsync();
        }

        private async Task SeedContractsAsync()
        {
            if (await _context.FranchiseContracts.AnyAsync()) return;

            var contracts = new List<FranchiseContract>
            {
                new FranchiseContract
                {
                    Id = Contract1Id,
                    Code = "FC-2026-001",
                    FranchiseeId = TestFranchiseeId,
                    PackageSelectionId = PackageSelection1Id,
                    RoyaltyRate = 8.00m,
                    DurationMonths = 36,
                    StartDate = DateTime.UtcNow.AddDays(-30),
                    EndDate = DateTime.UtcNow.AddYears(3),
                    Region = "South",
                    ContractFileUrl = "https://storage.example.com/contracts/FC-2026-001.pdf",
                    Status = ContractStatus.FullySigned,
                    FranchiseeSignedAt = DateTime.UtcNow.AddDays(-29),
                    FranchiseeSignatureData = "FRANCHISEE_SIG_DATA_001",
                    AdminSignedAt = DateTime.UtcNow.AddDays(-28),
                    AdminSignatureData = "ADMIN_SIG_DATA_001",
                    CreatedBy = TestAdminUserId,
                    SignedBy = TestAdminUserId,
                    CreatedAt = DateTime.UtcNow.AddDays(-30)
                },
                new FranchiseContract
                {
                    Id = Contract2Id,
                    Code = "FC-2026-002",
                    FranchiseeId = TestFranchisee2Id,
                    PackageSelectionId = PackageSelection2Id,
                    RoyaltyRate = 8.00m,
                    DurationMonths = 24,
                    StartDate = DateTime.UtcNow.AddDays(-20),
                    EndDate = DateTime.UtcNow.AddYears(2),
                    Region = "Central",
                    ContractFileUrl = "https://storage.example.com/contracts/FC-2026-002.pdf",
                    Status = ContractStatus.FullySigned,
                    FranchiseeSignedAt = DateTime.UtcNow.AddDays(-19),
                    FranchiseeSignatureData = "FRANCHISEE_SIG_DATA_002",
                    AdminSignedAt = DateTime.UtcNow.AddDays(-18),
                    AdminSignatureData = "ADMIN_SIG_DATA_002",
                    CreatedBy = TestAdminUserId,
                    SignedBy = TestAdminUserId,
                    CreatedAt = DateTime.UtcNow.AddDays(-20)
                }
            };

            await _context.FranchiseContracts.AddRangeAsync(contracts);
            await _context.SaveChangesAsync();
        }
    }
}
