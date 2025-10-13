using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.LeaveManagement;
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
            var createdEntity = await _repository.CreateLeaveEntitlementAsync(leaveEntitlementDto);

            // GetLeavebalance
            createdEntity.Balance = await GetLeaveBalance(createdEntity.EmpId, createdEntity.LeaveTypeId);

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

            // TODO: Get Leave Balance for all

            listOfEntitlements = listOfEntitlements.OrderByDescending(x => x.CreatedAt);

            return listOfEntitlements;
        }

        public async Task<LeaveEntitlementDto> GetLeaveEntitlementByIdAsync(long id)
        {
            return await _repository.GetLeaveEntitlementByIdAsync(id);
        }

        public async Task<LeaveEntitlementDto> UpdateLeaveEntitlementAsync(LeaveEntitlementDto leaveEntitlementDto)
        {
            var updatedEntity = await _repository.UpdateLeaveEntitlementAsync(leaveEntitlementDto);

            // GetLeavebalance
            updatedEntity.Balance = await GetLeaveBalance(updatedEntity.EmpId, updatedEntity.LeaveTypeId);

            return updatedEntity;
        }

        public async Task<decimal> GetLeaveBalance(int empId, int leaveTypeId)
        {
            IEnumerable<LeaveEntitlementDto>? leaveEntitlements = await _repository.GetLeaveEntitlementAsync(empId, leaveTypeId: leaveTypeId);

            // Calculate leave balance
            decimal balance = leaveEntitlements.Aggregate(0m, (total, next) =>
            {
                total += next.TotalAllocated - next.TotalUsed;
                return total;
            });

            return balance;
        }
    }
}
