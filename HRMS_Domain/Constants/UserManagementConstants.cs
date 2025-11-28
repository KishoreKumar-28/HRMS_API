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

    public static class UserManagementPermissionConstants
    {
        public const string HR = "usermanagement.users.hr.manage";
        public const string SELF = "usermanagement.users.view.own";
       
    }
    public static class StatusConstants
    {
        public const string Pending = "Pending";
        public const string Approved = "Approved";
        public const string Rejected = "Rejected";
        public const string Initiate = "Initiate";
        public const string Selected = "Selected";
        public const string OnHold = "OnHold";
        public const string Completed = "Completed";
        public const string Closed = "Closed";
        public const string PendingWithManager = "Pending with Manager";
        public const string RejectedByManager = "Rejected by Manager";
        public const string PendingDeptHead = "Pending Dept Head";
        public const string PendingHR = "Pending HR";
        public const string PendingFinance = "Pending Finance";
        public const string Provided = "Provided";
        public const string Released = "Released";
        public const string Accepted = "Accepted";

    }

    public static class UserOnboardingConstants
    {
        public const string TempUser = "TempUser";
    }

    public static class DocumentTypeConstants
    {
        public const string Preoffer = "Pre-offer";
        public const string Postoffer = "Post-offer";
       
    }
}
