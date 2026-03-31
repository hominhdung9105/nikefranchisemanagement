using IAM.Domain.Entities;
using IAM.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IAM.Infrastructure.Persistence
{
    /// <summary>
    /// Seeds a compact demo dataset:
    /// 1 Admin, 3 Consultants (North/South/Central), 1 Customer, 2 Franchisees,
    /// 3 Inspectors (North/South/Central), 1 Manager and 2 Staff
    /// (all under the first franchisee/store for demo data).
    /// </summary>
    public class DataSeeder
    {
        private readonly IAMDbContext _context;

        private static readonly Guid AdminUserId = Guid.Parse("00000000-0000-0000-0000-000000000001");
        private static readonly Guid Franchisee1UserId = Guid.Parse("00000000-0000-0000-0000-000000000002");
        private static readonly Guid ManagerUserId = Guid.Parse("00000000-0000-0000-0000-000000000003");
        private static readonly Guid Staff1UserId = Guid.Parse("00000000-0000-0000-0000-000000000004");
        private static readonly Guid CustomerUserId = Guid.Parse("00000000-0000-0000-0000-000000000005");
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

        private static readonly Guid SharedStoreId = Guid.Parse("30000000-0000-0000-0000-000000000001");
        private static readonly Guid Franchisee2StoreId = Guid.Parse("30000000-0000-0000-0000-000000000002");

        private static readonly Guid[] LegacySeedUserIds = Enumerable.Range(1, 60)
            .Select(i => Guid.Parse($"00000000-0000-0000-0000-{i:D12}"))
            .ToArray();

        private static readonly Guid[] SeedUserIds =
        {
            AdminUserId,
            Franchisee1UserId,
            ManagerUserId,
            Staff1UserId,
            CustomerUserId,
            NorthConsultantUserId,
            Franchisee2UserId,
            Staff2UserId,
            SouthInspectorUserId,
            SouthConsultantUserId,
            CentralConsultantUserId,
            NorthInspectorUserId,
            CentralInspectorUserId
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

        private readonly (string Name, string Description)[] _systemRoles =
        {
            ("Admin", "System administrator with full access"),
            ("Franchisee", "Franchise owner with franchise management access"),
            ("Consultant", "Franchise consultant handling application consultation workflow"),
            ("Inspector", "Store inspector responsible for taking photos and updating store progress"),
            ("Manager", "Store manager with management privileges"),
            ("Staff", "Store staff with limited access"),
            ("Customer", "Regular customer user")
        };

        public DataSeeder(IAMDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            var rolesMap = await EnsureSystemRolesAsync();

            if (await HasCompleteSeedDataAsync())
            {
                return;
            }

            if (await HasCurrentSeedDataAsync())
            {
                await CleanupSeedUsersAsync();
            }
            else if (await HasExistingUserDataAsync())
            {
                return;
            }

            await SeedUsersAsync(rolesMap);
        }

        private async Task<bool> HasExistingUserDataAsync()
        {
            return await _context.Users.AnyAsync()
                || await _context.FranchiseeProfiles.AnyAsync()
                || await _context.StaffProfiles.AnyAsync()
                || await _context.SystemProfiles.AnyAsync();
        }

        private async Task<bool> HasCurrentSeedDataAsync()
        {
            return await _context.Users.AnyAsync(x => SeedUserIds.Contains(x.Id))
                || await _context.SystemProfiles.AnyAsync(x => SystemProfileUserIds.Contains(x.UserId))
                || await _context.FranchiseeProfiles.AnyAsync(x => x.UserId == Franchisee1UserId || x.UserId == Franchisee2UserId)
                || await _context.StaffProfiles.AnyAsync(x =>
                    x.UserId == ManagerUserId
                    || x.UserId == Staff1UserId
                    || x.UserId == Staff2UserId);
        }

        private async Task<bool> HasCompleteSeedDataAsync()
        {
            var seededUserCount = await _context.Users.CountAsync(x => SeedUserIds.Contains(x.Id));
            var systemProfileCount = await _context.SystemProfiles.CountAsync(x => SystemProfileUserIds.Contains(x.UserId));
            var franchiseeProfileCount = await _context.FranchiseeProfiles.CountAsync(x =>
                x.UserId == Franchisee1UserId || x.UserId == Franchisee2UserId);
            var staffProfileCount = await _context.StaffProfiles.CountAsync(x =>
                x.UserId == ManagerUserId
                || x.UserId == Staff1UserId
                || x.UserId == Staff2UserId);

            return seededUserCount == SeedUserIds.Length
                && systemProfileCount == SystemProfileUserIds.Length
                && franchiseeProfileCount == 2
                && staffProfileCount == 3;
        }

        private async Task<Dictionary<string, Guid>> EnsureSystemRolesAsync()
        {
            var rolesMap = new Dictionary<string, Guid>();

            foreach (var (name, description) in _systemRoles)
            {
                var role = await _context.Roles.FirstOrDefaultAsync(r => r.Name == name);
                if (role == null)
                {
                    role = new Role
                    {
                        Id = Guid.NewGuid(),
                        Name = name,
                        Description = description,
                        CreatedAt = DateTime.UtcNow
                    };

                    _context.Roles.Add(role);
                    await _context.SaveChangesAsync();
                }

                rolesMap[name] = role.Id;
            }

            return rolesMap;
        }

        private async Task CleanupSeedUsersAsync()
        {
            var userIdsToCleanup = LegacySeedUserIds
                .Concat(SeedUserIds)
                .Distinct()
                .ToArray();

            var systemProfiles = await _context.SystemProfiles
                .Where(x => userIdsToCleanup.Contains(x.UserId))
                .ToListAsync();
            var franchiseeProfiles = await _context.FranchiseeProfiles
                .Where(x => userIdsToCleanup.Contains(x.UserId))
                .ToListAsync();
            var staffProfiles = await _context.StaffProfiles
                .Where(x => userIdsToCleanup.Contains(x.UserId))
                .ToListAsync();
            var refreshTokens = await _context.RefreshTokens
                .Where(x => userIdsToCleanup.Contains(x.UserId))
                .ToListAsync();
            var userRoles = await _context.UserRoles
                .Where(x => userIdsToCleanup.Contains(x.UserId))
                .ToListAsync();
            var seededUsers = await _context.Users
                .Where(u => userIdsToCleanup.Contains(u.Id))
                .ToListAsync();

            _context.SystemProfiles.RemoveRange(systemProfiles);
            _context.FranchiseeProfiles.RemoveRange(franchiseeProfiles);
            _context.StaffProfiles.RemoveRange(staffProfiles);
            _context.RefreshTokens.RemoveRange(refreshTokens);
            _context.UserRoles.RemoveRange(userRoles);
            _context.Users.RemoveRange(seededUsers);
            await _context.SaveChangesAsync();
        }

        private async Task SeedUsersAsync(Dictionary<string, Guid> rolesMap)
        {
            var passwordHasher = new PasswordHasher<User>();

            var seedUsers = new (User User, string Role)[]
            {
                (CreateUser(AdminUserId, "admin", "admin@nike.local"), "Admin"),
                (CreateUser(NorthConsultantUserId, "consultant.north", "consultant.north@nike.local"), "Consultant"),
                (CreateUser(SouthConsultantUserId, "consultant.south", "consultant.south@nike.local"), "Consultant"),
                (CreateUser(CentralConsultantUserId, "consultant.central", "consultant.central@nike.local"), "Consultant"),
                (CreateUser(CustomerUserId, "customer", "customer@nike.local"), "Customer"),
                (CreateUser(Franchisee1UserId, "daniel.aston", "daniel.aston@nike.local"), "Franchisee"),
                (CreateUser(Franchisee2UserId, "linh.pham", "linh.pham@nike.local"), "Franchisee"),
                (CreateUser(ManagerUserId, "pmh_manager", "manager.pmh@nike.local"), "Manager"),
                (CreateUser(Staff1UserId, "pmh_staff_01", "staff01.pmh@nike.local"), "Staff"),
                (CreateUser(Staff2UserId, "pmh_staff_02", "staff02.pmh@nike.local"), "Staff"),
                (CreateUser(NorthInspectorUserId, "inspector.north", "inspector.north@nike.local"), "Inspector"),
                (CreateUser(SouthInspectorUserId, "inspector.south", "inspector.south@nike.local"), "Inspector"),
                (CreateUser(CentralInspectorUserId, "inspector.central", "inspector.central@nike.local"), "Inspector")
            };

            foreach (var (user, role) in seedUsers)
            {
                user.PasswordHash = passwordHasher.HashPassword(user, "123456");
                user.UserRoles.Add(new UserRole
                {
                    UserId = user.Id,
                    RoleId = rolesMap[role]
                });
            }

            var users = seedUsers.Select(x => x.User).ToList();

            users.Single(u => u.Id == Franchisee1UserId).FranchiseeProfile = new FranchiseeProfile
            {
                UserId = Franchisee1UserId,
                FranchiseeId = Franchisee1Id,
                StoreId = SharedStoreId,
                FullName = "Daniel Aston",
                PhoneNumber = "+84-332-065-097",
                NationalId = "079205123456",
                CreatedAt = DateTime.UtcNow.AddMonths(-6)
            };

            users.Single(u => u.Id == Franchisee2UserId).FranchiseeProfile = new FranchiseeProfile
            {
                UserId = Franchisee2UserId,
                FranchiseeId = Franchisee2Id,
                StoreId = Franchisee2StoreId,
                FullName = "Linh Pham",
                PhoneNumber = "+84-908-112-233",
                NationalId = "079205654321",
                CreatedAt = DateTime.UtcNow.AddMonths(-5)
            };

            users.Single(u => u.Id == ManagerUserId).StaffProfile = CreateStaffProfile(
                ManagerUserId,
                SharedStoreId,
                "Pham Minh Hoang",
                StaffPosition.Manager,
                Franchisee1Id);

            users.Single(u => u.Id == Staff1UserId).StaffProfile = CreateStaffProfile(
                Staff1UserId,
                SharedStoreId,
                "Nguyen Van Binh",
                StaffPosition.Staff,
                Franchisee1Id);

            users.Single(u => u.Id == Staff2UserId).StaffProfile = CreateStaffProfile(
                Staff2UserId,
                SharedStoreId,
                "Tran Quoc An",
                StaffPosition.Staff,
                Franchisee1Id);

            users.Single(u => u.Id == NorthConsultantUserId).SystemProfile = CreateSystemProfile(
                NorthConsultantUserId,
                "Nguyen Bac Son",
                "North");

            users.Single(u => u.Id == SouthConsultantUserId).SystemProfile = CreateSystemProfile(
                SouthConsultantUserId,
                "Tran Nam Khang",
                "South");

            users.Single(u => u.Id == CentralConsultantUserId).SystemProfile = CreateSystemProfile(
                CentralConsultantUserId,
                "Le Trung Kien",
                "Central");

            users.Single(u => u.Id == NorthInspectorUserId).SystemProfile = CreateSystemProfile(
                NorthInspectorUserId,
                "Nguyen Tuan Bac",
                "North");

            users.Single(u => u.Id == SouthInspectorUserId).SystemProfile = CreateSystemProfile(
                SouthInspectorUserId,
                "Pham Gia Minh",
                "South");

            users.Single(u => u.Id == CentralInspectorUserId).SystemProfile = CreateSystemProfile(
                CentralInspectorUserId,
                "Le Quang Trung",
                "Central");

            _context.Users.AddRange(users);
            await _context.SaveChangesAsync();
        }

        private static User CreateUser(Guid id, string username, string email)
        {
            return new User
            {
                Id = id,
                Username = username,
                Email = email,
                Status = UserStatus.Active,
                FailedLoginAttempts = 0,
                CreatedAt = DateTime.UtcNow
            };
        }

        private static StaffProfile CreateStaffProfile(Guid userId, Guid storeId, string fullName, StaffPosition position, Guid assignedBy)
        {
            return new StaffProfile
            {
                UserId = userId,
                StoreId = storeId,
                FullName = fullName,
                Position = position,
                AssignedBy = assignedBy,
                AssignedAt = DateTime.UtcNow.AddMonths(-4)
            };
        }

        private static SystemProfile CreateSystemProfile(Guid userId, string fullName, string preferredRegion)
        {
            return new SystemProfile
            {
                UserId = userId,
                FullName = fullName,
                PreferredRegion = preferredRegion,
                CreatedAt = DateTime.UtcNow.AddMonths(-4)
            };
        }
    }
}
