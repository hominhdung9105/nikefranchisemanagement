using IAM.Application.Common.Interfaces.Security;
using IAM.Domain.Entities;
using IAM.Infrastructure.Settings;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace IAM.Infrastructure.Security
{
    public class JwtTokenService : ITokenService
    {
        private readonly JwtOptions _options;
        private readonly SigningCredentials _signingCredentials;

        public JwtTokenService(IOptions<JwtOptions> options)
        {
            _options = options.Value;

            var rsa = RSA.Create();
            rsa.ImportFromPem(File.ReadAllText(_options.PrivateKeyPath));

            var signingKey = new RsaSecurityKey(rsa)
            {
                KeyId = _options.KeyId
            };

            _signingCredentials = new SigningCredentials(
                signingKey,
                SecurityAlgorithms.RsaSha256
            );
        }

        public string GenerateAccessToken(User user)
        {
            if (user == null) throw new ArgumentNullException(nameof(user));

            // 1. Thêm các claims cơ bản
            var claims = new List<Claim>
            {
                // Sử dụng tên chuỗi trực tiếp để JWT payload đúng chuẩn tên bạn muốn
                new Claim("userId", user.Id.ToString()),
                new Claim("email", user.Email ?? string.Empty),
                new Claim("username", user.Username ?? string.Empty)
            };

            // 2. Xử lý logic trích xuất storeId duy nhất và an toàn
            string storeId = null;
            string franchiseeId = null;

            if (user.StaffProfile != null)
            {
                // Ưu tiên lấy storeId từ StaffProfile
                storeId = user.StaffProfile.StoreId.ToString();
            }
            else if (user.FranchiseeProfile != null && user.FranchiseeProfile.StoreId.HasValue)
            {
                // Nếu không phải Staff, lấy storeId,franchiseeId từ FranchiseeProfile (nếu có)
                storeId = user.FranchiseeProfile.StoreId.Value.ToString();
                franchiseeId = user.FranchiseeProfile.FranchiseeId.ToString();
            }

            // 3. Thêm storeId vào claims nếu tìm thấy
            if (!string.IsNullOrEmpty(storeId))
            {
                claims.Add(new Claim("storeId", storeId));
            }

            if (!string.IsNullOrEmpty(franchiseeId))
            {
                claims.Add(new Claim("franchiseeId", franchiseeId));
            }

            // 4. Thêm roles vào claims
            foreach (var userRole in user.UserRoles)
            {
                claims.Add(new Claim(ClaimTypes.Role, userRole.Role.Name));
            }

            // 5. Khởi tạo và ký Token
            var token = new JwtSecurityToken(
                issuer: _options.Issuer,
                audience: _options.Audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_options.ExpireMinutes),
                signingCredentials: _signingCredentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

    }
}
