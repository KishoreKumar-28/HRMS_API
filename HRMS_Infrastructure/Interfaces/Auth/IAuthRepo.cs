using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Auth
{
    public interface IAuthRepo
    {
        Task<User?> FindByUserOrEmailAsync(string userOrEmail, CancellationToken ct = default);
        Task<string?> GetRoleNameAsync(short? roleId, CancellationToken ct = default);
    }
}
