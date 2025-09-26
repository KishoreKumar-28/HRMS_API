using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Application.Interfaces.EmployeeOffboarding
{
    public interface IOffboardApprovalService
    {
        Task<bool> SubmitApprovalAsync(int offboardingId, int approvedBy, string remarks);
        Task<IEnumerable<OffboardApprovalDto>> GetApprovalsByOffboardingIdAsync(int offboardingId);

        Task<IEnumerable<OffboardApprovalDto>> GetApprovalsAsync(long? offboardId, string? decision));
    }
}
