using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Application.Interfaces.EmployeeOffboarding
{
    public interface IOffboardService
    {
        Task<EmployeeOffboardDto?> InitiateResignationAsync(InitiateResignationRequestDto request, int createdBy);
        Task<IEnumerable<EmployeeOffboardDto>> GetOffboardingsAsync(int? empId, string? state);
        Task<EmployeeOffboardDto?> GetByIdAsync(long offboardId);
        Task<bool> WithdrawResignationAsync(long offboardId, int empId);
        Task<bool> SubmitExitInterviewAsync(long offboardId, string remarks, int hrUserId);
        Task<EmployeeOffboardDto?> UpdateOffboardingAsync(EmployeeOffboardDto request, int updatedBy);
        Task<EmployeeOffboardDto?> UpdateLastWorkingDayAsync(long offboardId, DateOnly employmentEndDate, int changedBy);
    }
}
