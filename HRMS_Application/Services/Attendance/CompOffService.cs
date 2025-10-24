using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Constants;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;

namespace HRMS_Application.Services.Attendance
{
    public sealed class CompOffService : ICompOffService
    {
        private readonly ICompOffRepository _repo;
        private readonly CurrentUserAccessor _me;

        public CompOffService(ICompOffRepository repo, CurrentUserAccessor me)
        {
            _repo = repo;
            _me = me;
        }

        public async Task<List<CompOffDetailsDto>> GetByUserAsync(int userId, CancellationToken ct)
        {
            var list = await _repo.GetByUserAsync(userId, ct);
            return list;
        }

        public async Task<List<CompOffDetailsDto>> GetPendingApprovalsAsync(int reviewerId, CancellationToken ct)
        {
            var list = await _repo.GetPendingForReviewerAsync(reviewerId, ct);
            return list;
        }

        public async Task CreateAsync(int userId, DateOnly workDate, decimal workedHours, decimal requiredHours, CancellationToken ct)
        {
            Guard.Positive(userId, nameof(userId));
            Guard.Positive(workedHours, nameof(workedHours));
            Guard.Positive(requiredHours, nameof(requiredHours));

            var exists = await _repo.GetByUserAndDateAsync(userId, workDate, ct);
            if (exists != null)
            {
                AppLogger.Warn($"[CompOff] Already exists for User={userId} on {workDate}");
                return;
            }

            var pendingStatusId = await _repo.GetStatusIdByCodeAsync(AttendanceConstants.Pending, ct);

            var entity = new CompOffMaster
            {
                UserId = userId,
                CompanyId = _me.CompanyId(),
                BranchId = (short)_me.BranchId(),
                WorkDate = workDate,
                WorkedHours = workedHours,
                RequiredHours = requiredHours,
                StatusId = pendingStatusId,
                CreatedBy = _me.UserIdInt(),
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _repo.CreateAsync(entity, "[CREATE] Auto-created Comp-Off after checkout", _me.UserIdInt(), ct);
            AppLogger.Info($"[CompOff] Created CompOff record | User={userId} | Date={workDate}");
        }

        public async Task ReviewAsync(CompOffReviewDto dto, int reviewerId, CancellationToken ct)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(dto.CompOffId, nameof(dto.CompOffId));

            if (dto.Approve)
                await _repo.ApproveAsync(dto.CompOffId, "[APPROVE] Comp-Off credit approved", reviewerId, ct);
            else
                await _repo.RejectAsync(dto.CompOffId, "[REJECT] Comp-Off credit rejected", reviewerId, ct);

            AppLogger.Info($"[CompOff] Review processed | CompOffId={dto.CompOffId} | Approved={dto.Approve}");
        }
    }
}
