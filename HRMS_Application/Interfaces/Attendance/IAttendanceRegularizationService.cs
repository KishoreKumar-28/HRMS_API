using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Utilities.JWT;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.Attendance
{
    public interface IAttendanceRegularizationService
    {
        Task<PagedResult<RegularizationListItemDto>> ListAsync(RegularizationListRequestDto req, CurrentUserAccessor me, CancellationToken ct);
        Task<IReadOnlyList<PendingRegularizationDto>> ListPendingAttendancesAsync(CurrentUserAccessor me, CancellationToken ct);
        Task<AttendanceRegularizationDto> ApplyAsync(AttendanceRegularizationCreateDto dto, int createdBy, CancellationToken ct);
        Task<AttendanceRegularizationDto> ReviewAsync(AttendanceRegularizationReviewDto dto, int reviewerUserId, CancellationToken ct, bool restrictToTeam);
        Task<int> ReviewBulkAsync(AttendanceRegularizationBulkReviewDto dto, int reviewerUserId, CancellationToken ct, bool restrictToTeam);
    }
}
