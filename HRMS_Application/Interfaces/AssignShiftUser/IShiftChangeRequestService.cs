using HRMS_Domain.Models.DTOs.AssignShift;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces
{
    /// <summary>
    /// Interface for handling shift change requests in the service layer.
    /// </summary>
    public interface IShiftChangeRequestService
    {
        /// <summary>
        /// Initiates a new shift change request.
        /// </summary>
        /// <param name="dto">The shift change request data transfer object.</param>
        /// <param name="createdByUserId">The ID of the user who created the request.</param>
        /// <param name="cancellationToken">The cancellation token for the operation.</param>
        /// <returns>A <see cref="ShiftChangeResponseDto"/> representing the result of the shift change request.</returns>
        Task<ShiftChangeResponseDto> RequestShiftChangeAsync(ShiftChangeRequestDto dto, int createdByUserId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Approves a shift change request.
        /// </summary>
        /// <param name="requestId">The ID of the shift change request to approve.</param>
        /// <param name="managerId">The ID of the manager approving the request.</param>
        /// <param name="remarks">Remarks provided by the manager for the approval.</param>
        /// <param name="cancellationToken">The cancellation token for the operation.</param>
        /// <returns>A task representing the asynchronous approval operation.</returns>
        Task ApproveShiftChangeAsync(
            int requestId,
            int currentUserId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Rejects a shift change request.
        /// </summary>
        /// <param name="requestId">The ID of the shift change request to reject.</param>
        /// <param name="managerId">The ID of the manager rejecting the request.</param>
        /// <param name="remarks">Remarks provided by the manager for the rejection.</param>
        /// <param name="cancellationToken">The cancellation token for the operation.</param>
        /// <returns>A task representing the asynchronous rejection operation.</returns>
        Task RejectShiftChangeAsync(
            int requestId,
            int currentUserId,
            CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves all shift change requests made by a specific user.
        /// </summary>
        /// <param name="userId">The ID of the user whose shift change requests are to be retrieved.</param>
        /// <param name="cancellationToken">The cancellation token for the operation.</param>
        /// <returns>A collection of <see cref="ShiftChangeResponseDto"/> representing the user's shift change requests.</returns>
        Task<IEnumerable<ShiftChangeResponseDto>> GetUserRequestsAsync(int userId, CancellationToken cancellationToken = default);

        /// <summary>
        /// Retrieves all pending shift change requests that require manager approval.
        /// </summary>
        /// <param name="managerId">The ID of the manager whose pending shift change requests are to be retrieved.</param>
        /// <param name="cancellationToken">The cancellation token for the operation.</param>
        /// <returns>A collection of <see cref="ShiftChangeResponseDto"/> representing the manager's pending shift change requests.</returns>
        Task<PagedResult<ShiftChangeResponseDto>> GetManagerPendingRequestsPagedAsync(
            int managerId,
            ShiftChangePendingFilterDto req,
            CancellationToken cancellationToken);
        Task<ShiftChangeRequest?> GetShiftChangeRequestAsync(
    int requestId,
    CancellationToken cancellationToken);

    }
}
