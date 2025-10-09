using HRMS_Application.Interfaces.Auth;
using HRMS_Domain.Configuration;
using HRMS_Domain.Utilities.JWT;
using Microsoft.Extensions.Options;
using SendGrid.Helpers.Errors.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Auth
{
    public class UserPermissionValidator : IUserPermissionValidator
    {
        private readonly CurrentUserAccessor _user;
        private readonly PermissionSettings _options;

        public UserPermissionValidator(CurrentUserAccessor user, IOptions<PermissionSettings> options)
        {
            _user = user;
            _options = options.Value;
        }
        public async Task ValidatePermissionAsync(
    int currentUserId,
    int targetUserId,
    string resourceName,
    string action,
    CancellationToken ct = default)
        {

            if (_user.Roles.Contains("Super Admin"))
                return;

            if (await _user.HasPermissionAsync(currentUserId, _options.UserManagement.ViewUsers))
            {
                if (action.Equals("Approve", StringComparison.OrdinalIgnoreCase)
                    && targetUserId == currentUserId)
                {
                    throw new ForbiddenException(
                        $"You are not allowed to {action} your own {resourceName}.");
                }

                if (targetUserId != currentUserId)
                {
                    throw new ForbiddenException(
                        $"You are only allowed to {action} {resourceName} for your own account.");
                }
                return;
            }

            if (await _user.HasPermissionAsync(currentUserId, _options.UserManagement.ManageUsers))
                return;

            throw new ForbiddenException(
                $"You do not have permission to {action} {resourceName}.");
        }

        public async Task ValidateUserManagementAdmin(
    int currentUserId,
    CancellationToken ct = default)
        {

            if (_user.Roles.Contains("Super Admin"))
                return;

            if (await _user.HasPermissionAsync(currentUserId, _options.UserManagement.ManageUsers))
                return;

            throw new ForbiddenException(
                $"You do not have permission to access this resource.");
        }

        public async Task<bool> IsSuperAdmin(
   int currentUserId,
   CancellationToken ct = default)
        {

            if (_user.Roles.Contains("Super Admin"))
                return true;
            else
                return false;
        }
    }
}
