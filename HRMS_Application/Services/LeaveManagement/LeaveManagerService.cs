using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.Request;

namespace HRMS_Application.Services.LeaveManagement
{
    public class LeaveManagerService : ILeaveManagerService
    {
        private readonly IUserManagementService _userManagementService;
        private readonly ILeavePolicyService _leavePolicyService;
        private readonly ILeaveEntitlementService _leaveEntitlementService;
        public LeaveManagerService(HRMSDbContext context, IUserManagementService userManagementService, ILeavePolicyService leavePolicyService, ILeaveEntitlementService leaveEntitlementService)
        {
            _userManagementService = userManagementService;
            _leavePolicyService = leavePolicyService;
            _leaveEntitlementService = leaveEntitlementService;
        }

        public async Task<List<LeaveEntitlementDto>> CreditEmployeeLeave(CreditLeaveRequest creditLeaveRequest)
        {
            // 1. Fetch employee details using employeeId.
            var employee = await _userManagementService.GetUserListAsync(userId: creditLeaveRequest.EmpId);
            var employeeDetails = employee.FirstOrDefault() ?? throw new Exception("Employee not found");

            // 2. Determine leave entitlements based on employee type.
            var leavePolicy = await _leavePolicyService.GetLeavePolicyAsync(empTypeId: employeeDetails.EmpTypeId ?? 0);

            // 3. For Each Leave Policy for the EmployeeType Create or update leave entitlement records in the database.
            foreach (var policy in leavePolicy)
            {
                // Create new entitlement
                var newEntitlementDto = new LeaveEntitlementDto
                {
                    EmpId = (int)employeeDetails.UserId,
                    EmpTypeId = employeeDetails.EmpTypeId ?? 0,
                    LeaveTypeId = policy.LeaveTypeId,
                    Year = (short)DateTime.UtcNow.Year,
                    TotalAllocated = policy.YearlyLeaveLimit,
                    TotalUsed = 0,
                    CreatedBy = creditLeaveRequest.CreatedBy,
                    CreatedAt = DateTime.UtcNow
                };
                await _leaveEntitlementService.CreateLeaveEntitlementAsync(newEntitlementDto);
            }

            // 4. Return the leave entitlement details
            var employeeEntitlement = await _leaveEntitlementService.GetLeaveEntitlementAsync(empId: employeeDetails.UserId);
            return [.. employeeEntitlement];

            // TODO: 5. Notify the employee about their updated leave entitlements
        }
    }
}
