using HRMS_Application.Interfaces.WFHManagement;
using HRMS_Domain.Models.DTOs.WFHManagement;
using HRMS_Infrastructure.Interfaces.WFHManagement;

namespace HRMS_Application.Services.WFHManagement
{
    public class WfhBalanceService : IWfhBalanceService
    {
        private readonly IWfhPolicyService _wfhPolicyService;
        private readonly IWfhBalanceRepository _wfhBalanceRepository;

        public WfhBalanceService(IWfhPolicyService wfhPolicyService, IWfhBalanceRepository wfhBalanceRepository)
        {
            _wfhPolicyService = wfhPolicyService;
            _wfhBalanceRepository = wfhBalanceRepository;
        }

        public Task<WfhBalanceDto> CreateWfhBalanceAsync(WfhBalanceDto wfhBalanceDto)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteWfhBalanceAsync(long wfhBalanceId, int deletedBy)
        {
            throw new NotImplementedException();
        }

        public Task<decimal> GetWfhBalance(WfhBalanceDto wfhBalanceDto)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<WfhBalanceDto>> GetWfhBalanceAsync(int empId, int? empTypeId = null, int? wfhTypeId = null, short? year = null)
        {
            throw new NotImplementedException();
        }

        public Task<WfhBalanceDto> GetWfhBalanceByIdAsync(long id)
        {
            throw new NotImplementedException();
        }

        public Task<WfhBalanceDto> UpdateWfhBalanceAsync(WfhBalanceDto wfhBalanceDto)
        {
            throw new NotImplementedException();
        }
    }
}
