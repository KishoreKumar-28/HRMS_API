using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.LeaveManagement;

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

        public async Task<LeaveEntitlementDto> CreditEmployeeLeave(long employeeId)
        {
            // 1. Fetch employee details using employeeId
            var employee = await _userManagementService.GetUserListAsync(userId: (int)employeeId);
            var employeeDetails = employee.FirstOrDefault();
            if (employeeDetails == null)
            {
                throw new Exception("Employee not found");
            }

            // 2. Determine leave entitlements based on employee type, tenure, etc.
            var leavePolicy = await _leavePolicyService.GetLeavePolicyAsync(empTypeId: employeeDetails.UserId);

            // 3. Create or update leave entitlement records in the database
            var leaveEntitlementDto = new LeaveEntitlementDto
            {
                EmpId = (int)employeeDetails.UserId,
                EmpTypeId = employeeDetails.UserId,
                LeaveTypeId = leavePolicy.FirstOrDefault()?.LeaveTypeId ?? 0,
                LeaveTypeId = createdEntity.LeaveTypeId,
                EmpTypeId = createdEntity.EmpTypeId,
                Year = createdEntity.Year,
                TotalAllocated = createdEntity.TotalAllocated,
                TotalUsed = createdEntity.TotalUsed,
                CreatedBy = 0, // This should be set to the system or admin user ID
                CreatedAt = DateTime.UtcNow
            };

            var createdEntitlement = await _leaveEntitlementService.CreateLeaveEntitlementAsync(leaveEntitlementDto);

            // 4. Return the leave entitlement details
            return createdEntitlement != null;

            // TODO: 5. Notify the employee about their updated leave entitlements
        }
    }
}
