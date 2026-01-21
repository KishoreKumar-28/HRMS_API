using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Application.Interfaces.EmployeeOffboarding
{
    /// <summary>
    /// Provides application-level operations for clearance types.
    /// </summary>
    public interface IClearanceTypeService
    {
        /// <summary>
        /// Gets all active clearance types.
        /// </summary>
        /// <param name="companyId">
        /// Optional company identifier to filter clearance types.
        /// When provided, results include records with <c>CompanyId</c> matching the value as well as global
        /// records where <c>CompanyId</c> is <c>null</c>.
        /// </param>
        /// <returns>A collection of clearance types.</returns>
        Task<IEnumerable<ClearanceTypeDto>> GetAllAsync(Guid? companyId = null);
    }
}
