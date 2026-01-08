using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;

namespace HRMS_Infrastructure.Interfaces.OnboardingMangement
{
    /// <summary>
    /// Defines methods for managing candidate onboarding operations, including retrieving eligible candidates and
    /// updating their date of joining information.
    /// </summary>
    /// <remarks>Implementations of this interface should provide asynchronous access to onboarding-related
    /// data for a specified company. Methods support pagination and batch updates to facilitate efficient processing of
    /// large candidate sets.</remarks>
    public interface IOnboardingManagerRepository
    {
        /// <summary>
        /// Retrieves a paged list of candidates who are eligible for onboarding for the specified company.
        /// </summary>
        /// <param name="companyId">The unique identifier of the company for which to retrieve onboarding candidates.</param>
        /// <param name="query">The pagination parameters that define the page size, number, and sorting options for the result set.</param>
        /// <param name="branchId">The branch Id</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a paged result of candidate
        /// onboarding data transfer objects.</returns>
        Task<PagedResult<CandidateMrfDto>> GetAllCandidatesForOnboardingAsync(Guid companyId, PaginationQuery query, int? branchId = null);

        /// <summary>
        /// Retrieves a paged list of candidates with their DOJ information for the specified company.
        /// </summary>
        /// <param name="companyId">The unique identifier of the company for which candidate DOJ information is to be retrieved.</param>
        /// <param name="query">The pagination parameters that define the page size, number, and sorting options for the result set.</param>
        /// <param name="searchText">Optional search text to filter candidates by name, employee code, email, designation, or other relevant fields.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a paged result of candidate
        /// DOJ data transfer objects.</returns>
        Task<PagedResult<CandidateDojDto>> GetCandidatesDojAsync(Guid companyId, PaginationQuery query, string? searchText = null);

        /// <summary>
        /// Updates the Date of Joining (DOJ) for a list of candidates.
        /// </summary>
        /// <param name="request">The request containing candidate IDs and the new DOJ.</param>
        /// <returns>True if update is successful, otherwise false.</returns>
        Task<bool> UpdateCandidatesDojAsync(UpdateCandidateDojRequest request);

        /// <summary>
        /// Updates the Date of Joining (DOJ) for a single candidate.
        /// </summary>
        /// <param name="request">The request containing candidate ID and the new DOJ.</param>
        /// <returns>True if update is successful, otherwise false.</returns>
        Task<bool> UpdateCandidateDojAsync(UpdateSingleCandidateDojRequest request);

        /// <summary>
        /// Fetches candidate details required for workforce creation.
        /// </summary>
        /// <param name="candidateId">The candidate ID to fetch details for.</param>
        /// <param name="companyId">The company ID for validation.</param>
        /// <returns>UserInDto populated with candidate data or null if not found.</returns>
        Task<UserInDto?> FetchCandidateDetailsForWorkforceAsync(int candidateId, Guid companyId);

        /// <summary>
        /// Marks a candidate as successfully onboarded and updates related records.
        /// </summary>
        /// <param name="candidateId">The candidate ID being onboarded.</param>
        /// <param name="newUserId">The newly created user ID.</param>
        /// <param name="createdBy">The user ID who created the workforce entry.</param>
        /// <returns>True if successful, false otherwise.</returns>
        Task<bool> MarkCandidateAsOnboardedAsync(int candidateId, int newUserId, int createdBy);

        /// <summary>
        /// Retrieves candidate experience records for a specific candidate.
        /// </summary>
        /// <param name="candidateId">The candidate ID to fetch experience for.</param>
        /// <returns>List of candidate experience records.</returns>
        Task<List<CandidateExperience>> GetCandidateExperienceAsync(int candidateId);

        /// <summary>
        /// Retrieves a paged list of candidates with their appointment status information.
        /// </summary>
        /// <param name="companyId">The unique identifier of the company.</param>
        /// <param name="query">The pagination parameters.</param>
        /// <param name="searchText">Optional search text to filter candidates.</param>
        /// <returns>A paged result of appointment status DTOs.</returns>
        Task<PagedResult<AppointmentStatusDto>> GetAppointmentStatusAsync(Guid companyId, PaginationQuery query, string? searchText = null);

        /// <summary>
        /// Retrieves candidate personal data for workforce creation.
        /// </summary>
        /// <param name="candidateId">The candidate ID to fetch personal data for.</param>
        /// <returns>PersonalDatumInDto populated with candidate personal data or null if not found.</returns>
        Task<PersonalDatumInDto?> GetCandidatePersonalDataAsync(int candidateId);
    }
}
