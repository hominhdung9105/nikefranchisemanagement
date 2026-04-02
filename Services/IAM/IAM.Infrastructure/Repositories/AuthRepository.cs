using IAM.Application.Common.Interfaces.Repositories;
using IAM.Domain.Entities;
using IAM.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;
using System;
using System.Collections.Generic;
using System.Text;

namespace IAM.Infrastructure.Repositories
{
    public class AuthRepository : IAuthRepository
    {
        private readonly IAMDbContext _context;
        public AuthRepository(IAMDbContext context)
        {
            _context = context;
        }

        public async Task<bool> IsHaveUserByUsername(string username)
        {
            return await _context.Users.AnyAsync(e => e.Email == username || e.Username == username);
        }

        public async Task<bool> IsHaveUserById(Guid id)
        {
            return await _context.Users.AnyAsync(e => e.Id == id);
        }

        public async Task<User?> GetUserByUsernameOrEmail(string username)
        {
            return await _context.Users
                .Include(e => e.RefreshTokens)
                .Include(e => e.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .Include(e => e.StaffProfile)
                .Include(e => e.FranchiseeProfile)
                .Include(e => e.SystemProfile)
                .FirstOrDefaultAsync(e => e.Email == username || e.Username == username);
        }

        public async Task<User?> GetUserById(Guid id)
        {
            return await _context.Users
                .Include(e => e.RefreshTokens)
                .Include(e => e.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .Include(e => e.StaffProfile)
                .Include(e => e.FranchiseeProfile)
                .Include(e => e.SystemProfile)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<User?> GetUserByEmail(string email)
        {
            return await _context.Users
                .Include(e => e.RefreshTokens)
                .Include(e => e.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .Include(e => e.StaffProfile)
                .Include(e => e.FranchiseeProfile)
                .Include(e => e.SystemProfile)
                .FirstOrDefaultAsync(e => e.Email == email);
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _context.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .Include(u => u.StaffProfile)
                .Include(u => u.FranchiseeProfile)
                .Include(u => u.SystemProfile)
                .ToListAsync();
        }

        public async Task<List<User>> GetStaffByStoreIdsAsync(List<Guid> storeIds, string? role = null)
        {
            var query = _context.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .Include(u => u.StaffProfile)
                .Where(u => u.StaffProfile != null && storeIds.Contains(u.StaffProfile.StoreId));

            if (!string.IsNullOrWhiteSpace(role))
                query = query.Where(u => u.UserRoles.Any(ur => ur.Role.Name == role));

            return await query.ToListAsync();
        }

        public async Task<List<User>> GetStaffByFranchiseeAsync(Guid franchiseeId, string? role = null)
        {
            var query = _context.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .Include(u => u.StaffProfile)
                .Where(u => u.StaffProfile != null && u.StaffProfile.AssignedBy == franchiseeId);

            if (!string.IsNullOrWhiteSpace(role))
                query = query.Where(u => u.UserRoles.Any(ur => ur.Role.Name == role));

            return await query.ToListAsync();
        }

        public async Task AddUser(User user)
        {
            await _context.Users.AddAsync(user);
        }

        public async Task UpdateUser(User user)
        {
            _context.Users.Update(user);
            await Task.CompletedTask;
        }

        public async Task AddToken(RefreshToken refreshToken)
        {
            await _context.RefreshTokens.AddAsync(refreshToken);
        }
        public async Task UpdateToken(RefreshToken refreshToken)
        {
            await Task.CompletedTask;
        }

        public async Task UpdatePasswordHashAsync(Guid userId, string passwordHash)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == userId);
            if (user == null)
            {
                return;
            }

            user.PasswordHash = passwordHash;
        }

        public async Task RevokeAllRefreshTokensByUserAsync(Guid userId)
        {
            var tokens = await _context.RefreshTokens
                .Where(x => x.UserId == userId && !x.IsRevoked)
                .ToListAsync();

            foreach (var token in tokens)
            {
                token.IsRevoked = true;
            }
        }

        public async Task UpdateLoginAttemptAsync(Guid userId, int attempts, DateTime? lockoutEnd)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == userId);
            if (user == null)
            {
                return;
            }

            user.FailedLoginAttempts = attempts;
            user.LockoutEnd = lockoutEnd;
        }

        public async Task<RefreshToken?> GetRefreshTokenAsync(string token)
        {
            return await _context.RefreshTokens
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.Token == token);
        }

        public async Task RevokeRefreshTokenAsync(string token)
        {
            var refreshToken = await _context.RefreshTokens
                .FirstOrDefaultAsync(x => x.Token == token);

            if (refreshToken == null)
            {
                return;
            }

            refreshToken.IsRevoked = true;
        }
    }
}
