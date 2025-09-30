using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Request;
using HRMS_Domain.Models.Result;
using HRMS_Domain.Utilities.Pagination;

namespace HRMS_Application.Services.LeaveManagement
{
    public class LeaveManagerService : ILeaveManagerService
    {
        private readonly IUserManagementService _userManagementService;
        private readonly ILeavePolicyService _leavePolicyService;
        private readonly ILeaveEntitlementService _leaveEntitlementService;
        private readonly ILeaveTransactionService _leaveTransactionService;
        private readonly ILeaveEmailService _leaveEmailService;

        public LeaveManagerService(HRMSDbContext context, IUserManagementService userManagementService, ILeavePolicyService leavePolicyService, ILeaveEntitlementService leaveEntitlementService, ILeaveTransactionService leaveTransactionService, ILeaveEmailService leaveEmailService)
        {
            _userManagementService = userManagementService;
            _leavePolicyService = leavePolicyService;
            _leaveEntitlementService = leaveEntitlementService;
            _leaveTransactionService = leaveTransactionService;
            _leaveEmailService = leaveEmailService;
        }


        public async Task<List<LeaveEntitlementDto>> CreditEmployeeLeave(CreditLeaveRequest creditLeaveRequest, int createdBy)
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
                    CreatedBy = createdBy,
                    CreatedAt = DateTime.UtcNow,
                    IsActive = true
                };
                await _leaveEntitlementService.CreateLeaveEntitlementAsync(newEntitlementDto);
            }

            // 4. Return the leave entitlement details
            var employeeEntitlement = await _leaveEntitlementService.GetLeaveEntitlementAsync(empId: employeeDetails.UserId);
            return [.. employeeEntitlement];

            // TODO: 5. Notify the employee about their updated leave entitlements
        }

        public async Task<LeaveValidationResult> ApplyLeave(ApplyLeaveRequest applyLeaveRequest, int createdBy)
        {
            DateTime fromDateTime = applyLeaveRequest.FromDate.ToDateTime(TimeOnly.MinValue);
            DateTime toDateTime = applyLeaveRequest.ToDate.ToDateTime(TimeOnly.MinValue);

            // Leave reason validation
            if (string.IsNullOrWhiteSpace(applyLeaveRequest.LeaveReason) || applyLeaveRequest.LeaveReason.Length < 3)
                return LeaveValidationResult.Invalid("Invalid leave reason.");

            LeaveValidationResult canApply = await CanApplyLeave(applyLeaveRequest.EmpId, applyLeaveRequest.FromDate, applyLeaveRequest.FromLeaveDayPart, applyLeaveRequest.ToDate, applyLeaveRequest.LeaveTypeId, applyLeaveRequest.NumberOfDays, applyLeaveRequest.ToLeaveDayPart);

            // TODO: Validate any required attachments or documentation for certain leave types (e.g., medical certificate for sick leave).

            // 2. Create a new leave transaction record.
            if (!canApply.CanApply)
                return canApply;

            // Calculate number of days including both start and end dates with leave day parts
            var numberOfDays = await CalculateLeaveDays(applyLeaveRequest.FromDate, applyLeaveRequest.FromLeaveDayPart, applyLeaveRequest.ToDate, applyLeaveRequest.ToLeaveDayPart);

            LeaveTransactionDto leaveTransaction = new()
            {
                EmpId = applyLeaveRequest.EmpId,
                LeaveTypeId = applyLeaveRequest.LeaveTypeId,
                FromDate = applyLeaveRequest.FromDate,
                FromLeaveDayPart = applyLeaveRequest.FromLeaveDayPart,
                ToDate = applyLeaveRequest.ToDate,
                ToLeaveDayPart = applyLeaveRequest.ToLeaveDayPart,
                NumberOfDays = numberOfDays,
                LeaveReason = applyLeaveRequest.LeaveReason,
                LeaveDetail = applyLeaveRequest.LeaveDetail,
                LeaveStatus = LeaveStatusConstants.Pending, // Pending Approval
                CreatedBy = createdBy,
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _leaveTransactionService.CreateLeaveTransactionAsync(leaveTransaction);

            // 4. Return success or failure status.
            var result = LeaveValidationResult.Valid();

            // Notify the employee's reporting manager on the leave application.
            await _leaveEmailService.SendLeaveResponse(leaveTransaction);

            return result;
        }

        public async Task<LeaveValidationResult> CanApplyLeave(int empId, DateOnly startDate, int fromLeaveDayPart, DateOnly endDate, int leaveTypeId, decimal numberOfDays, int? toLeaveDayPart)
        {
            DateTime startDateTime = startDate.ToDateTime(TimeOnly.MinValue);
            DateTime endDateTime = endDate.ToDateTime(TimeOnly.MinValue);

            int requestedDays = (endDateTime - startDateTime).Days + 1;

            // 1. Check if the employee exists and is active.
            IEnumerable<UserDto>? employeeList = await _userManagementService.GetUserListAsync(userId: empId);
            UserDto? employee = employeeList.FirstOrDefault();
            if (employee == null || !(employee.IsActive ?? false))
                return LeaveValidationResult.Invalid("Employee is invalid or inactive.");

            // 2. Validate the leave request dates.
            if (startDateTime > endDateTime || startDateTime < DateTime.UtcNow.Date)
                return LeaveValidationResult.Invalid("Invalid leave range.");

            // Validate LeaveDayPart
            // If FromLeaveDayPart is FirstHalf the startDate and endDate date should be the same
            if (fromLeaveDayPart == (int)LeaveDayPartConstants.FirstHalf && startDate != endDate)
            {
                return LeaveValidationResult.Invalid("FirstHalf leave must be taken on the same day.");
            }

            // If FromLeaveDayPart is SecondHalf the toLeaveDayPart must be FirstHalf or Full Day
            if (fromLeaveDayPart == (int)LeaveDayPartConstants.SecondHalf && toLeaveDayPart.HasValue && toLeaveDayPart != (int)LeaveDayPartConstants.FirstHalf && toLeaveDayPart != (int)LeaveDayPartConstants.FullDay)
            {
                return LeaveValidationResult.Invalid("SecondHalf leave must be followed by FirstHalf or FullDay leave.");
            }

            // If FromLeaveDayPart is FullDay the toLeaveDayPart must be FirstHalf or FullDay
            if (fromLeaveDayPart == (int)LeaveDayPartConstants.FullDay && toLeaveDayPart.HasValue && toLeaveDayPart != (int)LeaveDayPartConstants.FirstHalf && toLeaveDayPart != (int)LeaveDayPartConstants.FullDay)
            {
                return LeaveValidationResult.Invalid("FullDay leave must be followed by FirstHalf or FullDay leave.");
            }

            // Validate number of days including both start and end dates with leave day parts
            var calculatedNumberOfDays = await CalculateLeaveDays(startDate, fromLeaveDayPart, endDate, toLeaveDayPart);

            if (numberOfDays != calculatedNumberOfDays)
            {
                return LeaveValidationResult.Invalid("Number of days is incorrect.");
            }

            // 3. Check if the leave type is valid and applicable to the employee and Check if the leave type has a non-zero yearly limit
            IEnumerable<LeavePolicyDto>? leavePolicies = await _leavePolicyService.GetLeavePolicyAsync(empTypeId: employee.EmpTypeId ?? 0);
            LeavePolicyDto? leavePolicy = leavePolicies?.FirstOrDefault(lp => lp.LeaveTypeId == leaveTypeId);
            if (leavePolicy == null || leavePolicy.YearlyLeaveLimit <= 0)
                return LeaveValidationResult.Invalid("Leave type not applicable.");

            // 4. Verify the employee has sufficient leave balance for the requested leave type.
            IEnumerable<LeaveEntitlementDto>? leaveEntitlements = await _leaveEntitlementService.GetLeaveEntitlementAsync(empId, leaveTypeId: leaveTypeId);
            LeaveEntitlementDto? leaveEntitlement = leaveEntitlements?.FirstOrDefault(le => le.LeaveTypeId == leaveTypeId && le.Year == DateTime.UtcNow.Year) ?? new();
            var totalAllocated = leaveEntitlement.TotalAllocated;
            var totalUsed = leaveEntitlement.TotalUsed;
            var availableBalance = totalAllocated - totalUsed;
            if (availableBalance < requestedDays)
                return LeaveValidationResult.Invalid("Insufficient leave balance.");

            // 5. Ensure the leave dates do not overlap with existing approved leaves.
            IEnumerable<LeaveTransactionDto>? existingLeaves = await _leaveTransactionService.GetLeaveTransactionsByEmployeeIdAsync(empId);
            bool hasOverlap = existingLeaves.Any(leave =>
            {
                DateTime leaveStart = leave.FromDate.ToDateTime(TimeOnly.MinValue);
                DateTime leaveEnd = leave.ToDate.ToDateTime(TimeOnly.MinValue);
                return (startDateTime <= leaveEnd) && (endDateTime >= leaveStart) && leave.LeaveStatus == LeaveStatusConstants.Approved;
            });
            if (hasOverlap)
                return LeaveValidationResult.Invalid("Leave dates overlap with existing approved leaves.");

            // All checks passed
            return LeaveValidationResult.Valid();
        }

        public async Task<decimal> GetLeaveBalance(int empId, int leaveTypeId)
        {
            IEnumerable<LeaveEntitlementDto>? leaveEntitlements = await _leaveEntitlementService.GetLeaveEntitlementAsync(empId, leaveTypeId: leaveTypeId);

            // Calculate leave balance
            decimal balance = leaveEntitlements.Aggregate(0m, (total, next) =>
            {
                total += next.TotalAllocated - next.TotalUsed;
                return total;
            });

            return balance;
        }

        public async Task<PagedResult<LeaveTransactionDto>> GetLeaveHistory(LeaveHistoryQuery query)
        {
            var leaveHistory = await _leaveTransactionService.GetLeaveTransactionsAsync(query);

            return leaveHistory ?? new PagedResult<LeaveTransactionDto>();
        }

        public async Task<bool> ApproveLeave(long LeaveTransactionId, int approvedBy)
        {
            // 1. Validate the leave application exists and is pending approval.
            LeaveTransactionDto? leaveTransaction = await _leaveTransactionService.GetLeaveTransactionByIdAsync(LeaveTransactionId);
            if (leaveTransaction == null)
                return false;

            if (leaveTransaction.LeaveStatus == LeaveStatusConstants.Pending)
            {
                // 2. Deduct the approved leave days from the employee's leave entitlement.
                var leaveEntitlements = await _leaveEntitlementService.GetLeaveEntitlementAsync(leaveTransaction.EmpId, leaveTransaction.LeaveTypeId);
                var entitlement = leaveEntitlements.FirstOrDefault(le => le.Year == DateTime.UtcNow.Year && le.LeaveTypeId == leaveTransaction.LeaveTypeId);
                if (entitlement != null)
                {
                    // Ensure sufficient leave balance
                    if (entitlement.TotalAllocated - entitlement.TotalUsed < leaveTransaction.NumberOfDays)
                        return false; // Not enough leave

                    // Update used leave
                    entitlement.TotalAllocated -= leaveTransaction.NumberOfDays;
                    entitlement.TotalUsed += leaveTransaction.NumberOfDays;
                    await _leaveEntitlementService.UpdateLeaveEntitlementAsync(entitlement);

                    // 3. Update the leave transaction record to mark it as approved.
                    leaveTransaction.LeaveStatus = LeaveStatusConstants.Approved;
                    leaveTransaction.StatusChangedBy = approvedBy;
                    await _leaveTransactionService.UpdateLeaveTransactionAsync(leaveTransaction);

                    return true;
                }

                // Notify employee's manager
                await _leaveEmailService.SendForApproval(leaveTransaction);

                return true;
            }

            return false;
        }

        public async Task<bool> RejectLeave(long leaveTransactionId, int rejectedBy)
        {
            var leaveTransaction = await _leaveTransactionService.GetLeaveTransactionByIdAsync(leaveTransactionId);
            if (leaveTransaction == null)
                return false;

            if (leaveTransaction.LeaveStatus == LeaveStatusConstants.Pending)
            {
                leaveTransaction.LeaveStatus = LeaveStatusConstants.Rejected;
                leaveTransaction.StatusChangedBy = rejectedBy;
                await _leaveTransactionService.UpdateLeaveTransactionAsync(leaveTransaction);

                // Notify
                await _leaveEmailService.SendLeaveResponse(leaveTransaction);
                
                return true;
            }

            return false;
        }

        public async Task<bool> CancelLeave(long LeaveTransactionId, int cancelledBy)
        {
            // 1. Validate the leave application exists and is pending approval.
            LeaveTransactionDto? leaveTransaction = await _leaveTransactionService.GetLeaveTransactionByIdAsync(LeaveTransactionId);
            if (leaveTransaction == null)
                return false;

            // 2. If the leave is approved, Cancel the leave transaction.
            if (leaveTransaction.LeaveStatus == LeaveStatusConstants.Approved)
            {
                leaveTransaction.LeaveStatus = LeaveStatusConstants.Cancelled;
                leaveTransaction.StatusChangedBy = cancelledBy;
                await _leaveTransactionService.UpdateLeaveTransactionAsync(leaveTransaction);
                return true;
            }

            // TODO: 3. Notify the employee about the leave cancellation.
            return false;
        }

        public async Task<bool> WithdrawLeave(long LeaveTransactionId, int withdrawnBy)
        {
            // 1. Validate the leave application exists and is pending approval.
            LeaveTransactionDto? leaveTransaction = await _leaveTransactionService.GetLeaveTransactionByIdAsync(LeaveTransactionId);
            if (leaveTransaction == null)
                return false;

            // 2. If the leave is not approved, withraw the leave transaction.
            if (leaveTransaction.LeaveStatus == LeaveStatusConstants.Pending)
            {
                leaveTransaction.LeaveStatus = LeaveStatusConstants.Withdrawn;
                leaveTransaction.StatusChangedBy = withdrawnBy;
                await _leaveTransactionService.UpdateLeaveTransactionAsync(leaveTransaction);
                return true;
            }

            // TODO: 3. Notify the employee about the leave cancellation.
            return false;
        }

        public async Task<decimal> CalculateLeaveDays(DateOnly fromDate, int fromLeaveDayPart, DateOnly toDate, int? toLeaveDayPart)
        {
            // If leave is for a single day
            if (fromDate == toDate)
            {
                if (fromLeaveDayPart == (int)LeaveDayPartConstants.FullDay)
                    return 1.0m;
                if (fromLeaveDayPart == (int)LeaveDayPartConstants.FirstHalf || fromLeaveDayPart == (int)LeaveDayPartConstants.SecondHalf)
                    return 0.5m;
            }
            else
            {
                // Multiple days
                decimal days = (decimal)((toDate.ToDateTime(TimeOnly.MinValue) - fromDate.ToDateTime(TimeOnly.MinValue)).TotalDays + 1);

                // Adjust for leave day parts
                decimal firstDay = (fromLeaveDayPart == (int)LeaveDayPartConstants.FullDay) ? 1.0m : 0.5m;
                decimal lastDay = 1.0m;
                if (toLeaveDayPart.HasValue)
                {
                    if (toLeaveDayPart.Value == (int)LeaveDayPartConstants.FullDay)
                        lastDay = 1.0m;
                    else if (toLeaveDayPart.Value == (int)LeaveDayPartConstants.FirstHalf || toLeaveDayPart.Value == (int)LeaveDayPartConstants.SecondHalf)
                        lastDay = 0.5m;
                }
                // Subtract 2 (first and last day) and add their calculated values
                if (days > 2)
                    return (days - 2) + firstDay + lastDay;
                else
                    return firstDay + lastDay;
            }
            return 0.0m;
        }

        public Task ProcessMonthlyCreditsAsync(int year, int month, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task ProcessMonthlyCarryForwardAsync(int year, int month, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }

        public Task ProcessYearlyCarryForwardAsync(int year, CancellationToken cancellationToken)
        {
            throw new NotImplementedException();
        }
    }
}
