using HRMS_Domain.Models.DTOs.JWT;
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

namespace HRMS_Domain.Utilities.Security
{
    public interface IJwtService
    {
        (string token, DateTimeOffset expiresAt) CreateAccessToken(JwtIdentity identity, IEnumerable<Claim>? extraClaims = null);
        string CreateRefreshToken();
        TokenValidationParameters BuildValidationParameters();
    }

}
