using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Claims;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.JWT
{
    public sealed class JwtOptions
    {
        public const string SectionName = "Jwt";

        public string Issuer { get; set; } = "hrms.auth";
        public string Audience { get; set; } = "hrms.api";
        public string SigningKey { get; set; } = "";   // >= 32 chars
        public int AccessTokenMinutes { get; set; } = 60;
        public int RefreshTokenDays { get; set; } = 7;

        public bool ValidateIssuer { get; set; } = true;
        public bool ValidateAudience { get; set; } = true;
        public int ClockSkewSeconds { get; set; } = 0;
    }
}
