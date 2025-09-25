using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Application.Services.EmployeeOffboarding
{
    public class EmployeeOffboardingService : IEmployeeOffboardingService
    {
        public Task<bool> ApproveAsync(long offboardId, ApprovalRequestDto request)
        {
            throw new NotImplementedException();
        }

        public Task<bool> FinalizeAsync(long offboardId, int hrUserId)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ForceCompleteAsync(long offboardId, int adminUserId)
        {
            throw new NotImplementedException();
        }

        public Task<EmployeeOffboardDto?> GetByIdAsync(long offboardId)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<EmployeeOffboardDto>> GetOffboardingsAsync(int? empId, string? state)
        {
            throw new NotImplementedException();
        }

        public Task<EmployeeOffboardDto?> InitiateResignationAsync(InitiateResignationRequestDto request)
        {
            throw new NotImplementedException();
        }

        public Task<bool> SendRelievingLetterAsync(long offboardId, int hrUserId)
        {
            throw new NotImplementedException();
        }

        public Task<bool> SubmitExitInterviewAsync(long offboardId, string remarks, int hrUserId)
        {
            throw new NotImplementedException();
        }

        public Task<bool> WithdrawResignationAsync(long offboardId, int empId)
        {
            throw new NotImplementedException();
        }
    }
}
