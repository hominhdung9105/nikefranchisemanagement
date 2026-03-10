using IAM.Domain.Entities;
using IAM.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace IAM.Infrastructure.Persistence
{
    /// <summary>
    /// DataSeeder: 6 roles + 60 users (10 per role = 6×10=60 users total)
    /// </summary>
    public class DataSeeder
    {
        private readonly IAMDbContext _context;

        private readonly (string Name, string Description)[] _systemRoles = new[]
        {
            ("Admin", "System administrator with full access"),
            ("Franchisee", "Franchise owner with franchise management access"),
            ("Consultant", "Franchise consultant handling application consultation workflow"),
            ("Manager", "Store manager with management privileges"),
            ("Staff", "Store staff with limited access"),
            ("Customer", "Regular customer user")
        };

        // 1 Admin (fixed)
        private static readonly Guid AdminId = Guid.Parse("00000000-0000-0000-0000-000000000001");

        // 10 Franchisees: 000000000011 → 000000000020
        // 10 Consultants: 000000000021 → 000000000030
        // 10 Managers:    000000000031 → 000000000040
        // 10 Staff:       000000000041 → 000000000050
        // 10 Customers:   000000000051 → 000000000060

        private static readonly (Guid Id, string Role, string Username, string Email)[] _testAccounts;

        static DataSeeder()
        {
            var accounts = new List<(Guid, string, string, string)>
            {
                (Guid.Parse("00000000-0000-0000-0000-000000000001"), "Admin", "test_admin", "admin@test.local"),
                (Guid.Parse("00000000-0000-0000-0000-000000000002"), "Franchisee", "test_franchisee", "franchisee@test.local"),
                (Guid.Parse("00000000-0000-0000-0000-000000000003"), "Manager", "test_manager", "manager@test.local"),
                (Guid.Parse("00000000-0000-0000-0000-000000000004"), "Staff", "test_staff", "staff@test.local"),
                (Guid.Parse("00000000-0000-0000-0000-000000000005"), "Customer", "test_customer", "customer@test.local"),
                (Guid.Parse("00000000-0000-0000-0000-000000000006"), "Consultant", "test_consultant", "consultant@test.local"),
            };

            // 10 Franchisees (IDs 11-20)
            for (int i = 1; i <= 10; i++)
                accounts.Add((Guid.Parse($"00000000-0000-0000-0000-{(10 + i):D12}"), "Franchisee", $"franchisee_{i:D2}", $"franchisee{i:D2}@nike.vn"));

            // 10 Consultants (IDs 21-30)
            for (int i = 1; i <= 10; i++)
                accounts.Add((Guid.Parse($"00000000-0000-0000-0000-{(20 + i):D12}"), "Consultant", $"consultant_{i:D2}", $"consultant{i:D2}@nike.vn"));

            // 10 Managers (IDs 31-40)
            for (int i = 1; i <= 10; i++)
                accounts.Add((Guid.Parse($"00000000-0000-0000-0000-{(30 + i):D12}"), "Manager", $"manager_{i:D2}", $"manager{i:D2}@nike.vn"));

            // 10 Staff (IDs 41-50)
            for (int i = 1; i <= 10; i++)
                accounts.Add((Guid.Parse($"00000000-0000-0000-0000-{(40 + i):D12}"), "Staff", $"staff_{i:D2}", $"staff{i:D2}@nike.vn"));

            // 10 Customers (IDs 51-60)
            for (int i = 1; i <= 10; i++)
                accounts.Add((Guid.Parse($"00000000-0000-0000-0000-{(50 + i):D12}"), "Customer", $"customer_{i:D2}", $"customer{i:D2}@gmail.com"));

            _testAccounts = accounts.ToArray();
        }

        public DataSeeder(IAMDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            var rolesMap = await EnsureSystemRolesAsync();
            await SeedTestAccountsAsync(rolesMap);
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

        private async Task SeedTestAccountsAsync(Dictionary<string, Guid> rolesMap)
        {
            var passwordHasher = new PasswordHasher<User>();

            foreach (var account in _testAccounts)
            {
                var existingUser = await _context.Users
                    .Include(u => u.UserRoles)
                    .FirstOrDefaultAsync(u => u.Id == account.Id);

                if (existingUser != null)
                {
                    if (existingUser.UserRoles.Any())
                        _context.UserRoles.RemoveRange(existingUser.UserRoles);
                    _context.Users.Remove(existingUser);
                    await _context.SaveChangesAsync();
                }

                var newUser = new User
                {
                    Id = account.Id,
                    Username = account.Username,
                    Email = account.Email,
                    Status = UserStatus.Active,
                    CreatedAt = DateTime.UtcNow,
                    FailedLoginAttempts = 0
                };

                newUser.PasswordHash = passwordHasher.HashPassword(newUser, "123456");

                if (rolesMap.TryGetValue(account.Role, out var roleId))
                    newUser.UserRoles.Add(new UserRole { UserId = newUser.Id, RoleId = roleId });

                _context.Users.Add(newUser);
            }

            await _context.SaveChangesAsync();
        }
    }
}
