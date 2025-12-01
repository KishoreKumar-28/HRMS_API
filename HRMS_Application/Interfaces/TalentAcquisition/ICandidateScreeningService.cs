using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.TalentAcquisition
{
    /// <summary>
    /// Service contract for Candidate Screening related operations (CRUD, approvals and experience management).
    /// </summary>
    public interface ICandidateScreeningService
    {
        /// <summary>
        /// Get a paged list of candidates allocated to the logged-in user with optional filters and search.
        /// </summary>
        /// <param name="loggedInUserId">Logged-in user's id used to scope allocated candidates.</param>
        /// <param name="candidateId">Optional candidate id to filter the results.</param>
        /// <param name="mrfId">Optional MRF id to filter the results.</param>
        /// <param name="isActive">Optional active flag to filter active/inactive candidates.</param>
        /// <param name="searchText">Optional free-text search applied to candidate fields.</param>
        /// <param name="pageNo">Page number (1-based).</param>
        /// <param name="pageSize">Page size (number of items per page).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>PagedResult containing CandidateScreeningDto items and total count.</returns>
        Task<PagedResult<CandidateScreeningDto>> GetCandidateListAsync(
            int loggedInUserId,
            int? candidateId = null,
            int? mrfId = null,
            bool? isActive = null,
            string? searchText = null,
            int pageNo = 1,
            int pageSize = 10,
            CancellationToken ct = default);

        /// <summary>
        /// Create a new candidate screening record.
        /// </summary>
        /// <param name="dto">Candidate screening input DTO containing candidate details.</param>
        /// <param name="loggedInUserId">ID of the user creating the record.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>True if creation succeeded; otherwise false.</returns>
        Task<int> CreateCandidateAsync(CandidateScreeningInDto dto, int loggedInUserId, CancellationToken ct = default);

        /// <summary>
        /// Update an existing candidate screening record.
        /// </summary>
        /// <param name="dto">Candidate screening input DTO containing updated candidate details (including CandidateId).</param>
        /// <param name="loggedInUserId">ID of the user performing the update.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>True if update succeeded; otherwise false.</returns>
        Task<bool> UpdateCandidateAsync(CandidateScreeningInDto dto, int loggedInUserId, CancellationToken ct = default);

        /// <summary>
        /// Soft-delete (or delete) a candidate screening record.
        /// </summary>
        /// <param name="candidateId">Id of the candidate to delete.</param>
        /// <param name="loggedInUserId">ID of the user performing the delete action.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>True if deletion succeeded; otherwise false.</returns>
        Task<bool> DeleteCandidateAsync(int candidateId, int loggedInUserId, CancellationToken ct = default);

        /// <summary>
        /// Get a paged list of all candidates for the company/branch (HR view) with optional filters and search.
        /// </summary>
        /// <param name="loggedInUserId">Logged-in user's id (used for permission checks and audit context).</param>
        /// <param name="companyId">Company GUID to scope the results.</param>
        /// <param name="branchId">Branch id to scope the results.</param>
        /// <param name="candidateId">Optional candidate id filter.</param>
        /// <param name="mrfId">Optional MRF id filter.</param>
        /// <param name="statusId">Optional candidate status id filter.</param>
        /// <param name="searchText">Optional free-text search.</param>
        /// <param name="pageNo">Page number (1-based).</param>
        /// <param name="pageSize">Page size (items per page).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>PagedResult containing CandidateScreeningDtos and total count.</returns>
        Task<PagedResult<CandidateScreeningDtos>> GetCandidateListAsyncs(
            int loggedInUserId,
            Guid companyId,
            short branchId,
            int? candidateId = null,
            int? mrfId = null,
            int? statusId = null,
            string? searchText = null,
            int pageNo = 1,
            int pageSize = 10,
            CancellationToken ct = default);

        /// <summary>
        /// Approve a candidate (single step; used by reviewer/manager).
        /// </summary>
        /// <param name="loggedInUserId">ID of the approver.</param>
        /// <param name="request">Approval request containing candidate id and approval metadata.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>True if approval succeeded; otherwise false.</returns>
        Task<bool> ApproveCandidateAsync(int loggedInUserId, CandidateApprovalRequest request, CancellationToken ct = default);

        /// <summary>
        /// Approve the whole candidate flow (release offer or final approval) and return result details.
        /// </summary>
        /// <param name="loggedInUserId">ID of the user performing the whole-candidate approval.</param>
        /// <param name="request">Whole candidate approval request details.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>ApprovalResponse containing success flag and message.</returns>
        Task<ApprovalResponse> ApproveWholeCandidateAsync(
            int loggedInUserId,
            CandidateWholeApprovalRequest request,
            CancellationToken ct = default);

        /// <summary>
        /// Update the candidate's overall status (for example, select a candidate for offer).
        /// </summary>
        /// <param name="loggedInUserId">ID of the user performing the update.</param>
        /// <param name="request">Overall status update request containing candidate id and new overall status.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>True if status update succeeded; otherwise false.</returns>
        Task<bool> UpdateCandidateOverallStatusAsync(int loggedInUserId, UpdateCandidateOverallStatusRequest request, CancellationToken ct = default);


        /// <summary>
        /// Generates an offer letter from a pre-offer template and saves it.
        /// </summary>
        /// <param name="request">Offer generation request details.</param>
        /// <param name="loggedInUserId">ID of the logged-in user.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Offer generation result with URL and status.</returns>
        Task<GenerateOfferResponse> GenerateAndSaveOfferFromPreofferTemplateAsync(
            GenerateOfferRequest request,
            int loggedInUserId,
            CancellationToken ct = default);

        /// <summary>
        /// Create multiple candidate experience entries in a batch.
        /// </summary>
        /// <param name="dtos">Collection of CreateCandidateExperienceDto to create.</param>
        /// <param name="loggedInUserId">ID of the user creating these records (will be set as CreatedBy).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Collection of created CandidateExperienceDto objects (empty if none created).</returns>
        /// 


        Task<IEnumerable<CandidateExperienceDto>> CreateManyAsync(
            IEnumerable<CreateCandidateExperienceDto> dtos,
            int loggedInUserId,
            CancellationToken ct = default);

        /// <summary>
        /// Get a single CandidateExperience by experience id.
        /// </summary>
        /// <param name="experienceId">Experience id to retrieve.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>CandidateExperienceDto if found; otherwise null.</returns>
        Task<CandidateExperienceDto?> GetByExperienceIdAsync(int experienceId, CancellationToken ct = default);

        /// <summary>
        /// Get all CandidateExperience entries for a given candidate id.
        /// </summary>
        /// <param name="candidateId">Candidate id to look up experiences for.</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>Enumerable of CandidateExperienceDto for the candidate (empty if none).</returns>
        Task<IEnumerable<CandidateExperienceDto>> GetByCandidateIdAsync(int candidateId, CancellationToken ct = default);

        /// <summary>
        /// Update a candidate experience entry.
        /// </summary>
        /// <param name="experienceId">Id of the experience entry to update.</param>
        /// <param name="dto">Update DTO containing fields to change.</param>
        /// <param name="loggedInUserId">ID of the user performing the update (used for EditedBy).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>True if update succeeded; otherwise false.</returns>
        Task<bool> UpdateAsync( List<UpdateCandidateExperienceDto> dtos,int loggedInUserId,CancellationToken ct = default);
            
        /// <summary>
        /// Delete a candidate experience entry (soft-delete).
        /// </summary>
        /// <param name="experienceId">Id of the experience to delete.</param>
        /// <param name="userId">ID of the user performing the delete (used for EditedBy).</param>
        /// <param name="ct">Cancellation token.</param>
        /// <returns>True if deletion succeeded; otherwise false.</returns>
        Task<bool> DeleteAsync(int experienceId, int userId, CancellationToken ct = default);
        Task<bool> UpdateCandidateIsOfferReleasedAsync(int loggedInUserId, int candidateId, CancellationToken ct = default);
    }
}
