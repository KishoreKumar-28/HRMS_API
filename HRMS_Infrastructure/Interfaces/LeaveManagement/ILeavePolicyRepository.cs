using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.LeaveManagement
{
    public interface ILeavePolicyRepository
    {
        Task<IEnumerable<LeavePolicyDto>> GetAllLeavePolicyAsync();
        Task<IEnumerable<LeavePolicyDto>> GetLeavePolicyAsync(int? empTypeId = null, int? leaveTypeId = null);
        Task<LeavePolicyDto> GetLeavePolicyByIdAsync(long leavePolicyId);
        Task<LeavePolicyDto> CreateLeavePolicyAsync(LeavePolicyDto leavePolicyDto);
        Task<LeavePolicyDto> UpdateLeavePolicyAsync(LeavePolicyDto leavePolicyDto);
        Task<bool> DeleteLeavePolicyAsync(long leavePolicyId, int deletedBy);
    }
}
