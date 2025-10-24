using HRMS_Application.Interfaces.Attendance;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Domain.Utilities.Validation;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Audit;

namespace HRMS_Application.Services.Attendance
{
    public sealed class CompOffService : ICompOffService
    {
        private readonly ICompOffRepository _repo;
        private readonly IAuditRepository _audit;
        private readonly CurrentUserAccessor _me;

        public CompOffService(ICompOffRepository repo, IAuditRepository audit, CurrentUserAccessor me)
        {
            _repo = repo;
            _audit = audit;
            _me = me;
        }

        public async Task<List<CompOffDto>> GetByUserAsync(int userId, CancellationToken ct)
        {
            var list = await _repo.GetByUserAsync(userId, ct);
            return list.Select(x => new CompOffDto(
                x.CompOffId, x.UserId, x.WorkDate, x.WorkedHours, x.RequiredHours, x.StatusId,
                x.Remarks, x.ApprovedBy, x.ApprovedAt, x.ExpiryDate, x.IsActive
            )).ToList();
        }

        public async Task<List<CompOffDto>> GetPendingApprovalsAsync(int reviewerId, CancellationToken ct)
        {
            var list = await _repo.GetPendingForReviewerAsync(reviewerId, ct);
            return list.Select(x => new CompOffDto(
                x.CompOffId, x.UserId, x.WorkDate, x.WorkedHours, x.RequiredHours, x.StatusId,
                x.Remarks, x.ApprovedBy, x.ApprovedAt, x.ExpiryDate, x.IsActive
            )).ToList();
        }

        public async Task CreateAsync(int userId, DateOnly workDate, decimal workedHours, decimal requiredHours, CancellationToken ct)
        {
            Guard.Positive(userId, nameof(userId));
            Guard.Positive(workedHours, nameof(workedHours));
            Guard.Positive(requiredHours, nameof(requiredHours));

            var exists = await _repo.GetByUserAndDateAsync(userId, workDate, ct);
            if (exists != null)
            {
                AppLogger.Warn($"Comp-Off already exists for User={userId} on {workDate}");
                return;
            }

            var entity = new CompOffMaster
            {
                UserId = userId,
                CompanyId = _me.CompanyId(),
                BranchId = (short)_me.BranchId(),
                WorkDate = workDate,
                WorkedHours = workedHours,
                RequiredHours = requiredHours,
                StatusId = 1, // Pending
                CreatedBy = _me.UserIdInt(),
                CreatedAt = DateTime.UtcNow,
                IsActive = true
            };

            await _repo.CreateAsync(entity, "Auto-created Comp-Off after checkout", _me.UserIdInt(), ct);
            await _audit.AddAsync("CompOffMaster", entity.CompOffId.ToString(), null, entity, "[CREATE] Comp-Off credit generated", _me.UserIdInt(), ct);

            AppLogger.Info($"[CompOff] Created new CompOff record for User={userId} on {workDate}");
        }

        public async Task ReviewAsync(CompOffReviewDto dto, int reviewerId, CancellationToken ct)
        {
            Guard.NotNull(dto, nameof(dto));
            Guard.Positive(dto.CompOffId, nameof(dto.CompOffId));

            if (dto.Approve)
                await _repo.ApproveAsync(dto.CompOffId, "[APPROVE] Comp-Off credit approved", reviewerId, ct);
            else
                await _repo.RejectAsync(dto.CompOffId, "[REJECT] Comp-Off credit rejected", reviewerId, ct);

            AppLogger.Info($"[CompOff] Review processed | CompOffId={dto.CompOffId} Approved={dto.Approve}");
        }
    }
}
