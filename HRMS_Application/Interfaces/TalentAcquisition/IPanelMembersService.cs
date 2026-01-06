using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.TalentAcquisition
{
    /// <summary>
    /// Defines operations for managing panel members and retrieving users based on panel roles.
    /// </summary>
    public interface IPanelMembersService
    {
        /// <summary>
        /// Retrieves panel member configurations such as primary and secondary role assignments.
        /// </summary>
        /// <param name="includeInactive">Specifies whether to include inactive panel configurations.</param>
        /// <param name="isPrimary">Indicates whether to fetch primary panel members.</param>
        /// <param name="isSecondary">Indicates whether to fetch secondary panel members.</param>
        /// <param name="ct">Cancellation token for async operation.</param>
        /// <returns>A collection of panel member objects.</returns>
        Task<IEnumerable<object>> GetPanelMembersAsync(
            bool includeInactive,
            bool isPrimary,
            bool isSecondary,
            Guid companyId,
            CancellationToken ct = default);

        /// <summary>
        /// Creates a new panel member configuration with primary and secondary roles.
        /// </summary>
        /// <param name="primaryMembers">List of role IDs assigned as primary panel members.</param>
        /// <param name="secondaryMembers">List of role IDs assigned as secondary panel members.</param>
        /// <param name="userId">Identifier of the user performing the operation.</param>
        /// <param name="companyId">Company identifier associated with the panel.</param>
        /// <param name="ct">Cancellation token for async operation.</param>
        Task AddPanelMemberAsync(
            List<short> primaryMembers,
            List<short> secondaryMembers,
            int userId,
            Guid companyId,
            CancellationToken ct = default);

        /// <summary>
        /// Updates an existing panel member configuration.
        /// </summary>
        /// <param name="id">Panel member configuration ID.</param>
        /// <param name="primaryMembers">Updated list of primary role IDs.</param>
        /// <param name="secondaryMembers">Updated list of secondary role IDs.</param>
        /// <param name="userId">Identifier of the user performing the update.</param>
        /// <param name="ct">Cancellation token for async operation.</param>
        /// <returns>True if update succeeds, otherwise false.</returns>
        Task<bool> UpdatePanelMemberAsync(
            int id,
            List<short> primaryMembers,
            List<short> secondaryMembers,
            int userId,
            CancellationToken ct = default);

        /// <summary>
        /// Soft deletes a panel member configuration by marking it inactive.
        /// </summary>
        /// <param name="id">Panel member configuration ID.</param>
        /// <param name="userId">Identifier of the user performing the delete.</param>
        /// <param name="ct">Cancellation token for async operation.</param>
        /// <returns>True if delete succeeds, otherwise false.</returns>
        Task<bool> DeletePanelMemberAsync(
            int id,
            int userId,
            CancellationToken ct = default);

        /// <summary>
        /// Retrieves users belonging to primary or secondary panel roles.
        /// Supports searching and pagination.
        /// </summary>
        /// <param name="isPrimary">If true, fetches users associated with primary panel roles.</param>
        /// <param name="isSecondary">If true, fetches users associated with secondary panel roles.</param>
        /// <param name="companyId">Company identifier used to filter users.</param>
        /// <param name="searchText">Optional text to search by username.</param>
        /// <param name="pageNo">Page number for pagination.</param>
        /// <param name="pageSize">Page size for pagination.</param>
        /// <param name="userId">Optional specific user ID to filter the result.</param>
        /// <param name="ct">Cancellation token for async operation.</param>
        /// <returns>A paginated result containing user information.</returns>
        Task<PagedResult<object>> GetPanelUsersByRoleAsync(
            bool isPrimary,
            bool isSecondary,
            Guid companyId,
            short? branchId = null,
            string? searchText = null,
            int? pageNo = null,
            int? pageSize = null,
            int? userId = null,
            CancellationToken ct = default);
    }
}
