using HRMS_Application.Interfaces.WFHManagement;
using HRMS_Domain.Models.DTOs.WFHManagement;
using HRMS_Infrastructure.Interfaces.WFHManagement;

namespace HRMS_Application.Services.WFHManagement
{
    public class WfhPolicyService : IWfhPolicyService
    {
        private readonly IWfhPolicyRepository _wfhPolicyRepository;
        private readonly IWfhBalanceService _wfhBalanceService;

        public WfhPolicyService(IWfhPolicyRepository wfhPolicyRepository, IWfhBalanceService wfhBalanceService)
        {
            _wfhPolicyRepository = wfhPolicyRepository;
            _wfhBalanceService = wfhBalanceService;
        }

        public Task<WfhPolicyDto> CreateWfhPolicyAsync(WfhPolicyDto wfhPolicyDto)
        {
            throw new NotImplementedException();
        }

        public Task<bool> DeleteWfhPolicyAsync(long wfhPolicyId, int deletedBy)
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<WfhPolicyDto>> GetAllWfhPolicyAsync()
        {
            throw new NotImplementedException();
        }

        public Task<IEnumerable<WfhPolicyDto>> GetWfhPolicyAsync(Guid? companyId = null, int? branchId = null, int? empTypeId = null, int? employeeGradeId = null)
        {
            throw new NotImplementedException();
        }

        public Task<WfhPolicyDto> GetWfhPolicyByIdAsync(long wfhPolicyId)
        {
            throw new NotImplementedException();
        }

        public Task<WfhPolicyDto> UpdateWfhPolicyAsync(WfhPolicyDto wfhPolicyDto)
        {
            throw new NotImplementedException();
        }
    }
}
