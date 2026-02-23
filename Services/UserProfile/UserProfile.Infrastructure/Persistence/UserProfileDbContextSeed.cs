using Microsoft.EntityFrameworkCore;
using UserProfile.Domain.Entities;
using UserProfile.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace UserProfile.Infrastructure.Persistence
{
    public class UserProfileDbContextSeed
    {
        private readonly UserProfileDbContext _context;

        // Test profiles linked to IAM test accounts
        private readonly (Guid UserId, string Username, string FullName, UserCategory Category)[] _testProfiles = new[]
        {
            // These UserIds should match the test accounts in IAM.DataSeeder
            // For demo purposes, using fixed GUIDs that need to be coordinated with IAM service
            (Guid.Parse("00000000-0000-0000-0000-000000000001"), "test_admin", "Admin Test", UserCategory.Staff),
            (Guid.Parse("00000000-0000-0000-0000-000000000002"), "test_manager", "Manager Test", UserCategory.Staff),
            (Guid.Parse("00000000-0000-0000-0000-000000000003"), "test_staff", "Staff Test", UserCategory.Staff)
        };

        public UserProfileDbContextSeed(UserProfileDbContext context)
        {
            _context = context;
        }

        public async Task SeedAsync()
        {
            foreach (var profile in _testProfiles)
            {
                // Clean up existing profile if any
                var existingProfile = await _context.UserProfiles
                    .Include(p => p.StaffProfile)
                    .Include(p => p.CustomerProfile)
                    .Include(p => p.Addresses)
                    .FirstOrDefaultAsync(p => p.UserId == profile.UserId);

                if (existingProfile != null)
                {
                    if (existingProfile.StaffProfile != null)
                        _context.StaffProfiles.Remove(existingProfile.StaffProfile);
                    if (existingProfile.CustomerProfile != null)
                        _context.CustomerProfiles.Remove(existingProfile.CustomerProfile);
                    if (existingProfile.Addresses.Any())
                        _context.Addresses.RemoveRange(existingProfile.Addresses);

                    _context.UserProfiles.Remove(existingProfile);
                    await _context.SaveChangesAsync();
                }

                // Create new profile
                var newProfile = new Profile
                {
                    UserId = profile.UserId,
                    FullName = profile.FullName,
                    PhoneNumber = "+84-123-456-789",
                    UserCategory = profile.Category,
                    Status = ProfileStatus.Active,
                    CreatedAt = DateTime.UtcNow
                };

                _context.UserProfiles.Add(newProfile);
                await _context.SaveChangesAsync();

                // Add category-specific profile data
                if (profile.Category == UserCategory.Staff)
                {
                    var staffProfile = new StaffProfile
                    {
                        UserId = profile.UserId,
                        StoreId = Guid.NewGuid(), // Reference to Inventory.Store (demo)
                        Position = profile.Username.Contains("admin") ? StaffPosition.StoreManager : StaffPosition.SaleStaff,
                        AssignedAt = DateTime.UtcNow
                    };
                    _context.StaffProfiles.Add(staffProfile);
                }

                // Add default address
                var address = new Address
                {
                    Id = Guid.NewGuid(),
                    UserId = profile.UserId,
                    Label = "Home",
                    AddressLine = "123 Test Street",
                    District = "District 1",
                    City = "Ho Chi Minh City",
                    Province = "Ho Chi Minh",
                    Country = "VN",
                    IsDefault = true,
                    CreatedAt = DateTime.UtcNow
                };
                _context.Addresses.Add(address);
            }

            await _context.SaveChangesAsync();
        }
    }
}
