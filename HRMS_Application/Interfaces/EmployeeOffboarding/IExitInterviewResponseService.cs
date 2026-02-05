using HRMS_Domain.Models.DTOs.EmployeeOffboarding;

namespace HRMS_Application.Interfaces.EmployeeOffboarding
{
    /// <summary>
    /// Provides operations for managing exit interview responses for employee offboarding.
    /// </summary>
    public interface IExitInterviewResponseService
    {

        /// <summary>
        /// Retrieves exit interview responses by offboarding record or employee.
        /// </summary>
        /// <param name="offboardId">Optional offboarding record ID to filter responses.</param>
        /// <param name="empId">Optional employee ID to filter responses.</param>
        /// <returns>A collection of exit interview responses matching the criteria.</returns>
        Task<IEnumerable<ExitInterviewResponseDto>> GetResponsesAsync(long? offboardId, int? empId);

        /// <summary>
        /// Saves exit interview responses for an offboarding record.
        /// </summary>
        /// <param name="request">Payload containing offboardId, empId, and responses.</param>
        /// <param name="createdBy">User ID performing the save operation.</param>
        /// <returns>A message indicating the result of the save operation.</returns>
        Task<string> SaveAsync(SaveExitInterviewResponsesRequestDto request, int createdBy);
    }
}
