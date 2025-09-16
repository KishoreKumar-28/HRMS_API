using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.LeaveManagement
{
    public interface ILeavePolicyRepository
    {
        Task<IEnumerable<LeavePolicyDto>> GetAllLeavePolicyAsync();
        Task<IEnumerable<LeavePolicyDto>> GetLeavePolicyAsync(int? empTypeId = null, int? leaveTypeId = null);
        Task<LeavePolicyDto> GetLeavePolicyByIdAsync(int leavePolicyId);
        Task<LeavePolicy> CreateLeavePolicyAsync(LeavePolicyDto leavePolicyDto);
        Task<LeavePolicy> UpdateLeavePolicyAsync(LeavePolicyDto leavePolicyDto);
        Task<bool> DeleteLeavePolicyAsync(int leavePolicyId, int deletedBy);
    }
}
