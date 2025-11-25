using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.LeaveManagement;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Application.Services.LeaveManagement
{
    /// <inheritdoc />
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
            FormatDecimalFields(createdEntity);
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
            var entitlements = await _repository.GetLeaveEntitlementAsync(empId, null, leaveTypeId, (short)expiryYear);
            var expiring = entitlements.Where(e =>
                e.MonthAllocation.HasValue &&
                e.MonthAllocation.Value > 0 &&
                e.CarryForward.HasValue &&
                e.CarryForward.Value > 0 &&
                e.TotalAllocated > 0
            );
            foreach (var dto in expiring)
            {
                FormatDecimalFields(dto);
            }
            return expiring.ToList();
        }

        /// <inheritdoc/>
        public async Task<IEnumerable<LeaveEntitlementDto>> GetLeaveEntitlementAsync(int empId, int? empTypeId = null, int? leaveTypeId = null, short? year = null)
        {
            var listOfEntitlements = await _repository.GetLeaveEntitlementAsync(empId, empTypeId, leaveTypeId, year);
            var ordered = listOfEntitlements.OrderByDescending(x => x.CreatedAt).ToList();
            foreach (var dto in ordered)
            {
                FormatDecimalFields(dto);
            }
            return ordered;
        }

        /// <inheritdoc/>
        public async Task<LeaveEntitlementDto> GetLeaveEntitlementByIdAsync(long id)
        {
            var dto = await _repository.GetLeaveEntitlementByIdAsync(id);
            if (dto.LeaveEntitlementId <= 0)
                throw new KeyNotFoundException("Leave entitlement not found.");

            FormatDecimalFields(dto);
            return dto;
        }

        /// <inheritdoc/>
        public async Task<LeaveEntitlementDto> UpdateLeaveEntitlementAsync(LeaveEntitlementDto leaveEntitlementDto)
        {
            ArgumentNullException.ThrowIfNull(leaveEntitlementDto, nameof(leaveEntitlementDto));

            leaveEntitlementDto.Balance = await GetLeaveBalance(leaveEntitlementDto);

            var updatedEntity = await _repository.UpdateLeaveEntitlementAsync(leaveEntitlementDto);
            FormatDecimalFields(updatedEntity);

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
            decimal potentialBalance = (totalAllocated + monthAllocation + carryForward);

            if (totalUsed >= potentialBalance)
            {
                return Task.FromResult(0.0m);
            }

            decimal balance = potentialBalance - totalUsed;

            return Task.FromResult(decimal.Parse(balance.ToString("0.0")));
        }

        private static void FormatDecimalFields(LeaveEntitlementDto dto)
        {
            if (dto == null) return;
            dto.TotalAllocated = decimal.Parse(dto.TotalAllocated.ToString("0.0"));
            dto.MonthAllocation = dto.MonthAllocation.HasValue ? decimal.Parse(dto.MonthAllocation.Value.ToString("0.0")) : (decimal?)null;
            dto.TotalUsed = decimal.Parse(dto.TotalUsed.ToString("0.0"));
            dto.Balance = decimal.Parse(dto.Balance.ToString("0.0"));
            dto.CarryForward = dto.CarryForward.HasValue ? decimal.Parse(dto.CarryForward.Value.ToString("0.0")) : (decimal?)null;
        }
    }
}
