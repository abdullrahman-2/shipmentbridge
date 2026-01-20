
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;

namespace BussinesLayer.Services
{
    public class AccessTokenService
    {
        private readonly string _secretKey;
        private readonly int _accessTokenExpiryMinutes;
        private readonly string _issuer;
        private readonly string _audience;

        public AccessTokenService(IConfiguration configuration)
        {
            var jwtSettings = configuration.GetSection("JwtSettings");
            _secretKey = jwtSettings["Secret"] ?? throw new InvalidOperationException("JWT Secret key is not configured in appsettings.json.");
            _accessTokenExpiryMinutes = int.Parse(jwtSettings["AccessTokenExpirationMinutes"] ?? "60");
            _issuer = jwtSettings["Issuer"] ?? string.Empty;
            _audience = jwtSettings["Audience"] ?? string.Empty;
        }

        public string GenerateAccessToken(IEnumerable<Claim> claims)
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_secretKey));

            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256Signature);

            var token = new JwtSecurityToken(
                issuer: _issuer,
                audience: _audience,
                claims: claims,
                expires: DateTime.UtcNow.AddMinutes(_accessTokenExpiryMinutes),
                signingCredentials: credentials
            );

            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        public string GenerateRefreshToken()
        {
            var randomNumber = new byte[32];

            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(randomNumber);
            }

            return Convert.ToBase64String(randomNumber);
        }
    }
}