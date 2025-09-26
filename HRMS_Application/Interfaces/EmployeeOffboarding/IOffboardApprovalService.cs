using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Application.Interfaces.EmployeeOffboarding
{
    public interface IOffboardApprovalService
    {
        Task<bool> CreateApprovalWorkflowAsync(long offboardId, int reportingMangerId, int hrId, int createdBy);
        Task<IEnumerable<OffboardApprovalDto>> GetApprovalsAsync(long? offboardId, int? approvalId = null, int? approverId = null, string? decision = null);
        Task<bool> SubmitApprovalAsync(long offboardId, ApprovalRequestDto approvalRequestDto, int updatedBy);
    }
}
