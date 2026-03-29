using Franchise.Domain.Entities;
using Franchise.Domain.Enums;
using Inventory.Domain.Entities;
using Inventory.Domain.Enums;
using Microsoft.EntityFrameworkCore;

namespace Franchise.Infrastructure.Persistence
{
    /// <summary>
    /// Seeds a compact workflow dataset with:
    /// - 2 contracted franchisees
    /// - 1 in-progress application for consultant/admin review
    /// - 2 contracts
    /// - 6 months of royalty data for each franchisee
    /// - 1 inspector user for construction progress tracking
    /// 
    /// Inspector User Info:
    /// - Id: 00000000-0000-0000-0000-000000000008
    /// - Email: inspector@nike.local
    /// - Password: (set in IAM service)
    /// - Role: Inspector
    /// </summary>
    public class DataSeeder
    {
        private readonly FranchiseDbContext _context;

        private static readonly Guid AdminUserId = Guid.Parse("00000000-0000-0000-0000-000000000001");
        private static readonly Guid ConsultantUserId = Guid.Parse("00000000-0000-0000-0000-000000000006");
        private static readonly Guid InspectorUserId = Guid.Parse("00000000-0000-0000-0000-000000000009");
        private static readonly Guid ManagerUserId = Guid.Parse("00000000-0000-0000-0000-000000000003");
        private static readonly Guid Franchisee1UserId = Guid.Parse("00000000-0000-0000-0000-000000000002");
        private static readonly Guid Franchisee2UserId = Guid.Parse("00000000-0000-0000-0000-000000000007");

        private static readonly Guid Store1Id = Guid.Parse("30000000-0000-0000-0000-000000000001");
        private static readonly Guid Store2Id = Guid.Parse("30000000-0000-0000-0000-000000000002");

        private static readonly Guid Franchisee1Id = Guid.Parse("40000000-0000-0000-0000-000000000001");
        private static readonly Guid Franchisee2Id = Guid.Parse("40000000-0000-0000-0000-000000000002");

        private static readonly Guid Application1Id = Guid.Parse("50000000-0000-0000-0000-000000000001");
        private static readonly Guid Application2Id = Guid.Parse("50000000-0000-0000-0000-000000000002");
        private static readonly Guid Application3Id = Guid.Parse("50000000-0000-0000-0000-000000000003");

        private static readonly Guid BasicPackageId = Guid.Parse("70000000-0000-0000-0000-000000000001");
        private static readonly Guid StandardPackageId = Guid.Parse("70000000-0000-0000-0000-000000000002");
        private static readonly Guid PremiumPackageId = Guid.Parse("70000000-0000-0000-0000-000000000003");

        private static readonly Guid PackageSelection1Id = Guid.Parse("80000000-0000-0000-0000-000000000001");
        private static readonly Guid PackageSelection2Id = Guid.Parse("80000000-0000-0000-0000-000000000002");

        private static readonly Guid Contract1Id = Guid.Parse("60000000-0000-0000-0000-000000000001");
        private static readonly Guid Contract2Id = Guid.Parse("60000000-0000-0000-0000-000000000002");

        private static readonly Guid[] LegacyFranchiseeIds = Enumerable.Range(1, 10)
            .Select(i => Guid.Parse($"40000000-0000-0000-0000-{i:D12}"))
            .ToArray();

        private static readonly Guid[] LegacyApplicationIds = Enumerable.Range(1, 50)
            .Select(i => Guid.Parse($"50000000-0000-0000-0000-{i:D12}"))
            .ToArray();

        private static readonly Guid[] LegacyPackageSelectionIds = Enumerable.Range(1, 10)
            .Select(i => Guid.Parse($"80000000-0000-0000-0000-{i:D12}"))
            .ToArray();

        private static readonly Guid[] LegacyContractIds = Enumerable.Range(1, 10)
            .Select(i => Guid.Parse($"60000000-0000-0000-0000-{i:D12}"))
            .ToArray();

        public DataSeeder(FranchiseDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            if (await HasExistingDataAsync())
            {
                return;
            }

            await SeedFranchisePackagesAsync();
            await SeedApplicationsAsync();
            await SeedFranchiseesAsync();
            await SeedPackageSelectionsAsync();
            await SeedContractsAsync();
            await SeedConsultationLogsAsync();
            await SeedSiteInspectionsAsync();
            await SeedRoyaltyTransactionsAsync();
            await SeedStoresAsync();
            await SeedConstructionProgressAsync();
        }

