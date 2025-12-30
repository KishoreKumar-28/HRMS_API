using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.Template
{
    /// <summary>
    /// Repository interface for managing <see cref="TemplateMaster"/> entities.
    /// </summary>
    public interface ITemplateRepository
    {
        /// <summary>
        /// Retrieves a paged list of templates based on filters.
        /// </summary>
        /// <param name="templateTypeId">The template type ID to filter by (optional).</param>
        /// <param name="isActive">The active status to filter by (optional).</param>
        /// <param name="q">The search query (optional).</param>
        /// <param name="companyId">The company ID to filter by (null for super admin).</param>
        /// <param name="branchId">The branch ID to filter by (optional).</param>
        /// <param name="page">The page number.</param>
        /// <param name="pageSize">The number of items per page.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>A paged result containing <see cref="TemplateMaster"/> entities.</returns>
        Task<PagedResult<TemplateMaster>> PagedListAsync(
            int? templateTypeId,
            bool? isActive,
            string? q,
            Guid? companyId,
            short? branchId,
            int page,
            int pageSize,
            CancellationToken ct = default
        );

        /// <summary>
        /// Retrieves a template by its ID.
        /// </summary>
        /// <param name="id">The template ID.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The <see cref="TemplateMaster"/> entity if found; otherwise, null.</returns>
        Task<TemplateMaster?> GetAsync(int id, CancellationToken ct);

        /// <summary>
        /// Checks if a template with the specified name exists for a company, optionally excluding a template by ID.
        /// </summary>
        /// <param name="name">The template name.</param>
        /// <param name="excludeId">The template ID to exclude from the check (optional).</param>
        /// <param name="companyId">The company ID.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>True if a matching template exists; otherwise, false.</returns>
        Task<bool> ExistsByNameAsync(string name, int? excludeId, Guid companyId, CancellationToken ct);
        Task<bool> ExistsActiveTemplateForTypeAsync(int templateTypeId, Guid companyId,short branchId, int? excludeId, CancellationToken ct = default);
        /// <summary>
        /// Creates a new template.
        /// </summary>
        /// <param name="entity">The <see cref="TemplateMaster"/> entity to create.</param>
        /// <param name="reason">The reason for creation.</param>
        /// <param name="userId">The ID of the user creating the template.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The created <see cref="TemplateMaster"/> entity.</returns>
        Task<TemplateMaster> CreateAsync(TemplateMaster entity, string reason, int userId, CancellationToken ct);

        /// <summary>
        /// Updates an existing template.
        /// </summary>
        /// <param name="oldEntity">The original <see cref="TemplateMaster"/> entity.</param>
        /// <param name="newEntity">The updated <see cref="TemplateMaster"/> entity.</param>
        /// <param name="reason">The reason for update.</param>
        /// <param name="userId">The ID of the user updating the template.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The updated <see cref="TemplateMaster"/> entity.</returns>
        Task<TemplateMaster> UpdateAsync(TemplateMaster oldEntity, TemplateMaster newEntity, string reason, int userId, CancellationToken ct);

        /// <summary>
        /// Activates or deactivates a template.
        /// </summary>
        /// <param name="oldEntity">The original <see cref="TemplateMaster"/> entity.</param>
        /// <param name="newEntity">The updated <see cref="TemplateMaster"/> entity with new activation status.</param>
        /// <param name="reason">The reason for activation/deactivation.</param>
        /// <param name="userId">The ID of the user performing the action.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task ActivateAsync(TemplateMaster oldEntity, TemplateMaster newEntity, string reason, int userId, CancellationToken ct);

        /// <summary>
        /// Deletes (deactivates) a template.
        /// </summary>
        /// <param name="oldEntity">The original <see cref="TemplateMaster"/> entity.</param>
        /// <param name="newEntity">The updated <see cref="TemplateMaster"/> entity with deletion status.</param>
        /// <param name="reason">The reason for deletion.</param>
        /// <param name="userId">The ID of the user performing the deletion.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task DeleteAsync(TemplateMaster oldEntity, TemplateMaster newEntity, string reason, int userId, CancellationToken ct);
    }

}
