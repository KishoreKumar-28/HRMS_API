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
        Task<PagedResult<RegularizationListItemDto>> ListAsync(
            RegularizationListRequestDto req,
            CurrentUserAccessor me,
            CancellationToken ct,
            bool canViewAll,
            bool canViewTeam,
            bool canViewOwn);

        Task<RegularizationListItemDto?> GetByIdAsync(
            long regularizationId,
            int requesterId,
            bool canViewAll,
            bool canViewTeam,
            bool canViewOwn,
            CancellationToken ct);
        Task<IReadOnlyList<PendingRegularizationDto>> ListPendingAttendancesAsync(CurrentUserAccessor me, CancellationToken ct, DateOnly? from = null, DateOnly? to = null);
        Task<AttendanceRegularizationDto> ApplyAsync(AttendanceRegularizationCreateDto dto, int createdBy, CancellationToken ct);
        Task<AttendanceRegularizationDto> ReviewAsync(AttendanceRegularizationReviewDto dto, int reviewerUserId, CancellationToken ct, bool restrictToTeam);
        Task<string> ReviewBulkAsync(AttendanceRegularizationBulkReviewDto dto, int reviewerUserId, CancellationToken ct, bool restrictToTeam);
        Task<AttendanceRegularizationDetailDto?> GetAttendanceRegularizationDetailsAsync(
   long regularizationId,
   int requesterId,
   bool canViewAll,
   bool canViewTeam,
   bool canViewOwn,
   CancellationToken ct);
        Task<PendingRegularizationDetailDto?> GetAttendanceDetailsByIdAsync(
    int userId,
    long attendanceId,
    DateOnly attendanceDate,
    CancellationToken ct);
        Task<List<PendingRegularizationRowDto>> BuildRegularizationListForDateAsync(
             DateOnly date, CancellationToken ct);
    }
}