        private async Task SeedStoresAsync()
        {
            var now = DateTime.UtcNow;
            await _context.Stores.AddRangeAsync(
                new Inventory.Domain.Entities.Store
                {
                    Id = Store1Id,
                    FranchiseeId = Franchisee1Id,
                    ContractId = Contract1Id,
                    Name = "Nike Store Ho Chi Minh - Phu My Hung",
                    AddressLine = "Crescent Mall, Nguyen Van Linh Parkway",
                    City = "Ho Chi Minh City",
                    Region = "South",
                    Area = 220m,
                    Phone = "+84-28-5555-6666",
                    Email = "pmh@nike.local",
                    ManagerUserId = ManagerUserId,
                    Status = StoreStatus.Operational,
                    StatusUpdatedBy = AdminUserId,
                    StatusUpdatedAt = now.AddMonths(-6),
                    CreatedAt = now.AddMonths(-6).AddDays(-2)
                },
                new Inventory.Domain.Entities.Store
                {
                    Id = Store2Id,
                    FranchiseeId = Franchisee2Id,
                    ContractId = Contract2Id,
                    Name = "Nike Store Hanoi - Hoan Kiem",
                    AddressLine = "456 Ba Trieu, Hoan Kiem District",
                    City = "Hanoi",
                    Region = "North",
                    Area = 140m,
                    Phone = "+84-24-9876-5432",
                    Email = "hoankiem@nike.local",
                    Status = StoreStatus.Operational,
                    StatusUpdatedBy = AdminUserId,
                    StatusUpdatedAt = now.AddMonths(-5),
                    CreatedAt = now.AddMonths(-5).AddDays(-2)
                });
            await _context.SaveChangesAsync();
        }

        private async Task SeedConstructionProgressAsync()
        {
            var now = DateTime.UtcNow;
            await _context.ConstructionProgresses.AddRangeAsync(
                // sample construction progress for each store
                new Franchise.Domain.Entities.ConstructionProgress
                {
                    Id = Guid.Parse("53000000-0000-0000-0000-000000000001"),
                    StoreId = Store1Id,
                    StageName = "Design Approval",
                    Description = "Franchisee has submitted design plans, pending admin approval.",
                    ImageUrl = "https://th.bing.com/th/id/R.3009f09c4c3e87dca7e2998e0cf6b56d?rik=a6YVJb5IHdZz9w&riu=http%3a%2f%2fmosieuthi.vn%2fwp-content%2fuploads%2f2025%2f03%2fthi-cong-mat-bang-sieu-thi-quan-thanh-tri-ha-noi-5.jpg&ehk=kmzeI9Mz%2bnzCdBNGyTwRcTP%2f3xpfGm4%2fcWsFmdqz%2fyE%3d&risl=&pid=ImgRaw&r=0",
                    InspectorId = InspectorUserId,
                    CreatedAt = now.AddMonths(-4)
                },
                new Franchise.Domain.Entities.ConstructionProgress
                {
                    Id = Guid.Parse("53000000-0000-0000-0000-000000000002"),
                    StoreId = Store2Id,
                    StageName = "Construction Started",
                    Description = "Construction has commenced with approved contractor.",
                    ImageUrl = "https://storage.example.com/construction/002-start.jpg",
                    InspectorId = InspectorUserId,
                    CreatedAt = now.AddMonths(-3)
                });
            await _context.SaveChangesAsync();
        }

        private async Task<bool> HasExistingDataAsync()
        {
            return await _context.FranchisePackages.AnyAsync()
                || await _context.FranchiseApplications.AnyAsync()
                || await _context.Franchisees.AnyAsync()
                || await _context.PackageSelections.AnyAsync()
                || await _context.FranchiseContracts.AnyAsync()
                || await _context.ConsultationLogs.AnyAsync()
                || await _context.SiteInspections.AnyAsync()
                || await _context.RoyaltyTransactions.AnyAsync();
        }

