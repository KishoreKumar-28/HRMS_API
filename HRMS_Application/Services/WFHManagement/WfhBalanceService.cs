using HRMS_Application.Interfaces.WFHManagement;
using HRMS_Domain.Models.DTOs.WFHManagement;
using HRMS_Infrastructure.Interfaces.WFHManagement;

namespace HRMS_Application.Services.WFHManagement
{
    public class WfhBalanceService : IWfhBalanceService
    {
        private readonly IWfhBalanceRepository _wfhBalanceRepository;
        private readonly IWfhPolicyService _wfhPolicyService;

        public WfhBalanceService(IWfhBalanceRepository wfhBalanceRepository, IWfhPolicyService wfhPolicyService)
        {
            _wfhBalanceRepository = wfhBalanceRepository;
            _wfhPolicyService = wfhPolicyService;
        }

        public async Task<WfhBalanceDto> CreateWfhBalanceAsync(WfhBalanceDto wfhBalanceDto)
        {
            return await _wfhBalanceRepository.CreateWfhBalanceAsync(wfhBalanceDto);
        }

        public async Task<bool> DeleteWfhBalanceAsync(long wfhBalanceId, int deletedBy)
        {
            return await _wfhBalanceRepository.DeleteWfhBalanceAsync(wfhBalanceId, deletedBy);
        }

        public async Task<decimal> GetWfhBalance(WfhBalanceDto wfhBalanceDto)
        {
            var balance = await _wfhBalanceRepository.GetWfhBalanceAsync(wfhBalanceDto.WfhBalanceId);
            return balance?.Balance ?? 0;
        }

        public async Task<IEnumerable<WfhBalanceDto>> GetWfhBalanceAsync(int empId, int? empTypeId = null, int? wfhTypeId = null, short? year = null)
        {
            var allBalances = await _wfhBalanceRepository.GetAllWfhBalancesAsync();
            return allBalances.Where(b => b.EmpId == empId && (!year.HasValue || b.Year == year.Value));
        }

        public async Task<WfhBalanceDto> GetWfhBalanceByIdAsync(long id)
        {
            return await _wfhBalanceRepository.GetWfhBalanceAsync(id);
        }

        public async Task<WfhBalanceDto> UpdateWfhBalanceAsync(WfhBalanceDto wfhBalanceDto)
        {
            return await _wfhBalanceRepository.UpdateWfhBalanceAsync(wfhBalanceDto);
        }
    }
}
