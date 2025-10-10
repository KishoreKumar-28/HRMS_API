using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.DTOs.Masters;
using System.Text.RegularExpressions;


namespace HRMS_Domain.Utilities.Data
{
    public static class DataHelper
    {
        public static void SanitizeLeaveTypeDto(LeaveTypeDto leaveTypeDto)
        {
            if (leaveTypeDto == null) return;
            leaveTypeDto.LeaveTypeName = leaveTypeDto.LeaveTypeName.Trim();
            leaveTypeDto.ShortCode = leaveTypeDto.ShortCode.Trim().ToUpper();
        }
        
        public static void SanitizeEmployeeTypeDto(EmployeeTypeDto employeeTypeDto)
        {
            if (employeeTypeDto == null) return;
            employeeTypeDto.EmpTypeName = employeeTypeDto.EmpTypeName?.Trim() ?? string.Empty;
        }

        public static void SanitizeLeavePolicyDto(LeavePolicyDto leavePolicyDto)
        {
            if (leavePolicyDto == null) return;

            // Trim all string fields
            if (!string.IsNullOrEmpty(leavePolicyDto.Gender))
                leavePolicyDto.Gender = leavePolicyDto.Gender.Trim();

            if (!string.IsNullOrEmpty(leavePolicyDto.MaritalStatus))
                leavePolicyDto.MaritalStatus = leavePolicyDto.MaritalStatus.Trim();

            if (!string.IsNullOrEmpty(leavePolicyDto.CarryForwardType))
                leavePolicyDto.CarryForwardType = leavePolicyDto.CarryForwardType.Trim();

            if (!string.IsNullOrEmpty(leavePolicyDto.ExpiryType))
                leavePolicyDto.ExpiryType = leavePolicyDto.ExpiryType.Trim();

            // Standardize gender values if specified
            if (!string.IsNullOrEmpty(leavePolicyDto.Gender))
            {
                // Ensure proper casing for gender (first letter capital, rest lowercase)
                leavePolicyDto.Gender = char.ToUpper(leavePolicyDto.Gender[0]) +
                                      (leavePolicyDto.Gender.Length > 1 ? leavePolicyDto.Gender.Substring(1).ToLower() : "");
            }

            // Standardize marital status values if specified
            if (!string.IsNullOrEmpty(leavePolicyDto.MaritalStatus))
            {
                // Ensure proper casing for marital status (first letter capital, rest lowercase)
                leavePolicyDto.MaritalStatus = char.ToUpper(leavePolicyDto.MaritalStatus[0]) +
                                             (leavePolicyDto.MaritalStatus.Length > 1 ? leavePolicyDto.MaritalStatus.Substring(1).ToLower() : "");
            }
        }
    }
}
