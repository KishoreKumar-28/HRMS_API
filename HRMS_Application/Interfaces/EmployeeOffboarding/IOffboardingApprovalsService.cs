using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Application.Interfaces.EmployeeOffboarding
{
    public interface IOffboardingApprovalsService
    {
        Task<bool> ApproveOffboardingAsync(int offboardingId, int approvedBy, string remarks);
        Task<IEnumerable<OffboardApprovalDto>> GetApprovalsByOffboardingIdAsync(int offboardingId);
    }
}
