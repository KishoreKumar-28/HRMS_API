using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Utilities.Pagination;

namespace HRMS_Application.Interfaces.OnboardingManagement
{
    /// <summary>
    /// Provides operations for managing onboarding candidates, including retrieving paged lists of users and updating
    /// candidate information.
    /// </summary>
    /// <remarks>This service defines methods for accessing and modifying onboarding data for candidates
    /// within a company. Implementations should ensure appropriate authorization and validation when performing
    /// operations.</remarks>
    public interface IOnboardingManagerService
    {
        /// <summary>
        /// Retrieves a paged list of onboarding users for the specified company.
        /// </summary>
        /// <param name="companyId">The unique identifier of the company for which onboarding users are to be retrieved.</param>
        /// <param name="query">The pagination parameters that define the page size, number, and sorting options for the result set.</param>
        /// <param name="branchId">The branch Id</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a paged collection of onboarding
        /// user data transfer objects. The collection will be empty if no onboarding users are found for the specified
        /// company.</returns>
        Task<PagedResult<CandidateMrfDto>> GetOnboardingUsers(Guid companyId, PaginationQuery query, int? branchId = null);

        /// <summary>
        /// Retrieves a paged list of candidates with their DOJ information for the specified company.
        /// </summary>
        /// <param name="companyId">The unique identifier of the company for which candidate DOJ information is to be retrieved.</param>
        /// <param name="query">The pagination parameters that define the page size, number, and sorting options for the result set.</param>
        /// <param name="searchText">Optional search text to filter candidates by name, employee code, email, designation, or other relevant fields.</param>
        /// <returns>A task that represents the asynchronous operation. The task result contains a paged collection of candidate
        /// DOJ data transfer objects.</returns>
        Task<PagedResult<CandidateDojDto>> GetCandidatesDoj(Guid companyId, PaginationQuery query, string? searchText = null);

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
        /// Creates a new workforce user from candidate data during onboarding process.
        /// </summary>
        /// <param name="request">The request containing candidate ID and optional overrides.</param>
        /// <param name="createdBy">The user ID who is creating this workforce entry.</param>
        /// <returns>CreateWorkforceResponse with the new user ID and details.</returns>
        Task<CreateWorkforceResponse?> CreateWorkforceFromCandidateAsync(CreateWorkforceFromCandidateRequest request, int createdBy);

        /// <summary>
        /// Retrieves a paged list of users and their preoffer approval status (used for new-joining checklist pending screen).
        /// </summary>
        /// <param name="companyId">Company identifier.</param>
        /// <param name="type">Document type/category to filter by (preoffer type).</param>
        /// <param name="query">Pagination parameters.</param>
        /// <param name="searchText">Optional search text.</param>
        /// <returns>Paged result of PreofferApprovalAllUsersDto.</returns>
        Task<PagedResult<PreofferApprovalAllUsersDto>> GetPreofferApprovalsPendingUsersAsync(Guid companyId, string type, PaginationQuery query, string? searchText = null);

        /// <summary>
        /// Sends reminder notification to a candidate who has pending document submissions.
        /// </summary>
        /// <param name="request">Request containing candidate ID to send reminder to.</param>
        /// <param name="companyId">Company identifier.</param>
        /// <returns>A task that represents the asynchronous operation. The task result is <see langword="true"/> if the
        /// reminder was sent successfully; otherwise, <see langword="false"/>.</returns>
        Task<bool> SendReminderToPendingDocsCandidatesAsync(SendReminderToPendingDocsCandidatesRequest request, Guid companyId);

        /// <summary>
        /// Retrieves a paged list of candidates with their appointment status information.
        /// </summary>
        /// <param name="companyId">Company identifier.</param>
        /// <param name="query">Pagination parameters.</param>
        /// <param name="searchText">Optional search text to filter candidates.</param>
        /// <returns>A paged result of appointment status DTOs.</returns>
        Task<PagedResult<AppointmentStatusDto>> GetAppointmentStatusAsync(Guid companyId, PaginationQuery query, string? searchText = null);
    }
}