        private async Task CleanupSeedDataAsync()
        {
            var logs = await _context.ConsultationLogs
                .Where(x => LegacyApplicationIds.Contains(x.ApplicationId))
                .ToListAsync();
            var inspections = await _context.SiteInspections
                .Where(x => LegacyApplicationIds.Contains(x.ApplicationId))
                .ToListAsync();
            var royalties = await _context.RoyaltyTransactions
                .Where(x => LegacyFranchiseeIds.Contains(x.FranchiseeId) || LegacyContractIds.Contains(x.ContractId))
                .ToListAsync();
            var contracts = await _context.FranchiseContracts
                .Where(x => LegacyContractIds.Contains(x.Id))
                .ToListAsync();
            var packageSelections = await _context.PackageSelections
                .Where(x => LegacyPackageSelectionIds.Contains(x.Id))
                .ToListAsync();
            var franchisees = await _context.Franchisees
                .Where(x => LegacyFranchiseeIds.Contains(x.Id))
                .ToListAsync();
            var applications = await _context.FranchiseApplications
                .Where(x => LegacyApplicationIds.Contains(x.Id))
                .ToListAsync();
            var packages = await _context.FranchisePackages
                .Where(x => x.Id == BasicPackageId || x.Id == StandardPackageId || x.Id == PremiumPackageId)
                .ToListAsync();

            _context.ConsultationLogs.RemoveRange(logs);
            _context.SiteInspections.RemoveRange(inspections);
            _context.RoyaltyTransactions.RemoveRange(royalties);
            _context.FranchiseContracts.RemoveRange(contracts);
            _context.PackageSelections.RemoveRange(packageSelections);
            _context.Franchisees.RemoveRange(franchisees);
            _context.FranchiseApplications.RemoveRange(applications);
            _context.FranchisePackages.RemoveRange(packages);

            await _context.SaveChangesAsync();
        }

        
        private async Task SeedFranchisePackagesAsync()
        {
            var now = DateTime.UtcNow;

            await _context.FranchisePackages.AddRangeAsync(
                new FranchisePackage
                {
                    Id = BasicPackageId,
                    Name = "Nike Basic",
                    Description = "Compact starter package for smaller city expansion.",
                    MinArea = 60m,
                    MinCapital = 300_000_000m,
                    FranchiseFee = 50_000_000m,
                    RoyaltyRate = 8.0m,
                    ContractDurationMonths = 24,
                    AllowedRegions = "[\"South\",\"Central\",\"North\"]",
                    IsActive = true,
                    CreatedAt = now.AddMonths(-12)
                },
                new FranchisePackage
                {
                    Id = StandardPackageId,
                    Name = "Nike Standard",
                    Description = "Balanced package for prime district stores.",
                    MinArea = 100m,
                    MinCapital = 500_000_000m,
                    FranchiseFee = 100_000_000m,
                    RoyaltyRate = 8.0m,
                    ContractDurationMonths = 36,
                    AllowedRegions = "[\"South\",\"Central\",\"North\"]",
                    IsActive = true,
                    CreatedAt = now.AddMonths(-12)
                },
                new FranchisePackage
                {
                    Id = PremiumPackageId,
                    Name = "Nike Premium",
                    Description = "Flagship package for major city premium locations.",
                    MinArea = 180m,
                    MinCapital = 1_000_000_000m,
                    FranchiseFee = 200_000_000m,
                    RoyaltyRate = 6.0m,
                    ContractDurationMonths = 48,
                    AllowedRegions = "[\"South\",\"North\"]",
                    IsActive = true,
                    CreatedAt = now.AddMonths(-12)
                });

            await _context.SaveChangesAsync();
        }

        private async Task SeedApplicationsAsync()
        {
            var now = DateTime.UtcNow;

            await _context.FranchiseApplications.AddRangeAsync(
                new FranchiseApplication
                {
                    Id = Application1Id,
                    Code = "FA-2026-001",
                    FullName = "Daniel Aston",
                    Email = "daniel.aston@nike.local",
                    PhoneNumber = "+84-332-065-097",
                    NationalId = "079205123456",
                    Address = "Crescent Mall, Nguyen Van Linh Parkway, District 7",
                    BusinessExperience = "6 years operating fashion retail stores.",
                    ExpectedCapital = 1_500_000_000m,
                    PreferredRegion = "South",
                    Status = ApplicationStatus.Contracted,
                    AssignedConsultantId = ConsultantUserId,
                    AssignedAt = now.AddMonths(-7),
                    ReviewedBy = AdminUserId,
                    ReviewedAt = now.AddMonths(-7).AddDays(2),
                    CreatedAt = now.AddMonths(-7).AddDays(-3)
                },
                new FranchiseApplication
                {
                    Id = Application2Id,
                    Code = "FA-2026-002",
                    FullName = "Linh Pham",
                    Email = "linh.pham@nike.local",
                    PhoneNumber = "+84-908-112-233",
                    NationalId = "079205654321",
                    Address = "456 Ba Trieu, Hoan Kiem District",
                    BusinessExperience = "4 years sportswear retail management.",
                    ExpectedCapital = 850_000_000m,
                    PreferredRegion = "North",
                    Status = ApplicationStatus.Contracted,
                    AssignedConsultantId = ConsultantUserId,
                    AssignedAt = now.AddMonths(-6),
                    ReviewedBy = AdminUserId,
                    ReviewedAt = now.AddMonths(-6).AddDays(2),
                    CreatedAt = now.AddMonths(-6).AddDays(-3)
                },
                new FranchiseApplication
                {
                    Id = Application3Id,
                    Code = "FA-2026-003",
                    FullName = "Minh Tran",
                    Email = "minh.tran.applicant@nike.local",
                    PhoneNumber = "+84-912-345-678",
                    NationalId = "079205777888",
                    Address = "111 Nguyen Hue, District 1",
                    BusinessExperience = "2 years in footwear distribution.",
                    ExpectedCapital = 650_000_000m,
                    PreferredRegion = "South",
                    Status = ApplicationStatus.Assigned,
                    AssignedConsultantId = ConsultantUserId,
                    AssignedAt = now.AddDays(-10),
                    CreatedAt = now.AddDays(-14)
                });

            await _context.SaveChangesAsync();
        }

