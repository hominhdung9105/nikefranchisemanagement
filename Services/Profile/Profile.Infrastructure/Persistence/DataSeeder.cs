using Microsoft.EntityFrameworkCore;
using Profile.Domain.Entities;
using Profile.Domain.Enums;

namespace Profile.Infrastructure.Persistence;

public class DataSeeder
{
    private static readonly Guid Franchisee1UserId = Guid.Parse("00000000-0000-0000-0000-000000000002");
    private static readonly Guid ManagerUserId = Guid.Parse("00000000-0000-0000-0000-000000000003");
    private static readonly Guid Staff1UserId = Guid.Parse("00000000-0000-0000-0000-000000000004");
    private static readonly Guid NorthConsultantUserId = Guid.Parse("00000000-0000-0000-0000-000000000006");
    private static readonly Guid Franchisee2UserId = Guid.Parse("00000000-0000-0000-0000-000000000007");
    private static readonly Guid Staff2UserId = Guid.Parse("00000000-0000-0000-0000-000000000008");
    private static readonly Guid SouthInspectorUserId = Guid.Parse("00000000-0000-0000-0000-000000000009");
    private static readonly Guid SouthConsultantUserId = Guid.Parse("00000000-0000-0000-0000-000000000010");
    private static readonly Guid CentralConsultantUserId = Guid.Parse("00000000-0000-0000-0000-000000000011");
    private static readonly Guid NorthInspectorUserId = Guid.Parse("00000000-0000-0000-0000-000000000012");
    private static readonly Guid CentralInspectorUserId = Guid.Parse("00000000-0000-0000-0000-000000000013");

    private static readonly Guid Franchisee1Id = Guid.Parse("40000000-0000-0000-0000-000000000001");
    private static readonly Guid Franchisee2Id = Guid.Parse("40000000-0000-0000-0000-000000000002");

    private static readonly Guid Store1Id = Guid.Parse("30000000-0000-0000-0000-000000000001");
    private static readonly Guid Store2Id = Guid.Parse("30000000-0000-0000-0000-000000000002");

    private static readonly Guid[] LegacySeedUserIds = Enumerable.Range(1, 60)
        .Select(i => Guid.Parse($"00000000-0000-0000-0000-{i:D12}"))
        .ToArray();

    private static readonly Guid[] StaffProfileUserIds =
    {
        ManagerUserId,
        Staff1UserId,
        Staff2UserId
    };

    private static readonly Guid[] FranchiseeProfileUserIds =
    {
        Franchisee1UserId,
        Franchisee2UserId
    };

    private static readonly Guid[] SystemProfileUserIds =
    {
        NorthConsultantUserId,
        SouthConsultantUserId,
        CentralConsultantUserId,
        NorthInspectorUserId,
        SouthInspectorUserId,
        CentralInspectorUserId
    };

    private static readonly Guid[] InspectorProfileUserIds =
    {
        NorthInspectorUserId,
        SouthInspectorUserId,
        CentralInspectorUserId
    };

    private static readonly Guid[] ConsultantProfileUserIds =
    {
        NorthConsultantUserId,
        SouthConsultantUserId,
        CentralConsultantUserId
    };

    private readonly ProfileDbContext _context;

    public DataSeeder(ProfileDbContext context)
    {
        _context = context;
    }

    public async Task SeedAsync(CancellationToken cancellationToken = default)
    {
        if (await HasCompleteSeedDataAsync(cancellationToken))
        {
            return;
        }

        if (await HasCurrentSeedDataAsync(cancellationToken))
        {
            await CleanupSeedProfilesAsync(cancellationToken);
        }
        else if (await HasExistingProfileDataAsync(cancellationToken))
        {
            return;
        }

        var now = DateTime.UtcNow;
        await _context.StaffProfiles.AddRangeAsync(BuildStaffProfiles(now), cancellationToken);
        await _context.FranchiseeProfiles.AddRangeAsync(BuildFranchiseeProfiles(now), cancellationToken);
        await _context.SystemProfiles.AddRangeAsync(BuildSystemProfiles(now), cancellationToken);
        await _context.InspectorProfiles.AddRangeAsync(BuildInspectorProfiles(now), cancellationToken);
        await _context.ConsultantProfiles.AddRangeAsync(BuildConsultantProfiles(now), cancellationToken);
        await _context.SaveChangesAsync(cancellationToken);
    }

