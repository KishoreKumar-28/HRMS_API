using HRMS_Domain.Models.DTOs.TalentAcquisition;
using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.TalentAcquisition
{
    /// <summary>
    /// Provides services for managing Pre-offer Templates including
    /// creation, retrieval, update, and deletion.
    /// </summary>
    public interface IPreOfferMasterService
    {
        /// <summary>
        /// Retrieves a paginated list of Pre-offer Templates based on the provided filters.
        /// </summary>
        /// <param name="id">Optional template ID for filtering.</param>
        /// <param name="branchId">The branch ID used for filtering templates.</param>
        /// <param name="companyId">The company ID used to scope templates.</param>
        /// <param name="pageNo">Page number for pagination (optional).</param>
        /// <param name="pageSize">Page size for pagination (optional).</param>
        /// <param name="ct">Cancellation token to cancel the request.</param>
        /// <returns>Returns a paged result containing PreofferTemplateDto objects.</returns>
        Task<PagedResult<PreofferTemplateDto>> GetPreofferTemplatesAsync(
            short? id,
            short? branchId,
            Guid companyId,
            int? pageNo = null,
            int? pageSize = null,
            CancellationToken ct = default);

        /// <summary>
        /// Creates a new Pre-offer Template.
        /// </summary>
        /// <param name="request">The Pre-offer template request model containing template details.</param>
        /// <param name="userId">The ID of the user performing the creation.</param>
        /// <param name="ct">Cancellation token to cancel the request.</param>
        /// <returns>Returns the created PreofferTemplateDto containing template details.</returns>
        Task<PreofferTemplateDto> AddPreofferTemplateAsync(
            PreofferTemplateRequest request,
            int userId,
            CancellationToken ct = default);

        /// <summary>
        /// Updates an existing Pre-offer Template.
        /// </summary>
        /// <param name="id">The ID of the template to update.</param>
        /// <param name="request">The updated Pre-offer template data.</param>
        /// <param name="userId">The ID of the user performing the update.</param>
        /// <param name="ct">Cancellation token to cancel the request.</param>
        /// <returns>Returns true if the update is successful, otherwise false.</returns>
        Task<bool> UpdatePreofferTemplateAsync(
            short id,
            PreofferTemplateRequest request,
            int userId,
            CancellationToken ct = default);

        /// <summary>
        /// Deletes a Pre-offer Template by marking it inactive or removing it.
        /// </summary>
        /// <param name="id">The ID of the template to delete.</param>
        /// <param name="userId">The ID of the user performing the deletion.</param>
        /// <param name="ct">Cancellation token to cancel the request.</param>
        /// <returns>Returns true if deletion is successful, otherwise false.</returns>
        Task<bool> DeletePreofferTemplateAsync(
            short id,
            int userId,
            CancellationToken ct = default);
    }
}
