using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Domain.Constants
{
    public static class UserManagementRoleConstants
    {
        public static readonly string[] UserCreateAllowedRoles = { "HR", "VP HR", "HR Manager", "Super Admin" };
    }
    public static class ManagementRoleConstants
    {
        public const string MDRole = "Managing Director";
        public const string DirectorRole = "Director";
        public const string CEORole = "CEO";     
    }
    public static class RoleConstants
    {
        public const string HRManager = "HR Manager";
    }
    public static class UserManagementPermissionConstants
    {
        public const string HR = "usermanagement.users.hr.manage";
        public const string SELF = "usermanagement.users.view.own";
       
    }
}