    private async Task<bool> HasExistingProfileDataAsync(CancellationToken cancellationToken)
    {
        return await _context.StaffProfiles.AnyAsync(cancellationToken)
            || await _context.FranchiseeProfiles.AnyAsync(cancellationToken)
            || await _context.SystemProfiles.AnyAsync(cancellationToken)
            || await _context.InspectorProfiles.AnyAsync(cancellationToken)
            || await _context.ConsultantProfiles.AnyAsync(cancellationToken);
    }

    private async Task<bool> HasCurrentSeedDataAsync(CancellationToken cancellationToken)
    {
        return await _context.StaffProfiles.AnyAsync(x => StaffProfileUserIds.Contains(x.UserId), cancellationToken)
            || await _context.FranchiseeProfiles.AnyAsync(x => FranchiseeProfileUserIds.Contains(x.UserId), cancellationToken)
            || await _context.SystemProfiles.AnyAsync(x => SystemProfileUserIds.Contains(x.UserId), cancellationToken)
            || await _context.InspectorProfiles.AnyAsync(x => InspectorProfileUserIds.Contains(x.UserId), cancellationToken)
            || await _context.ConsultantProfiles.AnyAsync(x => ConsultantProfileUserIds.Contains(x.UserId), cancellationToken);
    }

    private async Task<bool> HasCompleteSeedDataAsync(CancellationToken cancellationToken)
    {
        var staffCount = await _context.StaffProfiles.CountAsync(x => StaffProfileUserIds.Contains(x.UserId), cancellationToken);
        var franchiseeCount = await _context.FranchiseeProfiles.CountAsync(x => FranchiseeProfileUserIds.Contains(x.UserId), cancellationToken);
        var systemCount = await _context.SystemProfiles.CountAsync(x => SystemProfileUserIds.Contains(x.UserId), cancellationToken);
        var inspectorCount = await _context.InspectorProfiles.CountAsync(x => InspectorProfileUserIds.Contains(x.UserId), cancellationToken);
        var consultantCount = await _context.ConsultantProfiles.CountAsync(x => ConsultantProfileUserIds.Contains(x.UserId), cancellationToken);

        return staffCount == StaffProfileUserIds.Length
            && franchiseeCount == FranchiseeProfileUserIds.Length
            && systemCount == SystemProfileUserIds.Length
            && inspectorCount == InspectorProfileUserIds.Length
            && consultantCount == ConsultantProfileUserIds.Length;
    }

    private async Task CleanupSeedProfilesAsync(CancellationToken cancellationToken)
    {
        var userIdsToCleanup = LegacySeedUserIds
            .Concat(StaffProfileUserIds)
            .Concat(FranchiseeProfileUserIds)
            .Concat(SystemProfileUserIds)
            .Concat(InspectorProfileUserIds)
            .Concat(ConsultantProfileUserIds)
            .Distinct()
            .ToArray();

        var staffProfiles = await _context.StaffProfiles
            .Where(x => userIdsToCleanup.Contains(x.UserId))
            .ToListAsync(cancellationToken);
        var franchiseeProfiles = await _context.FranchiseeProfiles
            .Where(x => userIdsToCleanup.Contains(x.UserId))
            .ToListAsync(cancellationToken);
        var systemProfiles = await _context.SystemProfiles
            .Where(x => userIdsToCleanup.Contains(x.UserId))
            .ToListAsync(cancellationToken);
        var inspectorProfiles = await _context.InspectorProfiles
            .Where(x => userIdsToCleanup.Contains(x.UserId))
            .ToListAsync(cancellationToken);
        var consultantProfiles = await _context.ConsultantProfiles
            .Where(x => userIdsToCleanup.Contains(x.UserId))
            .ToListAsync(cancellationToken);

        _context.StaffProfiles.RemoveRange(staffProfiles);
        _context.FranchiseeProfiles.RemoveRange(franchiseeProfiles);
        _context.SystemProfiles.RemoveRange(systemProfiles);
        _context.InspectorProfiles.RemoveRange(inspectorProfiles);
        _context.ConsultantProfiles.RemoveRange(consultantProfiles);

        await _context.SaveChangesAsync(cancellationToken);
    }

