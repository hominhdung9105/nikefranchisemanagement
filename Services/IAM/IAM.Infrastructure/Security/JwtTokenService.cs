using IAM.Application.Interfaces.Security;
using IAM.Domain.Entities;
using IAM.Infrastructure.Options;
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
            var claims = new List<Claim>
            {
                new(JwtRegisteredClaimNames.Sub, user.Id.ToString()),
                new(JwtRegisteredClaimNames.Email, user.Email),
                new(ClaimTypes.NameIdentifier, user.Id.ToString()),
                new(ClaimTypes.Name, user.Username)
            };

            if (user.StaffProfile != null)
            {
                claims.Add(new Claim("storeId", user.StaffProfile.StoreId.ToString()));
            }

            if (user.FranchiseeProfile != null)
            {
                claims.Add(new Claim("franchiseeId", user.FranchiseeProfile.FranchiseeId.ToString()));

                // Emit storeId từ FranchiseeProfile nếu có
                if (user.FranchiseeProfile.StoreId.HasValue)
                {
                    claims.Add(new Claim("storeId", user.FranchiseeProfile.StoreId.Value.ToString()));
                }
            }

            // Add Role Claims
            foreach (var userRole in user.UserRoles)
            {
                claims.Add(new Claim(ClaimTypes.Role, userRole.Role.Name));
            }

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
