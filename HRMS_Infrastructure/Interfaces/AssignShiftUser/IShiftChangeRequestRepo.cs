using HRMS_Domain.Models.DTOs.AssignShift;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces
{
    /// <summary>
    /// Interface for handling shift change requests in the repository.
    /// </summary>
    public interface IShiftChangeRequestRepo
    {
        /// <summary>
        /// Adds a new shift change request to the repository.
        /// </summary>
        /// <param name="entity">The shift change request entity to be added.</param>
        /// <param name="cancellationToken">The cancellation token for the operation.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task AddAsync(ShiftChangeRequest entity, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves a shift change request by its ID.
        /// </summary>
        /// <param name="requestId">The ID of the shift change request.</param>
        /// <param name="cancellationToken">The cancellation token for the operation.</param>
        /// <returns>The shift change request entity if found; otherwise, <c>null</c>.</returns>
        Task<ShiftChangeRequest?> GetByIdAsync(int requestId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Updates an existing shift change request in the repository.
        /// </summary>
        /// <param name="entity">The shift change request entity to be updated.</param>
        /// <param name="cancellationToken">The cancellation token for the operation.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task UpdateAsync(ShiftChangeRequest entity, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves all shift change requests made by a specific user.
        /// </summary>
        /// <param name="userId">The ID of the user whose shift change requests are to be retrieved.</param>
        /// <param name="cancellationToken">The cancellation token for the operation.</param>
        /// <returns>A list of shift change requests for the user.</returns>
        Task<IEnumerable<ShiftChangeRequest>> GetRequestsByUserIdAsync(int userId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves all shift change requests for a specific manager.
        /// </summary>
        /// <param name="managerId">The ID of the manager whose shift change requests are to be retrieved.</param>
        /// <param name="cancellationToken">The cancellation token for the operation.</param>
        /// <returns>A list of shift change requests for the manager.</returns>
        Task<(IReadOnlyList<ShiftChangeRequest> Items, int TotalCount)>
            GetRequestsByManagerIdPagedAsync(
                int managerId,
                ShiftChangePendingFilterDto req,
                CancellationToken cancellationToken);
        /// <summary>
        /// Checks if a shift change request already exists for a given assignment and shift date.
        /// </summary>
        /// <param name="assignShiftId">The ID of the assigned shift.</param>
        /// <param name="shiftDate">The date of the shift.</param>
        /// <param name="cancellationToken">The cancellation token for the operation.</param>
        /// <returns><c>true</c> if the request exists; otherwise, <c>false</c>.</returns>
        Task<bool> ExistsAsync(DateOnly shiftDate, CancellationToken cancellationToken = default);
        /// <summary>
        /// Updates the shift assignment based on a shift change request.
        /// </summary>
        /// <param name="requestId">The ID of the shift change request.</param>
        /// <param name="currentUserId">The ID of the user performing the update.</param>
        /// <param name="cancellationToken">The cancellation token for the operation.</param>
        /// <returns>A task representing the asynchronous operation.</returns>
        Task UpdateAssignShiftAsync(int requestId, int currentUserId, CancellationToken cancellationToken = default);
    }
}
