namespace HRMS_Application.Interfaces.LeaveManagement
{
    public interface ILeaveEmailService
    {
        Task<bool> SendLeaveApprovalEmail();

        Task<bool> SendLeaveActionEmail();
    }
}