        private async Task SeedFranchiseesAsync()
        {
            await _context.Franchisees.AddRangeAsync(
                new Franchisee
                {
                    Id = Franchisee1Id,
                    ApplicationId = Application1Id,
                    UserId = Franchisee1UserId,
                    FullName = "Daniel Aston",
                    Email = "daniel.aston@nike.local",
                    PhoneNumber = "+84-332-065-097",
                    NationalId = "079205123456",
                    Status = FranchiseeStatus.Active,
                    CreatedAt = DateTime.UtcNow.AddMonths(-6)
                },
                new Franchisee
                {
                    Id = Franchisee2Id,
                    ApplicationId = Application2Id,
                    UserId = Franchisee2UserId,
                    FullName = "Linh Pham",
                    Email = "linh.pham@nike.local",
                    PhoneNumber = "+84-908-112-233",
                    NationalId = "079205654321",
                    Status = FranchiseeStatus.Active,
                    CreatedAt = DateTime.UtcNow.AddMonths(-5)
                });

            await _context.SaveChangesAsync();
        }

        private async Task SeedPackageSelectionsAsync()
        {
            var now = DateTime.UtcNow;

            await _context.PackageSelections.AddRangeAsync(
                new PackageSelection
                {
                    Id = PackageSelection1Id,
                    ApplicationId = Application1Id,
                    PackageId = PremiumPackageId,
                    ProposedRoyaltyRate = 6.0m,
                    ProposedDurationMonths = 48,
                    Notes = "Flagship setup for Phu My Hung location.",
                    SelectedBy = ConsultantUserId,
                    SelectedAt = now.AddMonths(-6).AddDays(-20),
                    CreatedAt = now.AddMonths(-6).AddDays(-20)
                },
                new PackageSelection
                {
                    Id = PackageSelection2Id,
                    ApplicationId = Application2Id,
                    PackageId = StandardPackageId,
                    ProposedRoyaltyRate = 8.0m,
                    ProposedDurationMonths = 36,
                    Notes = "Core city-center setup for Hoan Kiem location.",
                    SelectedBy = ConsultantUserId,
                    SelectedAt = now.AddMonths(-5).AddDays(-18),
                    CreatedAt = now.AddMonths(-5).AddDays(-18)
                });

            await _context.SaveChangesAsync();
        }

