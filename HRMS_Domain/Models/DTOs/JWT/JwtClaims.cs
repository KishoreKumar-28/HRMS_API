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
        public const string EmpCode = "empcode";
        public const string UserProfileUrl = "uprofurl";
        public const string TenantId = "tid";
        public const string Email = "email";
        public const string RoleId = "roleid";
        public const string RoleName = "rolename";
        public const string CompanyId = "companyid";
        public const string CompanyName = "companyname";
        public const string BranchId = "branchid";
        public const string BranchName = "branchname";
        public const string DepartmentId = "deptid";
        public const string DesignationId = "desigid";
        public const string ReportingToId = "reportingto";
        public const string Permission = "permission";
        public const string EmployeeType = "empType";
        public const string EmpTypeId = "empTypeId";
    }
}
