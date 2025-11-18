using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.TalentAcquisition
{
    /// <summary>
    /// Service contract for managing Interviews: scheduling, updating, deleting, 
    /// fetching interview lists, and handling interview feedback.
    /// </summary>
    public interface IInterviewService
    {
        /// <summary>
        /// Get a paged list of candidates with their interview details (company/branch scoped).  
        /// Supports optional filtering by candidate, active flag, interview status, and search criteria.
        /// </summary>
        /// <param name="candidateScreeningId">Optional CandidateScreeningId filter.</param>
        /// <param name="isActive">Optional flag to filter active or inactive candidates/interviews.</param>
        /// <param name="interviewStatusId">Optional interview status filter (e.g. Scheduled, Completed, On Hold).</param>
        /// <param name="searchText">Optional free-text search on candidate fields.</param>
        /// <param name="pageNo">Page number (1-based index).</param>
        /// <param name="pageSize">Page size.</param>
        /// <param name="companyId">Company Id used to scope data.</param>
        /// <param name="branchId">Branch Id used to scope data.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>PagedResult&lt;CandidateScreeningDto&gt; with interview details.</returns>
        Task<PagedResult<CandidateScreeningDto>> GetCandidatesWithInterviewsAsync(
            int? candidateScreeningId,
            bool? isActive,
            int? interviewStatusId,
            string? searchText,
            int pageNo,
            int pageSize,
            Guid companyId,
            short? branchId,
            CancellationToken ct = default);

        /// <summary>
        /// Create (schedule) a new interview for a candidate.
        /// </summary>
        /// <param name="dto">InterviewCreateDto containing scheduling information.</param>
        /// <param name="loggedInUserId">User ID of the person scheduling the interview.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>True if interview creation was successful; otherwise false.</returns>
        Task<bool> CreateInterviewAsync(
            InterviewCreateDto dto,
            int loggedInUserId,
            CancellationToken ct = default);

        /// <summary>
        /// Update (reschedule or modify) an existing interview.
        /// </summary>
        /// <param name="dto">InterviewUpdateDto containing updated interview details.</param>
        /// <param name="loggedInUserId">User ID of the person updating the interview.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>True if update succeeded; otherwise false.</returns>
        Task<bool> UpdateInterviewAsync(
            InterviewUpdateDto dto,
            int loggedInUserId,
            CancellationToken ct = default);

        /// <summary>
        /// Delete (soft delete or close) an interview.
        /// A reason for deletion is passed in header and logged.
        /// </summary>
        /// <param name="interviewId">ID of the interview to delete.</param>
        /// <param name="loggedInUserId">User ID performing the delete action.</param>
        /// <param name="reasonToDelete">Optional reason for deletion (from request header).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>True if deletion succeeded; otherwise false.</returns>
        Task<bool> DeleteInterviewAsync(
            int interviewId,
            int loggedInUserId,
            string? reasonToDelete,
            CancellationToken ct = default);

        /// <summary>
        /// Get interviews assigned to the logged-in user, grouped by candidate.
        /// Supports filtering by candidateId, interviewId, status, completion and search.
        /// </summary>
        /// <param name="loggedInUserId">User ID of the interviewer whose interviews will be returned.</param>
        /// <param name="candidateId">Optional candidate filter.</param>
        /// <param name="interviewId">Optional interview ID filter.</param>
        /// <param name="isActive">Optional active flag filter (default true).</param>
        /// <param name="statusId">Optional interview status filter.</param>
        /// <param name="isInterviewComplete">Optional filter for completed vs pending interviews.</param>
        /// <param name="searchText">Optional free-text search.</param>
        /// <param name="pageNo">Page number (default 1).</param>
        /// <param name="pageSize">Page size (default 10).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>PagedResult&lt;CandidateWithInterviewsDto&gt; containing grouped interview info.</returns>
        Task<PagedResult<CandidateWithInterviewsDto>> GetCandidateInterviewsWithFeedbackAsync(
            int loggedInUserId,
            int? candidateId = null,
            int? interviewId = null,
            bool? isActive = true,
            int? statusId = null,
            bool? isInterviewComplete = null,
            string? searchText = null,
            int pageNo = 1,
            int pageSize = 10,
            CancellationToken ct = default);

        /// <summary>
        /// Update interviewer feedback and interview status.
        /// Used after interview completion by primary or secondary interviewer.
        /// </summary>
        /// <param name="dto">UpdateInterviewFeedbackDto containing feedback fields and status.</param>
        /// <param name="loggedInUserId">User ID updating the feedback.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>True if update succeeded; otherwise false.</returns>
        Task<bool> UpdateInterviewFeedbackAsync(
            UpdateInterviewFeedbackDto dto,
            int loggedInUserId,
            CancellationToken ct = default);
    }
}
