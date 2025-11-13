using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Permissions
{
    public interface IUserPermissionValidator
    {
        Task ValidatePermissionAsync(int currentUserId, int targetUserId, string resourceName, string action, CancellationToken ct = default);
        Task ValidateUserManagementAdmin(
    int currentUserId,
    CancellationToken ct = default);
        Task<bool> IsSuperAdmin(
   int currentUserId,
   CancellationToken ct = default);
    }
}
