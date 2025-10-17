using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.LeaveManagement;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Application.Services.LeaveManagement
{
    /// <summary>
    /// Service for managing leave entitlements.
    /// </summary>
    public class LeaveEntitlementService : ILeaveEntitlementService
    {
        private readonly ILeaveEntitlementRepository _repository;
        private readonly HRMSDbContext _context;

        /// <summary>
        /// Initializes a new instance of the <see cref="LeaveEntitlementService"/> class.
        /// </summary>
        /// <param name="repository">The leave entitlement repository.</param>
        /// <param name="context">The HRMS database context.</param>
        public LeaveEntitlementService(ILeaveEntitlementRepository repository, HRMSDbContext context)
        {
            _repository = repository ?? throw new ArgumentNullException(nameof(repository));
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        /// <inheritdoc/>
        public async Task<LeaveEntitlementDto> CreateLeaveEntitlementAsync(LeaveEntitlementDto leaveEntitlementDto)
        {
            ArgumentNullException.ThrowIfNull(leaveEntitlementDto, nameof(leaveEntitlementDto));

            leaveEntitlementDto.Balance = await GetLeaveBalance(leaveEntitlementDto);
            var createdEntity = await _repository.CreateLeaveEntitlementAsync(leaveEntitlementDto);

            return createdEntity;
        }

        /// <inheritdoc/>
        public async Task<bool> DeleteLeaveEntitlementAsync(long leaveEntitlementId, int deletedBy)
        {
            var entitlement = await _repository.GetLeaveEntitlementByIdAsync(leaveEntitlementId);
            if (entitlement == null)
                return false;

            // Check if entitlement is in use (has any leave transactions)
            bool isInUse = await _context.Set<LeaveTransaction>()
                .AnyAsync(t => t.LeaveTypeId == entitlement.LeaveTypeId);

            if (isInUse)
                return false;

            return await _repository.DeleteLeaveEntitlementAsync(leaveEntitlementId, deletedBy);
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<LeaveEntitlementDto>> GetExpiringLeaveEntitlementsAsync(int empId, int leaveTypeId, int expiryYear, int expiryMonth)
        {
            // Example enhancement: Query for entitlements expiring in the given year/month
            var entitlements = await _repository.GetLeaveEntitlementAsync(empId, null, leaveTypeId, (short)expiryYear);
            var expiring = entitlements.Where(e =>
                e.MonthAllocation.HasValue &&
                e.MonthAllocation.Value > 0 &&
                e.CarryForward.HasValue &&
                e.CarryForward.Value > 0 &&
                e.TotalAllocated > 0
            );
            // This is a placeholder; actual expiry logic should be based on business rules
            return expiring;
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<LeaveEntitlementDto>> GetLeaveEntitlementAsync(int empId, int? empTypeId = null, int? leaveTypeId = null, short? year = null)
        {
            var listOfEntitlements = await _repository.GetLeaveEntitlementAsync(empId, empTypeId, leaveTypeId, year);

            return listOfEntitlements.OrderByDescending(x => x.CreatedAt);
        }

        /// <inheritdoc/>
        public async Task<LeaveEntitlementDto> GetLeaveEntitlementByIdAsync(long id)
        {
            return await _repository.GetLeaveEntitlementByIdAsync(id);
        }

        /// <inheritdoc/>
        public async Task<LeaveEntitlementDto> UpdateLeaveEntitlementAsync(LeaveEntitlementDto leaveEntitlementDto)
        {
            ArgumentNullException.ThrowIfNull(leaveEntitlementDto, nameof(leaveEntitlementDto));

            leaveEntitlementDto.Balance = await GetLeaveBalance(leaveEntitlementDto);

            var updatedEntity = await _repository.UpdateLeaveEntitlementAsync(leaveEntitlementDto);

            return updatedEntity;
        }

        /// <inheritdoc/>
        public Task<decimal> GetLeaveBalance(LeaveEntitlementDto leaveEntitlementDto)
        {
            ArgumentNullException.ThrowIfNull(leaveEntitlementDto, nameof(leaveEntitlementDto));

            decimal totalAllocated = leaveEntitlementDto.TotalAllocated;
            decimal monthAllocation = leaveEntitlementDto.MonthAllocation ?? 0.0m;
            decimal carryForward = leaveEntitlementDto.CarryForward ?? 0.0m;
            decimal totalUsed = leaveEntitlementDto.TotalUsed;

            decimal balance = (totalAllocated + monthAllocation + carryForward) - totalUsed;
            return Task.FromResult(balance);
        }
    }
}
