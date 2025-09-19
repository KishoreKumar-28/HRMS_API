using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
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
            DateTime fromDateTime = applyLeaveRequest.FromDate.ToDateTime(TimeOnly.MinValue);
            DateTime toDateTime = applyLeaveRequest.ToDate.ToDateTime(TimeOnly.MinValue);

            bool canApply = await CanApplyLeave(applyLeaveRequest.EmpId, applyLeaveRequest.FromDate, applyLeaveRequest.ToDate, applyLeaveRequest.LeaveTypeId);
            
            // TODO: Validate any required attachments or documentation for certain leave types (e.g., medical certificate for sick leave).

            // 2. Create a new leave transaction record.
            if (!canApply) return false;

            LeaveTransactionDto leaveTransaction = new()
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

            await _leaveTransactionService.CreateLeaveTransactionAsync(leaveTransaction);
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
            DateTime startDateTime = startDate.ToDateTime(TimeOnly.MinValue);
            DateTime endDateTime = endDate.ToDateTime(TimeOnly.MinValue);

            // 1. Check if the employee exists and is active.
            IEnumerable<HRMS_Domain.Models.DTOs.UserManagement.UserDto>? employeeList = await _userManagementService.GetUserListAsync(userId: empId);
            UserDto? employee = employeeList.FirstOrDefault();
            if (employee == null || !(employee.IsActive ?? false))
                return false;

            // 2. Validate the leave request dates.
            if (startDateTime > endDateTime)
                return false;
            if (startDateTime < DateTime.UtcNow.Date)
                return false;

            // 3. Check if the leave type is valid and applicable to the employee.
            IEnumerable<LeavePolicyDto>? leavePolicies = await _leavePolicyService.GetLeavePolicyAsync(empTypeId: employee.EmpTypeId ?? 0);
            LeavePolicyDto? leavePolicy = leavePolicies?.FirstOrDefault(lp => lp.LeaveTypeId == leaveTypeId);
            if (leavePolicy == null)
                return false;

            // 4. Verify the employee has sufficient leave balance for the reqintted leave type.
            IEnumerable<LeaveEntitlementDto>? leaveEntitlements = await _leaveEntitlementService.GetLeaveEntitlementAsync(empId, leaveTypeId: leaveTypeId);
            int totalAllocated = leaveEntitlements.Sum(e => e.TotalAllocated);
            int totalUsed = leaveEntitlements.Sum(e => e.TotalUsed);
            int availableBalance = totalAllocated - totalUsed;
            int requestedDays = (endDateTime - startDateTime).Days + 1;
            if (availableBalance < requestedDays)
                return false;

            // 5. Ensure the leave dates do not overlap with existing approved leaves.
            IEnumerable<LeaveTransactionDto>? existingLeaves = await _leaveTransactionService.GetAllLeaveTransactionAsync(empId);
            bool hasOverlap = existingLeaves.Any(leave =>
            {
                var leaveStart = leave.FromDate.ToDateTime(TimeOnly.MinValue);
                var leaveEnd = leave.ToDate.ToDateTime(TimeOnly.MinValue);
                return (startDateTime <= leaveEnd) && (endDateTime >= leaveStart) && leave.IsApproved;
            });
            if (hasOverlap)
                return false;

            // 6. Validate the leave reason and any additional details provided.
            // (Assume leave reason is required and must be at least 3 characters)
            // If you have access to the leave reason, validate it here.
            // This method does not have leave reason parameter, so skip for now.

            // 7. All checks passed
            return true;
        

            // Business Rules to Implement:
            var existingLeaves = await _leaveTransactionService.GetAllLeaveTransactionAsync(empId);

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
            var employeeDetails = employee.FirstOrDefault();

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
