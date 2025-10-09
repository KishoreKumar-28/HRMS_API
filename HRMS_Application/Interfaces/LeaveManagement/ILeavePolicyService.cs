using HRMS_Domain.Models.DTOs.LeaveManagement;

namespace HRMS_Application.Interfaces.LeaveManagement
{
    public interface ILeavePolicyService
    {
        Task<IEnumerable<LeavePolicyDto>> GetAllLeavePolicyAsync();
        Task<IEnumerable<LeavePolicyDto>> GetLeavePolicyAsync(Guid? companyId = null, int? branchId = null, int? empTypeId = null, int? leaveTypeId = null);
        Task<LeavePolicyDto> GetLeavePolicyByIdAsync(long leavePolicyId);
        Task<LeavePolicyDto> CreateLeavePolicyAsync(LeavePolicyDto leavePolicyDto);
        Task<LeavePolicyDto> UpdateLeavePolicyAsync(LeavePolicyDto leavePolicyDto);
        Task<bool> DeleteLeavePolicyAsync(long leavePolicyId, int deletedBy);
    }
}
