using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Application.Interfaces.EmployeeOffboarding
{
    public interface IEmployeeOffboardingService
    {
        Task<EmployeeOffboardDto?> InitiateResignationAsync(InitiateResignationRequestDto request, int createdBy);
        Task<IEnumerable<EmployeeOffboardDto>> GetOffboardingsAsync(int? empId, string? state);
        Task<EmployeeOffboardDto?> GetByIdAsync(long offboardId);
        Task<bool> WithdrawResignationAsync(long offboardId, int empId);
        Task<bool> ApproveAsync(long offboardId, ApprovalRequestDto request);
        Task<bool> FinalizeAsync(long offboardId, int hrUserId);
        Task<bool> SubmitExitInterviewAsync(long offboardId, string remarks, int hrUserId);
        Task<bool> SendRelievingLetterAsync(long offboardId, int hrUserId);
        Task<bool> ForceCompleteAsync(long offboardId, int adminUserId);
    }
}
