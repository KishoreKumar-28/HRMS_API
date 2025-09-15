using HRMS_Domain.Models.DTOs.LeaveManagement;

namespace HRMS_Infrastructure.Interfaces.LeaveManagement
{
    public interface ILeavePolicyRepository
    {
        Task<IEnumerable<LeavePolicyDto>> GetAllLeavePolicyAsync();
        Task<LeavePolicyDto> GetLeavePolicyByEmpTypeIdAsync(int empTypeId);
        Task<LeavePolicyDto> GetLeavePolicyByLeaveTypeIdAsync(int leaveTypeId);
        Task<LeavePolicyDto> GetLeavePolicyAsync(int leavePolicyId);
        Task<LeavePolicyDto> CreateLeavePolicyAsync(LeavePolicyDto leavePolicyDto);
        Task<LeavePolicyDto> UpdateLeavePolicyAsync(LeavePolicyDto leavePolicyDto);
        Task<bool> DeleteLeavePolicyAsync(int leavePolicyId);
    }
}