        private async Task SeedContractsAsync()
        {
            var now = DateTime.UtcNow;

            await _context.FranchiseContracts.AddRangeAsync(
                new FranchiseContract
                {
                    Id = Contract1Id,
                    Code = "FC-2026-001",
                    FranchiseeId = Franchisee1Id,
                    PackageSelectionId = PackageSelection1Id,
                    RoyaltyRate = 6.0m,
                    DurationMonths = 48,
                    StartDate = new DateTime(now.Year - 1, 10, 1),
                    EndDate = new DateTime(now.Year + 3, 10, 1),
                    Region = "South",
                    ContractFileUrl = "https://storage.example.com/contracts/FC-2026-001.pdf",
                    SignedContractFileUrl = "https://storage.example.com/contracts/FC-2026-001-signed.pdf",
                    Status = ContractStatus.FullySigned,
                    FranchiseeSignedAt = now.AddMonths(-6).AddDays(-10),
                    FranchiseeSignatureData = "SEED_FRANCHISEE_SIG_001",
                    AdminSignedAt = now.AddMonths(-6).AddDays(-9),
                    AdminSignatureData = "SEED_ADMIN_SIG_001",
                    CreatedBy = AdminUserId,
                    SignedBy = AdminUserId,
                    CreatedAt = now.AddMonths(-6).AddDays(-15)
                },
                new FranchiseContract
                {
                    Id = Contract2Id,
                    Code = "FC-2026-002",
                    FranchiseeId = Franchisee2Id,
                    PackageSelectionId = PackageSelection2Id,
                    RoyaltyRate = 8.0m,
                    DurationMonths = 36,
                    StartDate = new DateTime(now.Year - 1, 11, 1),
                    EndDate = new DateTime(now.Year + 2, 11, 1),
                    Region = "North",
                    ContractFileUrl = "https://storage.example.com/contracts/FC-2026-002.pdf",
                    SignedContractFileUrl = "https://storage.example.com/contracts/FC-2026-002-signed.pdf",
                    Status = ContractStatus.FullySigned,
                    FranchiseeSignedAt = now.AddMonths(-5).AddDays(-9),
                    FranchiseeSignatureData = "SEED_FRANCHISEE_SIG_002",
                    AdminSignedAt = now.AddMonths(-5).AddDays(-8),
                    AdminSignatureData = "SEED_ADMIN_SIG_002",
                    CreatedBy = AdminUserId,
                    SignedBy = AdminUserId,
                    CreatedAt = now.AddMonths(-5).AddDays(-14)
                });

            await _context.SaveChangesAsync();
        }

        private async Task SeedConsultationLogsAsync()
        {
            var now = DateTime.UtcNow;

            await _context.ConsultationLogs.AddRangeAsync(
                new ConsultationLog
                {
                    Id = Guid.Parse("51000000-0000-0000-0000-000000000001"),
                    ApplicationId = Application1Id,
                    ConsultantId = ConsultantUserId,
                    ContactMethod = "Meeting",
                    Summary = "Reviewed premium package fit and flagship location expectations.",
                    AppointmentDate = now.AddMonths(-6).AddDays(-25),
                    AppointmentLocation = "District 7, Ho Chi Minh City",
                    NextAction = "Proceed to package confirmation",
                    CreatedAt = now.AddMonths(-6).AddDays(-26)
                },
                new ConsultationLog
                {
                    Id = Guid.Parse("51000000-0000-0000-0000-000000000002"),
                    ApplicationId = Application2Id,
                    ConsultantId = ConsultantUserId,
                    ContactMethod = "Phone",
                    Summary = "Aligned on standard package and central Hanoi location.",
                    AppointmentDate = now.AddMonths(-5).AddDays(-23),
                    AppointmentLocation = "Hoan Kiem, Hanoi",
                    NextAction = "Prepare contract package",
                    CreatedAt = now.AddMonths(-5).AddDays(-24)
                },
                new ConsultationLog
                {
                    Id = Guid.Parse("51000000-0000-0000-0000-000000000003"),
                    ApplicationId = Application3Id,
                    ConsultantId = ConsultantUserId,
                    ContactMethod = "Email",
                    Summary = "Introduced the franchise workflow and requested site details.",
                    AppointmentDate = now.AddDays(-7),
                    AppointmentLocation = "Remote follow-up",
                    NextAction = "Schedule site inspection",
                    CreatedAt = now.AddDays(-9)
                });

            await _context.SaveChangesAsync();
        }

