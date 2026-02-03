using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Infrastructure.Interfaces.EmployeeOffboarding
{
    public interface IOffboardApprovalRepository
    {
        Task<OffboardApprovalDto> GetByIdAsync(long approvalId);
        Task<IEnumerable<OffboardApprovalDto>> GetAllAsync(long? offboardId, int? approvalId = null, int? approverId = null, string? decision = null, string? approvalType = null);
        Task<OffboardApprovalDto> CreateOffboardApprovalAsync(OffboardApprovalDto offboardApprovalDto);
        Task<OffboardApprovalDto> UpdateEmployeeApprovalAsync(OffboardApprovalDto offboardApprovalDto);
        Task<bool> CreateApprovalWorkflowWithOffboardUpdateAsync(long offboardId, int reportingManagerId, int? hrId, int createdBy, EmployeeOffboardDto offboardingDto, string approvalType);
        Task<bool> SubmitApprovalWithOffboardUpdateAsync(OffboardApprovalDto approvalDto, EmployeeOffboardDto? offboardingDto);
    }
}
