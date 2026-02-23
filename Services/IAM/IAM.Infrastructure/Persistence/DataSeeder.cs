using IAM.Domain.Entities;
using IAM.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace IAM.Infrastructure.Persistence
{
    public class DataSeeder
    {
        private readonly IAMDbContext _context;

        // Predefined test accounts with fixed GUIDs for cross-service reference
        private readonly (Guid Id, string Role, string Username, string Email, string Password)[] _testAccounts = new[]
        {
            (Guid.Parse("00000000-0000-0000-0000-000000000001"), "Admin", "test_admin", "admin@test.local", "123456"),
            (Guid.Parse("00000000-0000-0000-0000-000000000002"), "Manager", "test_manager", "manager@test.local", "123456"),
            (Guid.Parse("00000000-0000-0000-0000-000000000003"), "Staff", "test_staff", "staff@test.local", "123456")
        };

        public DataSeeder(IAMDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            // 1. Ensure Roles exist
            var rolesMap = await EnsureRolesAsync();

            var passwordHasher = new PasswordHasher<User>();

            foreach (var account in _testAccounts)
            {
                // Clean up existing user if any (to ensure fresh state)
                var existingUser = await _context.Users
                    .Include(u => u.UserRoles)
                    .FirstOrDefaultAsync(u => u.Username == account.Username || u.Email == account.Email);

                if (existingUser != null)
                {
                    // Remove UserRoles first to avoid FK constraint issues
                    if (existingUser.UserRoles.Any())
                    {
                        _context.UserRoles.RemoveRange(existingUser.UserRoles);
                    }
                    _context.Users.Remove(existingUser);
                    await _context.SaveChangesAsync();
                }

                // Create new user
                var newUser = new User
                {
                    Id = account.Id,  // Use fixed GUID
                    Username = account.Username,
                    Email = account.Email,
                    Status = UserStatus.Active,
                    EmailOtpVerified = true,
                    CreatedAt = DateTime.UtcNow,
                    FailedLoginAttempts = 0
                };

                newUser.PasswordHash = passwordHasher.HashPassword(newUser, account.Password);

                // Assign Role
                if (rolesMap.TryGetValue(account.Role, out var roleId))
                {
                    newUser.UserRoles.Add(new UserRole { UserId = newUser.Id, RoleId = roleId });
                }

                _context.Users.Add(newUser);
            }

            await _context.SaveChangesAsync();
        }

        private async Task<Dictionary<string, Guid>> EnsureRolesAsync()
        {
            var roles = new Dictionary<string, Guid>();
            var requiredRoles = _testAccounts.Select(x => x.Role).Distinct();

            foreach (var roleName in requiredRoles)
            {
                var role = await _context.Roles.FirstOrDefaultAsync(r => r.Name == roleName);
                if (role == null)
                {
                    role = new Role
                    {
                        Id = Guid.NewGuid(),
                        Name = roleName,
                        CreatedAt = DateTime.UtcNow
                    };
                    _context.Roles.Add(role);
                    await _context.SaveChangesAsync();
                }
                roles[roleName] = role.Id;
            }
            return roles;
        }
    }
}
