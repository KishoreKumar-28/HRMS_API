using HRMS_Domain.Models.DTOs.AssignShift;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces
{
    public interface IShiftChangeRequestService
    {
        Task<ShiftChangeResponseDto> RequestShiftChangeAsync(ShiftChangeRequestDto dto, int createdByUserId, CancellationToken cancellationToken = default);
        Task ApproveShiftChangeAsync(int requestId, int managerId, string remarks, CancellationToken cancellationToken = default);
        Task RejectShiftChangeAsync(int requestId, int managerId, string remarks, CancellationToken cancellationToken = default);
        Task<IEnumerable<ShiftChangeResponseDto>> GetUserRequestsAsync(int userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<ShiftChangeResponseDto>> GetManagerPendingRequestsAsync(int managerId, CancellationToken cancellationToken = default);
    }
}
