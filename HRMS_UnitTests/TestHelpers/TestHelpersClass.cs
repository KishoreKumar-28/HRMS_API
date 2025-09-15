using HRMS_Domain.Models.DTOs.JWT;
using HRMS_Domain.Utilities.JWT;
using Microsoft.AspNetCore.Http;
using System.Security.Claims;

namespace HRMS_UnitTests.TestHelpers
{
    public class FakeHttpContextAccessor : IHttpContextAccessor
    {
        public HttpContext? HttpContext { get; set; }

        public FakeHttpContextAccessor(int userId = 999, string userName = "TestUser", string role = "Admin")
        {
            var claims = new List<Claim>
            {
                new Claim(JwtClaims.UserId, userId.ToString()),
                new Claim(JwtClaims.UserName, userName),
                new Claim(ClaimTypes.Role, role)
            };

            var identity = new ClaimsIdentity(claims, "TestAuth");
            HttpContext = new DefaultHttpContext
            {
                User = new ClaimsPrincipal(identity)
            };
        }
    }
}
