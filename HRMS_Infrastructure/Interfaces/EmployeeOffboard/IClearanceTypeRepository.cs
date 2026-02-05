using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Infrastructure.Interfaces.EmployeeOffboard
{
    /// <summary>
    /// Provides persistence operations for clearance types.
    /// </summary>
    public interface IClearanceTypeRepository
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
