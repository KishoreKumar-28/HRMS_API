using HRMS_Application.Interfaces.WFHManagement;
using HRMS_Domain.Models.DTOs.WFHManagement;
using HRMS_Infrastructure.Interfaces.WFHManagement;

namespace HRMS_Application.Services.WFHManagement
{
    /// <inheritdoc />
    public class WfhPolicyService : IWfhPolicyService
    {
        private readonly IWfhPolicyRepository _repository;
        private readonly IWfhBalanceService _wfhBalanceService;

        public WfhPolicyService(IWfhPolicyRepository repository, IWfhBalanceService wfhBalanceService)
        {
            _repository = repository;
            _wfhBalanceService = wfhBalanceService;
        }

        /// <inheritdoc />
        public async Task<WfhPolicyDto> CreateWfhPolicyAsync(WfhPolicyDto wfhPolicyDto)
        {
            ArgumentNullException.ThrowIfNull(wfhPolicyDto, nameof(wfhPolicyDto));
            // Add any WFH-specific validation here if needed
            var createdEntity = await _repository.CreateWfhPolicyAsync(wfhPolicyDto);
            return createdEntity;
        }

        /// <inheritdoc />
        public async Task<bool> DeleteWfhPolicyAsync(long wfhPolicyId, int deletedBy)
        {
            // TODO: Allow delete only if WFH policy is not in use
            return await _repository.DeleteWfhPolicyAsync(wfhPolicyId, deletedBy);
        }

        /// <inheritdoc />
        public async Task<IEnumerable<WfhPolicyDto>> GetAllWfhPolicyAsync()
        {
            var wfhPolicies = await _repository.GetAllWfhPolicyAsync();
            return wfhPolicies;
        }

        /// <inheritdoc />
        public async Task<IEnumerable<WfhPolicyDto>> GetWfhPolicyAsync(Guid? companyId = null, int? branchId = null, int? empTypeId = null, int? employeeGradeId = null)
        {
            var wfhPolicies = await _repository.GetWfhPolicyAsync(companyId, branchId, empTypeId, employeeGradeId);
            return wfhPolicies;
        }

        /// <inheritdoc />
        public async Task<WfhPolicyDto> GetWfhPolicyByIdAsync(long wfhPolicyId)
        {
            var wfhPolicy = await _repository.GetWfhPolicyByIdAsync(wfhPolicyId);
            return wfhPolicy;
        }

        /// <inheritdoc />
        public async Task<WfhPolicyDto> UpdateWfhPolicyAsync(WfhPolicyDto wfhPolicyDto)
        {
            ArgumentNullException.ThrowIfNull(wfhPolicyDto, nameof(wfhPolicyDto));
            // Add any WFH-specific validation here if needed
            var updatedEntity = await _repository.UpdateWfhPolicyAsync(wfhPolicyDto);
            return updatedEntity;
        }
    }
}
