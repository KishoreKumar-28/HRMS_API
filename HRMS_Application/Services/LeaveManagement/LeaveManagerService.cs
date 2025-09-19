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
        private readonly ILeaveTransactionService _leaveTransactionService;
        public LeaveManagerService(HRMSDbContext context, IUserManagementService userManagementService, ILeavePolicyService leavePolicyService, ILeaveEntitlementService leaveEntitlementService, ILeaveTransactionService leaveTransactionService)
        {
            _userManagementService = userManagementService;
            _leavePolicyService = leavePolicyService;
            _leaveEntitlementService = leaveEntitlementService;
            _leaveTransactionService = leaveTransactionService;
        }

        public async Task<bool> ApplyLeave(ApplyLeaveRequest applyLeaveRequest)
        {
            var fromDateTime = applyLeaveRequest.FromDate.ToDateTime(TimeOnly.MinValue);
            var toDateTime = applyLeaveRequest.ToDate.ToDateTime(TimeOnly.MinValue);

            // TODO:
            // 1. Validate the leave request (dates, leave balance, etc.).
            //   - Check if the employee exists and is active.
            //   - Ensure the leave dates do not overlap with existing approved leaves.
            //   - Verify the employee has sufficient leave balance for the requested leave type.
            //  - Validate the leave reason and any additional details provided.
            //  - Check if the leave type is valid and applicable to the employee.
            var canApply = await CanApplyLeave(applyLeaveRequest.EmpId, applyLeaveRequest.FromDate, applyLeaveRequest.ToDate, applyLeaveRequest.LeaveTypeId);\
            // TODO: Validate any required attachments or documentation for certain leave types (e.g., medical certificate for sick leave).

            // 2. Create a new leave transaction record.
            if (!canApply) return false;

            var leaveTransaction = new LeaveTransactionDto
            {
                EmpId = applyLeaveRequest.EmpId,
                LeaveTypeId = applyLeaveRequest.LeaveTypeId,
                FromDate = applyLeaveRequest.FromDate,
                ToDate = applyLeaveRequest.ToDate,
                NumberOfDays = (short)((toDateTime - fromDateTime).Days + 1),
                LeaveReason = applyLeaveRequest.LeaveReason,
                LeaveDetail = applyLeaveRequest.LeaveDetail,
                IsApproved = false, // Initially not approved
                CreatedBy = applyLeaveRequest.CreatedBy,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            // 3. Update the employee's leave entitlement (deduct used leave).

            // 4. Notify the employee and their manager about the leave application.

            // 5. Return success or failure status.
            return canApply;
        }

        public Task<bool> ApproveLeave(ApplyLeaveRequest applyLeaveRequest)
        {
            throw new NotImplementedException();
        }

        public async Task<bool> CanApplyLeave(int empId, DateOnly startDate, DateOnly endDate, int leaveTypeId)
        {
            // 1. Check for overlapping leave requests.

            // 2. Verify leave balance.

            // 3. Additional business rules (e.g., maximum consecutive leave days).

            // 4. Return true if the employee can apply for leave, otherwise false.
            var existingLeaves = await _leaveTransactionService.GetAllLeaveTransactionAsync(empId);
            // 5. Check for overlapping leave requests

            // Convert DateOnly to DateTime for comparison
            var startDateTime = startDate.ToDateTime(TimeOnly.MinValue);
            var endDateTime = endDate.ToDateTime(TimeOnly.MinValue);
            var hasOverlap = existingLeaves.Any(leave =>
            {
                var leaveStart = leave.FromDate.ToDateTime(TimeOnly.MinValue);
                var leaveEnd = leave.ToDate.ToDateTime(TimeOnly.MinValue);
                return (startDateTime <= leaveEnd) && (endDateTime >= leaveStart) && leave.IsApproved;
            });
            if (hasOverlap) return false;
            return true;

        }

        public Task<bool> CancelLeave(ApplyLeaveRequest applyLeaveRequest)
        {
            throw new NotImplementedException();
        }

        public async Task<List<LeaveEntitlementDto>> CreditEmployeeLeave(CreditLeaveRequest creditLeaveRequest)
        {
            // 1. Fetch employee details using employeeId.
            var employee = await _userManagementService.GetUserListAsync(userId: creditLeaveRequest.EmpId);
            var employeeDetails = employee.FirstOrDefault() ?? throw new Exception("Employee not found");

            // Validation: TO DO
            // 1. Employee Type Not Found
            // 2. Employee already has leave entitlements for the current year.
            // 3. Employee is inactive or not eligible for leave crediting.
            // 4. Employee Type lacks associated leave policies.

            // 2. Determine leave entitlements based on employee type.
            var leavePolicy = await _leavePolicyService.GetLeavePolicyAsync(empTypeId: employeeDetails.EmpTypeId ?? 0) ?? throw new Exception("Employee Type missing");

            // 3. For Each Leave Policy for the EmployeeType Create or update leave entitlement records in the database.
            foreach (var policy in leavePolicy)
            {
                // Create new entitlement
                var newEntitlementDto = new LeaveEntitlementDto
                {
                    EmpId = employeeDetails.UserId,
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

        public async Task<int> GetLeaveBalance(int empId, int leaveTypeId)
        {
            var leaveEntitlements = await _leaveEntitlementService.GetLeaveEntitlementAsync(empId,leaveTypeId: leaveTypeId);

            // Calculate leave balance
            var balance = leaveEntitlements.Aggregate(0, (total, next) =>
            {
                total += next.TotalAllocated - next.TotalUsed;
                return total;
            });

            return balance;
        }

        public async Task<List<LeaveTransactionDto>> GetLeaveHistory(int empId)
        {
            var leaveHistory = await _leaveTransactionService.GetAllLeaveTransactionAsync(empId);

            return [.. leaveHistory];
        }

        public Task<bool> RejectLeave(ApplyLeaveRequest applyLeaveRequest)
        {
            throw new NotImplementedException();
        }
    }
}