        private async Task SeedSiteInspectionsAsync()
        {
            var now = DateTime.UtcNow;

            await _context.SiteInspections.AddRangeAsync(
                new SiteInspection
                {
                    Id = Guid.Parse("52000000-0000-0000-0000-000000000001"),
                    ApplicationId = Application1Id,
                    InspectionDate = DateOnly.FromDateTime(now.AddMonths(-6).AddDays(-22)),
                    AddressLine = "Crescent Mall, Nguyen Van Linh Parkway, District 7",
                    City = "Ho Chi Minh City",
                    Region = "South",
                    Area = 220m,
                    FrontWidth = 12m,
                    IsOwnedByApplicant = false,
                    MonthlyRent = 90_000_000m,
                    Notes = "High traffic mall frontage, suitable for premium package.",
                    Images = "[\"https://storage.example.com/inspection/001-1.jpg\"]",
                    Status = InspectionStatus.ApprovedByAdmin,
                    ReviewedBy = AdminUserId,
                    ReviewedAt = now.AddMonths(-6).AddDays(-20),
                    AdminReviewNote = "Approved for premium rollout.",
                    InspectedBy = ConsultantUserId,
                    CreatedAt = now.AddMonths(-6).AddDays(-22)
                },
                new SiteInspection
                {
                    Id = Guid.Parse("52000000-0000-0000-0000-000000000002"),
                    ApplicationId = Application2Id,
                    InspectionDate = DateOnly.FromDateTime(now.AddMonths(-5).AddDays(-20)),
                    AddressLine = "456 Ba Trieu, Hoan Kiem District",
                    City = "Hanoi",
                    Region = "North",
                    Area = 140m,
                    FrontWidth = 9m,
                    IsOwnedByApplicant = true,
                    Notes = "Prime street frontage with stable local demand.",
                    Images = "[\"https://storage.example.com/inspection/002-1.jpg\"]",
                    Status = InspectionStatus.ApprovedByAdmin,
                    ReviewedBy = AdminUserId,
                    ReviewedAt = now.AddMonths(-5).AddDays(-18),
                    AdminReviewNote = "Approved for standard rollout.",
                    InspectedBy = ConsultantUserId,
                    CreatedAt = now.AddMonths(-5).AddDays(-20)
                },
                new SiteInspection
                {
                    Id = Guid.Parse("52000000-0000-0000-0000-000000000003"),
                    ApplicationId = Application3Id,
                    InspectionDate = DateOnly.FromDateTime(now.AddDays(-5)),
                    AddressLine = "111 Nguyen Hue, District 1",
                    City = "Ho Chi Minh City",
                    Region = "South",
                    Area = 110m,
                    FrontWidth = 8m,
                    IsOwnedByApplicant = false,
                    MonthlyRent = 55_000_000m,
                    Notes = "Pending admin review after consultant submission.",
                    Images = "[\"https://storage.example.com/inspection/003-1.jpg\"]",
                    Status = InspectionStatus.Pending,
                    InspectedBy = ConsultantUserId,
                    CreatedAt = now.AddDays(-5)
                });

            await _context.SaveChangesAsync();
        }

        private async Task SeedRoyaltyTransactionsAsync()
        {
            var transactions = new List<RoyaltyTransaction>();
            var now = DateTime.UtcNow;

            for (var monthOffset = 5; monthOffset >= 0; monthOffset--)
            {
                var month = now.AddMonths(-monthOffset);
                var period = month.ToString("yyyy-MM");
                var franchisee1OrderId = Guid.Parse($"90000000-0000-0000-0000-{(6 - monthOffset):D12}");
                var franchisee2OrderId = Guid.Parse($"90000000-0000-0000-0000-{(12 - monthOffset):D12}");

                var franchisee1Revenue = 180_000_000m + ((5 - monthOffset) * 12_000_000m);
                var franchisee2Revenue = 120_000_000m + ((5 - monthOffset) * 9_000_000m);

                transactions.Add(CreateRoyaltyTransaction(
                    Guid.Parse($"91000000-0000-0000-0000-{(6 - monthOffset):D12}"),
                    Franchisee1Id,
                    Contract1Id,
                    franchisee1OrderId,
                    franchisee1Revenue,
                    6.0m,
                    period,
                    month.AddDays(5)));

                transactions.Add(CreateRoyaltyTransaction(
                    Guid.Parse($"91000000-0000-0000-0000-{(12 - monthOffset):D12}"),
                    Franchisee2Id,
                    Contract2Id,
                    franchisee2OrderId,
                    franchisee2Revenue,
                    8.0m,
                    period,
                    month.AddDays(5)));
            }

            await _context.RoyaltyTransactions.AddRangeAsync(transactions);
            await _context.SaveChangesAsync();
        }

        private static RoyaltyTransaction CreateRoyaltyTransaction(
            Guid id,
            Guid franchiseeId,
            Guid contractId,
            Guid orderId,
            decimal orderAmount,
            decimal royaltyRate,
            string period,
            DateTime createdAt)
        {
            return new RoyaltyTransaction
            {
                Id = id,
                FranchiseeId = franchiseeId,
                ContractId = contractId,
                OrderId = orderId,
                OrderAmount = orderAmount,
                RoyaltyRate = royaltyRate,
                RoyaltyAmount = Math.Round(orderAmount * (royaltyRate / 100m), 2),
                Period = period,
                CreatedAt = createdAt
            };
        }
    }
}
