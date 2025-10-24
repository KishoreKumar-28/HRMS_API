using HRMS_Application.Interfaces.WFHManagement;
using HRMS_Domain.Models.DTOs.WFHManagement;
using HRMS_Domain.Models.Request;
using HRMS_Domain.Models.Result;
using HRMS_Domain.Utilities.Pagination;

namespace HRMS_Application.Services.WFHManagement
{
    /// <inheritdoc />
    public class WfhManagerService : IWfhManagerService
    {
        public WfhManagerService()
        {
        }

        public Task<LeaveValidationResult> ApplyWfh(ApplyWfhRequest applyWfhRequest, int createdBy)
        {
            throw new NotImplementedException();
        }

        public Task<bool> ApproveWfh(long wfhTransactionId, int approvedBy)
        {
            throw new NotImplementedException();
        }

        public Task<LeaveValidationResult> CanApplyWfh(int empId, DateOnly startDate, DateOnly endDate, decimal numberOfDays)
        {
            throw new NotImplementedException();
        }

        public Task<PagedResult<WfhTransactionDto>> GetWfhHistory(WfhHistoryQuery query)
        {
            throw new NotImplementedException();
        }

        public Task<WfhTransactionDto> GetWfhTransactionByIdAsync(long id)
        {
            throw new NotImplementedException();
        }

        public Task<bool> RejectWfh(long wfhTransactionId, int rejectedBy)
        {
            throw new NotImplementedException();
        }

        public Task<bool> RevokeWfh(long wfhTransactionId, int cancelledBy)
        {
            throw new NotImplementedException();
        }

        public Task<bool> WithdrawWfh(long wfhTransactionId, int withdrawnBy)
        {
            throw new NotImplementedException();
        }
    }
}
