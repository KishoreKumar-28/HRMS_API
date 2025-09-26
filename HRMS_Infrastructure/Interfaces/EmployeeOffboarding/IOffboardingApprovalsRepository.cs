using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Infrastructure.Interfaces.EmployeeOffboarding
{
    public interface IOffboardingApprovalsRepository
    {
        Task<OffboardApprovalDto> GetByIdAsync(long approvalId);
        Task<IEnumerable<OffboardApprovalDto>> GetAllAsync(long? offboardId, string? decision);
        Task<OffboardApprovalDto> CreateOffboardApprovalAsync(OffboardApprovalDto employeeOffboardDto);
        Task<OffboardApprovalDto> UpdateEmployeeApprovalAsync(OffboardApprovalDto employeeOffboardDto);
    }
}
