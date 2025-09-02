using HRMS_Domain.Models.DTOs.JWT;
using HRMS_Domain.Utilities.Security;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Utilities.JWT
{
    public sealed class JwtService : IJwtService
    {
        private readonly JwtOptions _opt;
        private readonly SigningCredentials _creds;

        public JwtService(IOptions<JwtOptions> options)
        {
            _opt = options.Value;
            var keyBytes = Encoding.UTF8.GetBytes(_opt.SigningKey ?? "");
            if (keyBytes.Length < 32) throw new InvalidOperationException("JwtOptions.SigningKey must be at least 32 chars.");
            _creds = new SigningCredentials(new SymmetricSecurityKey(keyBytes), SecurityAlgorithms.HmacSha256);
        }

        public (string token, DateTimeOffset expiresAt) CreateAccessToken(JwtIdentity identity, IEnumerable<Claim>? extraClaims = null)
        {
            var now = DateTimeOffset.UtcNow;
            var expires = now.AddMinutes(_opt.AccessTokenMinutes);

            var claims = identity.ToClaims().ToList();
            if (extraClaims is not null) claims.AddRange(extraClaims);

            var jwt = new JwtSecurityToken(
                issuer: _opt.Issuer,
                audience: _opt.Audience,
                claims: claims,
                notBefore: now.UtcDateTime,
                expires: expires.UtcDateTime,
                signingCredentials: _creds);

            var token = new JwtSecurityTokenHandler().WriteToken(jwt);
            return (token, expires);
        }

        public string CreateRefreshToken()
        {
            var bytes = RandomNumberGenerator.GetBytes(64);
            return Base64UrlEncoder.Encode(bytes);
        }

        public TokenValidationParameters BuildValidationParameters()
        {
            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_opt.SigningKey));
            return new()
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = key,
                ValidateIssuer = _opt.ValidateIssuer,
                ValidIssuer = _opt.Issuer,
                ValidateAudience = _opt.ValidateAudience,
                ValidAudience = _opt.Audience,
                ValidateLifetime = true,
                ClockSkew = TimeSpan.FromSeconds(_opt.ClockSkewSeconds)
            };
        }
    }

}
