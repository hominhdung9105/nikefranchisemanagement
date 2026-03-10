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

        // 🔒 SYSTEM ROLES - Fixed roles for the system (PERMANENT)
        private readonly (string Name, string Description)[] _systemRoles = new[]
        {
            ("Admin", "System administrator with full access"),
            ("Franchisee", "Franchise owner with franchise management access"),
            ("Consultant", "Franchise consultant handling application consultation workflow"),
            ("Manager", "Store manager with management privileges"),
            ("Staff", "Store staff with limited access"),
            ("Customer", "Regular customer user")
        };

        // 🧪 TEST ACCOUNTS - Sample data for development (RESET on each run)
        private readonly (Guid Id, string Role, string Username, string Email, string Password)[] _testAccounts = new[]
        {
            (Guid.Parse("00000000-0000-0000-0000-000000000001"), "Admin", "test_admin", "admin@test.local", "123456"),
            (Guid.Parse("00000000-0000-0000-0000-000000000002"), "Franchisee", "test_franchisee", "franchisee@test.local", "123456"),
            (Guid.Parse("00000000-0000-0000-0000-000000000003"), "Manager", "test_manager", "manager@test.local", "123456"),
            (Guid.Parse("00000000-0000-0000-0000-000000000004"), "Staff", "test_staff", "staff@test.local", "123456"),
            (Guid.Parse("00000000-0000-0000-0000-000000000005"), "Customer", "test_customer", "customer@test.local", "123456"),
            (Guid.Parse("00000000-0000-0000-0000-000000000006"), "Consultant", "test_consultant", "consultant@test.local", "123456")
        };

        public DataSeeder(IAMDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            // 1. ? Ensure System Roles exist (PERMANENT - never delete)
            var rolesMap = await EnsureSystemRolesAsync();

            // 2. ? Reset and recreate test accounts (TEMPORARY - reset each run)
            await SeedTestAccountsAsync(rolesMap);
        }

        /// <summary>
        /// Ensures system roles exist in database. Creates only if not exists.
        /// These roles are PERMANENT and should never be deleted.
        /// </summary>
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

        /// <summary>
        /// Seeds test accounts for development.
        /// DELETES and RECREATES accounts on each run to ensure clean state.
        /// </summary>
        private async Task SeedTestAccountsAsync(Dictionary<string, Guid> rolesMap)
        {
            var passwordHasher = new PasswordHasher<User>();

            foreach (var account in _testAccounts)
            {
                // ? Clean up existing test user (by fixed GUID)
                var existingUser = await _context.Users
                    .Include(u => u.UserRoles)
                    .FirstOrDefaultAsync(u => u.Id == account.Id);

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

                // ? Create fresh test user
                var newUser = new User
                {
                    Id = account.Id,  // Use fixed GUID
                    Username = account.Username,
                    Email = account.Email,
                    Status = UserStatus.Active,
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
    }
}
