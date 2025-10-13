using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.LeaveManagement;

namespace HRMS_Application.Services.LeaveManagement
{
    public class LeaveEntitlementService : ILeaveEntitlementService
    {
        private readonly ILeaveEntitlementRepository _repository;
        private readonly HRMSDbContext _context;

        public LeaveEntitlementService(ILeaveEntitlementRepository repository, HRMSDbContext context)
        {
            _repository = repository;
            _context = context;
        }

        public async Task<LeaveEntitlementDto> CreateLeaveEntitlementAsync(LeaveEntitlementDto leaveEntitlementDto)
        {
            ArgumentNullException.ThrowIfNull(leaveEntitlementDto, nameof(leaveEntitlementDto));

            // Always recalculate Balance
            leaveEntitlementDto.Balance = await GetLeaveBalance(leaveEntitlementDto);
            var createdEntity = await _repository.CreateLeaveEntitlementAsync(leaveEntitlementDto);

            return createdEntity;
        }

        public async Task<bool> DeleteLeaveEntitlementAsync(long leaveEntitlementId, int deletedBy)
        {
            // TODO: Allow delete only if leave entitlement is not in use
            return await _repository.DeleteLeaveEntitlementAsync(leaveEntitlementId, deletedBy);
        }

        public Task<IEnumerable<LeaveEntitlementDto>> GetExpiringLeaveEntitlementsAsync(int empId, int leaveTypeId, int expiryYear, int expiryMonth)
        {
            throw new NotImplementedException();
        }

        public async Task<IEnumerable<LeaveEntitlementDto>> GetLeaveEntitlementAsync(int empId, int? empTypeId = null, int? leaveTypeId = null, short? year = null)
        {
            var listOfEntitlements = await _repository.GetLeaveEntitlementAsync(empId, empTypeId, leaveTypeId, year);

            listOfEntitlements = listOfEntitlements.OrderByDescending(x => x.CreatedAt);

            return listOfEntitlements;
        }

        public async Task<LeaveEntitlementDto> GetLeaveEntitlementByIdAsync(long id)
        {
            return await _repository.GetLeaveEntitlementByIdAsync(id);
        }

        public async Task<LeaveEntitlementDto> UpdateLeaveEntitlementAsync(LeaveEntitlementDto leaveEntitlementDto)
        {
            ArgumentNullException.ThrowIfNull(leaveEntitlementDto, nameof(leaveEntitlementDto));

            leaveEntitlementDto.Balance = await GetLeaveBalance(leaveEntitlementDto);

            var updatedEntity = await _repository.UpdateLeaveEntitlementAsync(leaveEntitlementDto);

            return updatedEntity;
        }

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
