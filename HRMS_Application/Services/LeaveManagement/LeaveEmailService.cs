using HRMS_Application.Interfaces.LeaveManagement;
using HRMS_Domain.Models.DTOs.LeaveManagement;

namespace HRMS_Application.Services.LeaveManagement
{
    public class LeaveEmailService : ILeaveEmailService
    {
        public LeaveEmailService()
        {
                
        }

        public Task<bool> SendLeaveResponse(LeaveTransactionDto leaveTransactionDto)
        {
            throw new NotImplementedException();
        }

        public Task<bool> SendForApproval(LeaveTransactionDto leaveTransactionDto)
        {
            throw new NotImplementedException();
        }
    }
}
