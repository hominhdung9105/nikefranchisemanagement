using IAM.Domain.Entities;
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
        Task<User?> GetUserByEmail(string email);
        Task<List<User>> GetAllUsersAsync();
        Task<List<User>> GetStaffByStoreIdsAsync(List<Guid> storeIds, string? role = null);
        Task<List<User>> GetStaffByFranchiseeAsync(Guid franchiseeId, string? role = null);
        Task AddUser(User user);
        Task UpdateUser(User user);
        Task AddToken(RefreshToken refreshToken);
        Task UpdateToken(RefreshToken refreshToken);
        Task UpdatePasswordHashAsync(Guid userId, string passwordHash);
        Task RevokeAllRefreshTokensByUserAsync(Guid userId);
        Task UpdateLoginAttemptAsync(Guid userId, int attempts, DateTime? lockoutEnd);
        Task<RefreshToken?> GetRefreshTokenAsync(string token);
        Task RevokeRefreshTokenAsync(string token);
    }
}
