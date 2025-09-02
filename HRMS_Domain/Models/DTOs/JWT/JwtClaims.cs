using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Models.DTOs.JWT
{
    public static class JwtClaims
    {
        public const string UserId = "uid";
        public const string UserName = "uname";
        public const string TenantId = "tid";
    }
}
