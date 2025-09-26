using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Application.Interfaces.EmployeeOffboarding
{
    public interface IOffboardApprovalService
    {
        Task<bool> SubmitApprovalAsync(long offboardingId, int approvedBy, string remarks);
        Task<bool> CreateApprovalAsync(long offboardingId, int approvedBy, string remarks);
        Task<IEnumerable<OffboardApprovalDto>> GetApprovalsByOffboardingIdAsync(long offboardingId);
        Task<IEnumerable<OffboardApprovalDto>> GetApprovalsAsync(long? offboardId, string? decision);
    }
}
