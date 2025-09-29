using HRMS_Application.Interfaces.LeaveManagement;

namespace HRMS_Application.Services.LeaveManagement
{
    public class LeaveEmailService : ILeaveEmailService
    {
        public Task<bool> SendLeaveActionEmail()
        {
            throw new NotImplementedException();
        }

        public Task<bool> SendLeaveApprovalEmail()
        {
            throw new NotImplementedException();
        }
    }
}
