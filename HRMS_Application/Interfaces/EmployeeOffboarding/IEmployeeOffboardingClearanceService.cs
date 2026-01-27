using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Application.Interfaces.EmployeeOffboarding
{
    /// <summary>
    /// Provides application-level operations for employee offboarding clearances.
    /// </summary>
    public interface IEmployeeOffboardingClearanceService
    {
        /// <summary>
        /// Gets an offboarding clearance by its identifier.
        /// </summary>
        /// <param name="employeeClearanceId">The employee clearance identifier.</param>
        /// <returns>The clearance record (or an empty DTO depending on implementation).</returns>
        Task<EmployeeOffboardingClearanceDto> GetByIdAsync(long employeeClearanceId);

        /// <summary>
        /// Gets offboarding clearances for an employee and an offboarding record.
        /// </summary>
        /// <param name="empId">Employee identifier.</param>
        /// <param name="offboardId">Offboarding identifier.</param>
        /// <returns>A collection of clearance records.</returns>
        Task<IEnumerable<EmployeeOffboardingClearanceDto>> GetByEmpIdAndOffboardIdAsync(int empId, long offboardId);

        /// <summary>
        /// Initiates (creates) an offboarding clearance entry for an offboarding record.
        /// </summary>
        /// <param name="offboardId">Offboarding identifier.</param>
        /// <param name="clearanceTypeId">Optional clearance type identifier. When null, initiates clearances for all available types.</param>
        /// <param name="createdBy">User id performing the operation.</param>
		/// <returns>The created (or existing) clearance record(s).</returns>
		Task<IEnumerable<EmployeeOffboardingClearanceDto>> InitiateOffboardingClearanceAsync(long offboardId, int? clearanceTypeId, int createdBy);
    }
}
