using IAM.Application.Common.Interfaces.Repositories;
using IAM.Domain.Entities;
using IAM.Domain.Enums;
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
                .FirstOrDefaultAsync(e => e.Email == username || e.Username == username);
        }

        public async Task<User?> GetUserById(Guid id)
        {
            return await _context.Users
                .Include(e => e.RefreshTokens)
                .Include(e => e.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<User?> GetUserBasicByIdAsync(Guid id)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Id == id);
        }

        public async Task<User?> GetUserByEmail(string email)
        {
            return await _context.Users
                .Include(e => e.RefreshTokens)
                .Include(e => e.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .FirstOrDefaultAsync(e => e.Email == email);
        }

        public async Task<User?> GetUserBasicByEmailAsync(string email)
        {
            return await _context.Users
                .AsNoTracking()
                .FirstOrDefaultAsync(e => e.Email == email);
        }

        public async Task<List<User>> GetAllUsersAsync()
        {
            return await _context.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .ToListAsync();
        }

        public async Task<List<User>> GetUsersByIdsAsync(IReadOnlyCollection<Guid> userIds, string? role = null)
        {
            if (userIds.Count == 0)
                return new List<User>();

            var query = _context.Users
                .Include(u => u.UserRoles)
                    .ThenInclude(ur => ur.Role)
                .Where(u => userIds.Contains(u.Id));

            if (!string.IsNullOrWhiteSpace(role))
                query = query.Where(u => u.UserRoles.Any(ur => ur.Role.Name == role));

            return await query.ToListAsync();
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

        public async Task<bool> IsUserAssignedToStoreAsync(Guid userId, Guid storeId)
        {
            return await _context.Users.AnyAsync(u =>
                u.Id == userId &&
                u.StaffProfile != null &&
                u.StaffProfile.StoreId == storeId);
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

        public async Task AddEmailOtpAsync(EmailOtp emailOtp)
        {
            await _context.EmailOtps.AddAsync(emailOtp);
        }

        public async Task<IReadOnlyList<EmailOtp>> GetActiveEmailOtpsAsync(string email, EmailOtpPurpose purpose, DateTime asOfUtc)
        {
            return await _context.EmailOtps
                .Where(x => x.Email == email
                    && x.Purpose == purpose
                    && x.UsedAt == null
                    && x.InvalidatedAt == null
                    && x.ExpiresAt > asOfUtc)
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync();
        }

        public async Task<EmailOtp?> GetLatestActiveEmailOtpAsync(string email, EmailOtpPurpose purpose, DateTime asOfUtc)
        {
            return await _context.EmailOtps
                .OrderByDescending(x => x.CreatedAt)
                .FirstOrDefaultAsync(x => x.Email == email
                    && x.Purpose == purpose
                    && x.UsedAt == null
                    && x.InvalidatedAt == null
                    && x.ExpiresAt > asOfUtc);
        }

        public async Task UpdateEmailOtpAsync(EmailOtp emailOtp)
        {
            _context.EmailOtps.Update(emailOtp);
            await Task.CompletedTask;
        }

        public async Task MarkEmailVerifiedAsync(Guid userId, DateTime verifiedAtUtc)
        {
            var user = await _context.Users.FirstOrDefaultAsync(x => x.Id == userId);
            if (user == null)
            {
                return;
            }

            user.IsEmailVerified = true;
            user.EmailVerifiedAt = verifiedAtUtc;
            user.UpdatedAt = verifiedAtUtc;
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
