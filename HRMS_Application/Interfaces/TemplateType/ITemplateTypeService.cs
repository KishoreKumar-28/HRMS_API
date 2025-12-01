using HRMS_Domain.Models.DTOs.Template;

namespace HRMS_Application.Interfaces.TemplateType
{
    /// <summary>
    /// Service interface for managing template types.
    /// </summary>
    public interface ITemplateTypeService
    {
        /// <summary>
        /// Retrieves a list of template types based on filters.
        /// </summary>
        /// <param name="isActive">The active status to filter by (optional).</param>
        /// <param name="q">The search query (optional).</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>A read-only list of template type DTOs.</returns>
        Task<IReadOnlyList<TemplateTypeOutDto>> ListAsync(bool? isActive, string? q, CancellationToken ct = default);

        /// <summary>
        /// Retrieves a template type by its ID.
        /// </summary>
        /// <param name="id">The template type ID.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The template type DTO if found; otherwise, null.</returns>
        Task<TemplateTypeOutDto?> GetAsync(int id, CancellationToken ct = default);

        /// <summary>
        /// Creates a new template type.
        /// </summary>
        /// <param name="dto">The template type creation DTO.</param>
        /// <param name="createdBy">The ID of the user creating the template type.</param>
        /// <param name="reason">The reason for creation.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The created template type DTO.</returns>
        Task<TemplateTypeOutDto> CreateAsync(TemplateTypeCreateDto dto, int createdBy, string reason, CancellationToken ct = default);

        /// <summary>
        /// Updates an existing template type.
        /// </summary>
        /// <param name="id">The template type ID.</param>
        /// <param name="dto">The template type update DTO.</param>
        /// <param name="editedBy">The ID of the user updating the template type.</param>
        /// <param name="reason">The reason for update.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The updated template type DTO.</returns>
        Task<TemplateTypeOutDto> UpdateAsync(int id, TemplateTypeUpdateDto dto, int editedBy, string reason, CancellationToken ct = default);

        /// <summary>
        /// Activates or deactivates a template type.
        /// </summary>
        /// <param name="id">The template type ID.</param>
        /// <param name="active">The activation status to set.</param>
        /// <param name="editedBy">The ID of the user performing the action.</param>
        /// <param name="reason">The reason for activation/deactivation.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task ActivateAsync(int id, bool active, int editedBy, string reason, CancellationToken ct = default);

        /// <summary>
        /// Deletes a template type.
        /// </summary>
        /// <param name="id">The template type ID.</param>
        /// <param name="editedBy">The ID of the user performing the deletion.</param>
        /// <param name="reason">The reason for deletion.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task DeleteAsync(int id, int editedBy, string reason, CancellationToken ct = default);
        Task<TemplateTypeOutDto?> GetNameAsync(string name, CancellationToken ct = default);
    }
}
