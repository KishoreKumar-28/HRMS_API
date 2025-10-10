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
    }
}
