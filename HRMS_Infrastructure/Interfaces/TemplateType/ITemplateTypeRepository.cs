using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.TemplateType
{
    /// <summary>
    /// Repository interface for managing <see cref="TemplateTypeMaster"/> entities.
    /// </summary>
    public interface ITemplateTypeRepository
    {
        /// <summary>
        /// Retrieves a list of template types based on filters.
        /// </summary>
        /// <param name="isActive">The active status to filter by (optional).</param>
        /// <param name="q">The search query (optional).</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>A read-only list of <see cref="TemplateTypeMaster"/> entities.</returns>
        Task<IReadOnlyList<TemplateTypeMaster>> ListAsync(bool? isActive, string? q, CancellationToken ct);

        /// <summary>
        /// Retrieves a template type by its ID.
        /// </summary>
        /// <param name="id">The template type ID.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The <see cref="TemplateTypeMaster"/> entity if found; otherwise, null.</returns>
        Task<TemplateTypeMaster?> GetAsync(int id, CancellationToken ct);

        /// <summary>
        /// Checks if a template type with the specified name exists, optionally excluding a template type by ID.
        /// </summary>
        /// <param name="name">The template type name.</param>
        /// <param name="excludeId">The template type ID to exclude from the check (optional).</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>True if a matching template type exists; otherwise, false.</returns>
        Task<bool> ExistsByNameAsync(string name, int? excludeId, CancellationToken ct);

        /// <summary>
        /// Creates a new template type.
        /// </summary>
        /// <param name="entity">The <see cref="TemplateTypeMaster"/> entity to create.</param>
        /// <param name="reason">The reason for creation.</param>
        /// <param name="userId">The ID of the user creating the template type.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The created <see cref="TemplateTypeMaster"/> entity.</returns>
        Task<TemplateTypeMaster> CreateAsync(TemplateTypeMaster entity, string reason, int userId, CancellationToken ct);

        /// <summary>
        /// Updates an existing template type.
        /// </summary>
        /// <param name="oldEntity">The original <see cref="TemplateTypeMaster"/> entity.</param>
        /// <param name="newEntity">The updated <see cref="TemplateTypeMaster"/> entity.</param>
        /// <param name="reason">The reason for update.</param>
        /// <param name="userId">The ID of the user updating the template type.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The updated <see cref="TemplateTypeMaster"/> entity.</returns>
        Task<TemplateTypeMaster> UpdateAsync(TemplateTypeMaster oldEntity, TemplateTypeMaster newEntity, string reason, int userId, CancellationToken ct);

        /// <summary>
        /// Activates or deactivates a template type.
        /// </summary>
        /// <param name="oldEntity">The original <see cref="TemplateTypeMaster"/> entity.</param>
        /// <param name="newEntity">The updated <see cref="TemplateTypeMaster"/> entity with new activation status.</param>
        /// <param name="reason">The reason for activation/deactivation.</param>
        /// <param name="userId">The ID of the user performing the action.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task ActivateAsync(TemplateTypeMaster oldEntity, TemplateTypeMaster newEntity, string reason, int userId, CancellationToken ct);

        /// <summary>
        /// Deletes (deactivates) a template type.
        /// </summary>
        /// <param name="oldEntity">The original <see cref="TemplateTypeMaster"/> entity.</param>
        /// <param name="newEntity">The updated <see cref="TemplateTypeMaster"/> entity with deletion status.</param>
        /// <param name="reason">The reason for deletion.</param>
        /// <param name="userId">The ID of the user performing the deletion.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task DeleteAsync(TemplateTypeMaster oldEntity, TemplateTypeMaster newEntity, string reason, int userId, CancellationToken ct);
        Task<TemplateTypeMaster?> GetNameAsync(string name, CancellationToken ct = default);
    }

}
