using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Auth;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.UserManagement
{
    public sealed class AuthRepo : IAuthRepo
    {
        private readonly HRMSDbContext _db;
        public AuthRepo(HRMSDbContext db) => _db = db;

        public Task<User?> FindByUserOrEmailAsync(string userOrEmail, CancellationToken ct = default)
            => _db.Users.AsNoTracking()
                .FirstOrDefaultAsync(u =>
                    u.IsActive == true &&
                    (u.UserName == userOrEmail || u.Email == userOrEmail || u.EmployeeCode == userOrEmail), ct);

        public async Task<string?> GetRoleNameAsync(short? roleId, CancellationToken ct = default)
        {
            if (roleId is null) return null;
            // NOTE: property is Role1 mapped to column "Role"
            return await _db.Roles.AsNoTracking()
                .Where(r => r.RoleId == roleId)
                .Select(r => r.RoleName)
                .FirstOrDefaultAsync(ct);
        }
    }
}