    private static StaffProfile[] BuildStaffProfiles(DateTime now)
    {
        return
        [
            new StaffProfile
            {
                UserId = ManagerUserId,
                StoreId = Store1Id,
                FranchiseeId = Franchisee1Id,
                FullName = "Pham Minh Hoang",
                Position = StaffPosition.Manager,
                AssignedAt = now.AddMonths(-4)
            },
            new StaffProfile
            {
                UserId = Staff1UserId,
                StoreId = Store1Id,
                FranchiseeId = Franchisee1Id,
                FullName = "Nguyen Van Binh",
                Position = StaffPosition.Staff,
                AssignedAt = now.AddMonths(-4)
            },
            new StaffProfile
            {
                UserId = Staff2UserId,
                StoreId = Store1Id,
                FranchiseeId = Franchisee1Id,
                FullName = "Tran Quoc An",
                Position = StaffPosition.Staff,
                AssignedAt = now.AddMonths(-4)
            }
        ];
    }

    private static FranchiseeProfile[] BuildFranchiseeProfiles(DateTime now)
    {
        return
        [
            new FranchiseeProfile
            {
                UserId = Franchisee1UserId,
                FranchiseeId = Franchisee1Id,
                StoreId = Store1Id,
                FullName = "Daniel Aston",
                PhoneNumber = "+84-332-065-097",
                NationalId = "079205123456",
                CreatedAt = now.AddMonths(-6)
            },
            new FranchiseeProfile
            {
                UserId = Franchisee2UserId,
                FranchiseeId = Franchisee2Id,
                StoreId = Store2Id,
                FullName = "Linh Pham",
                PhoneNumber = "+84-908-112-233",
                NationalId = "079205654321",
                CreatedAt = now.AddMonths(-5)
            }
        ];
    }

    private static SystemProfile[] BuildSystemProfiles(DateTime now)
    {
        return
        [
            new SystemProfile
            {
                UserId = NorthConsultantUserId,
                FullName = "Nguyen Bac Son",
                PreferredRegion = "North",
                CreatedAt = now.AddMonths(-4)
            },
            new SystemProfile
            {
                UserId = SouthConsultantUserId,
                FullName = "Tran Nam Khang",
                PreferredRegion = "South",
                CreatedAt = now.AddMonths(-4)
            },
            new SystemProfile
            {
                UserId = CentralConsultantUserId,
                FullName = "Le Trung Kien",
                PreferredRegion = "Central",
                CreatedAt = now.AddMonths(-4)
            },
            new SystemProfile
            {
                UserId = NorthInspectorUserId,
                FullName = "Nguyen Tuan Bac",
                PreferredRegion = "North",
                CreatedAt = now.AddMonths(-4)
            },
            new SystemProfile
            {
                UserId = SouthInspectorUserId,
                FullName = "Pham Gia Minh",
                PreferredRegion = "South",
                CreatedAt = now.AddMonths(-4)
            },
            new SystemProfile
            {
                UserId = CentralInspectorUserId,
                FullName = "Le Quang Trung",
                PreferredRegion = "Central",
                CreatedAt = now.AddMonths(-4)
            }
        ];
    }

    private static InspectorProfile[] BuildInspectorProfiles(DateTime now)
    {
        return
        [
            new InspectorProfile
            {
                UserId = NorthInspectorUserId,
                Region = "North",
                MaxActiveStores = 6,
                IsActive = true,
                CreatedAt = now
            },
            new InspectorProfile
            {
                UserId = SouthInspectorUserId,
                Region = "South",
                MaxActiveStores = 6,
                IsActive = true,
                CreatedAt = now
            },
            new InspectorProfile
            {
                UserId = CentralInspectorUserId,
                Region = "Central",
                MaxActiveStores = 6,
                IsActive = true,
                CreatedAt = now
            }
        ];
    }

    private static ConsultantProfile[] BuildConsultantProfiles(DateTime now)
    {
        return
        [
            new ConsultantProfile
            {
                UserId = NorthConsultantUserId,
                Region = "North",
                MaxActiveApplications = 5,
                IsActive = true,
                CreatedAt = now.AddMonths(-12)
            },
            new ConsultantProfile
            {
                UserId = SouthConsultantUserId,
                Region = "South",
                MaxActiveApplications = 5,
                IsActive = true,
                CreatedAt = now.AddMonths(-12)
            },
            new ConsultantProfile
            {
                UserId = CentralConsultantUserId,
                Region = "Central",
                MaxActiveApplications = 5,
                IsActive = true,
                CreatedAt = now.AddMonths(-12)
            }
        ];
    }
}
