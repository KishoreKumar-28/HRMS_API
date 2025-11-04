using HRMS_Application.Interfaces.WFHManagement;
using HRMS_Domain.Models.DTOs.WFHManagement;

namespace HRMS_Application.Services.WFHManagement
{
    /// <inheritdoc />
    public class WfhEmailService : IWfhEmailService
    {
        public Task<bool> SendForApproval(WfhTransactionDto wfhTransactionDto)
        {
            throw new NotImplementedException();
        }

        public Task<bool> SendResponse(WfhTransactionDto wfhTransactionDto)
        {
            throw new NotImplementedException();
        }
    }
}
