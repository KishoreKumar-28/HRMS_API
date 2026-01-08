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
            if (!string.IsNullOrEmpty(leavePolicyDto.CarryForwardType))
                leavePolicyDto.CarryForwardType = leavePolicyDto.CarryForwardType.Trim();

            if (!string.IsNullOrEmpty(leavePolicyDto.ExpiryType))
                leavePolicyDto.ExpiryType = leavePolicyDto.ExpiryType.Trim();

            // Standardize gender values if specified
            if (!string.IsNullOrEmpty(leavePolicyDto.Gender) && string.IsNullOrWhiteSpace(leavePolicyDto.Gender))
            {
                leavePolicyDto.Gender = leavePolicyDto.Gender.Trim();
                // Ensure proper casing for gender (first letter capital, rest lowercase)
                leavePolicyDto.Gender = char.ToUpper(leavePolicyDto.Gender[0]) +
                                      (leavePolicyDto.Gender.Length > 1 ? leavePolicyDto.Gender.Substring(1).ToLower() : "");
            }
            else
            {
                leavePolicyDto.Gender = null;
            }
        }

        public static void SanitizeMaritalStatusDto(MaritalStatusMasterDto maritalStatusDto)
        {
            if (maritalStatusDto == null) return;
            maritalStatusDto.MaritalStatusName = maritalStatusDto.MaritalStatusName?.Trim() ?? string.Empty;
        }
    }
}
