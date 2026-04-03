using IAM.Domain.Entities;
using IAM.Domain.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace IAM.Application.Common.Interfaces.Repositories
{
    public interface IAuthRepository
    {
        Task<bool> IsHaveUserByUsername(string username);
        Task<bool> IsHaveUserById(Guid id);
        Task<User?> GetUserByUsernameOrEmail(string username);
        Task<User?> GetUserById(Guid id);
        Task<User?> GetUserBasicByIdAsync(Guid id);
        Task<User?> GetUserByEmail(string email);
        Task<User?> GetUserBasicByEmailAsync(string email);
        Task<List<User>> GetAllUsersAsync();
        Task<List<User>> GetUsersByIdsAsync(IReadOnlyCollection<Guid> userIds, string? role = null);
        Task<List<User>> GetStaffByStoreIdsAsync(List<Guid> storeIds, string? role = null);
        Task<List<User>> GetStaffByFranchiseeAsync(Guid franchiseeId, string? role = null);
        Task<bool> IsUserAssignedToStoreAsync(Guid userId, Guid storeId);
        Task AddUser(User user);
        Task UpdateUser(User user);
        Task AddToken(RefreshToken refreshToken);
        Task UpdateToken(RefreshToken refreshToken);
        Task AddEmailOtpAsync(EmailOtp emailOtp);
        Task<IReadOnlyList<EmailOtp>> GetActiveEmailOtpsAsync(string email, EmailOtpPurpose purpose, DateTime asOfUtc);
        Task<EmailOtp?> GetLatestActiveEmailOtpAsync(string email, EmailOtpPurpose purpose, DateTime asOfUtc);
        Task UpdateEmailOtpAsync(EmailOtp emailOtp);
        Task MarkEmailVerifiedAsync(Guid userId, DateTime verifiedAtUtc);
        Task UpdatePasswordHashAsync(Guid userId, string passwordHash);
        Task RevokeAllRefreshTokensByUserAsync(Guid userId);
        Task UpdateLoginAttemptAsync(Guid userId, int attempts, DateTime? lockoutEnd);
        Task<RefreshToken?> GetRefreshTokenAsync(string token);
        Task RevokeRefreshTokenAsync(string token);
    }
}
