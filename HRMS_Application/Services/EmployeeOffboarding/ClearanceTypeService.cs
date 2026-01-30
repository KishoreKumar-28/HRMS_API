using HRMS_Application.Interfaces.EmployeeOffboarding;
using HRMS_Domain.Models.DTOs.EmployeeOffboarding;
using HRMS_Infrastructure.Interfaces.EmployeeOffboard;

namespace HRMS_Application.Services.EmployeeOffboarding
{
    /// <inheritdoc />
    /// <summary>
    /// Provides operations for managing clearance types in employee offboarding.
    /// </summary>
    public sealed class ClearanceTypeService : IClearanceTypeService
    {
        private readonly IClearanceTypeRepository _repo;

        public ClearanceTypeService(IClearanceTypeRepository repo)
        {
            _repo = repo ?? throw new ArgumentNullException(nameof(repo));
        }

        /// <inheritdoc />
        public Task<IEnumerable<ClearanceTypeDto>> GetAllAsync(Guid? companyId = null)
        {
            return _repo.GetAllAsync(companyId);
        }
    }
}
