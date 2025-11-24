using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.DTOs.Template;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Template
{
    /// <summary>
    /// Service interface for managing templates.
    /// </summary>
    public interface ITemplateService
    {
        /// <summary>
        /// Retrieves a paged list of templates based on filters.
        /// </summary>
        /// <param name="templateTypeId">The template type ID to filter by (optional).</param>
        /// <param name="isActive">The active status to filter by (optional).</param>
        /// <param name="q">The search query (optional).</param>
        /// <param name="page">The page number.</param>
        /// <param name="pageSize">The number of items per page.</param>
        /// <param name="isSuperAdmin">Indicates if the user is a super admin.</param>
        /// <param name="userCompanyId">The company ID of the user.</param>
        /// <param name="userBranchId">The branch ID of the user (optional).</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>A paged result containing template DTOs.</returns>
        Task<PagedResult<TemplateOutDto>> PagedListAsync(
            int? templateTypeId,
            bool? isActive,
            string? q,
            int page,
            int pageSize,
            bool isSuperAdmin,
            Guid userCompanyId,
            short? userBranchId,
            CancellationToken ct
        );

        /// <summary>
        /// Retrieves a template by its ID.
        /// </summary>
        /// <param name="id">The template ID.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The template DTO if found; otherwise, null.</returns>
        Task<TemplateOutDto?> GetAsync(int id, CancellationToken ct);

        /// <summary>
        /// Creates a new template.
        /// </summary>
        /// <param name="dto">The template creation DTO.</param>
        /// <param name="userId">The ID of the user creating the template.</param>
        /// <param name="isSuperAdmin">Indicates if the user is a super admin.</param>
        /// <param name="userCompanyId">The company ID of the user.</param>
        /// <param name="userBranchId">The branch ID of the user (optional).</param>
        /// <param name="reason">The reason for creation.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The created template DTO.</returns>
        Task<TemplateOutDto> CreateAsync(TemplateCreateDto dto, int userId, bool isSuperAdmin, Guid userCompanyId, short? userBranchId, string reason, CancellationToken ct);

        /// <summary>
        /// Updates an existing template.
        /// </summary>
        /// <param name="id">The template ID.</param>
        /// <param name="dto">The template update DTO.</param>
        /// <param name="userId">The ID of the user updating the template.</param>
        /// <param name="isSuperAdmin">Indicates if the user is a super admin.</param>
        /// <param name="userCompanyId">The company ID of the user.</param>
        /// <param name="userBranchId">The branch ID of the user (optional).</param>
        /// <param name="reason">The reason for update.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>The updated template DTO.</returns>
        Task<TemplateOutDto> UpdateAsync(int id, TemplateUpdateDto dto, int userId, bool isSuperAdmin, Guid userCompanyId, short? userBranchId, string reason, CancellationToken ct);

        /// <summary>
        /// Activates or deactivates a template.
        /// </summary>
        /// <param name="id">The template ID.</param>
        /// <param name="active">The activation status to set.</param>
        /// <param name="userId">The ID of the user performing the action.</param>
        /// <param name="reason">The reason for activation/deactivation.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task ActivateAsync(int id, bool active, int userId, string reason, CancellationToken ct);

        /// <summary>
        /// Deletes a template.
        /// </summary>
        /// <param name="id">The template ID.</param>
        /// <param name="userId">The ID of the user performing the deletion.</param>
        /// <param name="reason">The reason for deletion.</param>
        /// <param name="ct">The cancellation token.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task DeleteAsync(int id, int userId, string reason, CancellationToken ct);
    }

}
