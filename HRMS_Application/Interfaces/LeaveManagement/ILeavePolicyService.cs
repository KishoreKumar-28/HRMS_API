using HRMS_Domain.Models.DTOs.LeaveManagement;

namespace HRMS_Application.Interfaces.LeaveManagement
{
    public interface ILeavePolicyService
    {
        Task<IEnumerable<LeavePolicyDto>> GetAllLeavePolicyAsync();
        Task<IEnumerable<LeavePolicyDto>> GetLeavePolicyAsync(int? empTypeId = null, int? leaveTypeId = null);
        Task<LeavePolicyDto> GetLeavePolicyByIdAsync(int leavePolicyId);
        Task<LeavePolicyDto> CreateLeavePolicyAsync(LeavePolicyDto leavePolicyDto);
        Task<LeavePolicyDto> UpdateLeavePolicyAsync(LeavePolicyDto leavePolicyDto);
        Task<bool> DeleteLeavePolicyAsync(int leavePolicyId, int deletedBy);
    }
}
