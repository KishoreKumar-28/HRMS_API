using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Audit;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.Attendance
{
    public sealed class CompOffRepository : ICompOffRepository
    {
        private readonly HRMSDbContext _db;
        private readonly IAuditRepository _audit;
        private readonly CurrentUserAccessor _me;

        public CompOffRepository(HRMSDbContext db, IAuditRepository audit, CurrentUserAccessor me)
        {
            _db = db;
            _audit = audit;
            _me = me;
        }

        #region Create Comp-Off
        public async Task<CompOffMaster> CreateAsync(CompOffMaster entity, string reason, int createdBy, CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);
            _db.CompOffMasters.Add(entity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("CompOffMaster", entity.CompOffId.ToString(), null, entity, reason, createdBy, ct);
            await tx.CommitAsync(ct);
            return entity;
        }
        #endregion

        #region Get Comp-Off by User with Employee Info
        public async Task<List<CompOffDetailsDto>> GetByUserAsync(int userId, CancellationToken ct = default)
        {
            return await _db.CompOffMasters
                .AsNoTracking()
                .Include(c => c.User)
                .Include(c => c.Status)
                .Where(c => c.UserId == userId && c.IsActive)
                .OrderByDescending(c => c.WorkDate)
                .Select(c => new CompOffDetailsDto(
                    c.CompOffId,
                    c.UserId,
                    c.User.EmployeeCode ?? "N/A",
                    c.User.UserName,
                    c.WorkDate,
                    c.WorkedHours,
                    c.RequiredHours,
                    c.Status.StatusId,
                    c.Status.StatusName,
                    c.Remarks,
                    c.ApprovedBy,
                    c.ApprovedAt,
                    c.ExpiryDate,
                    c.IsActive
                ))
                .ToListAsync(ct);
        }
        #endregion

        #region Get Pending For Reviewer
        public async Task<List<CompOffDetailsDto>> GetPendingForReviewerAsync(int reviewerId, CancellationToken ct = default)
        {
            var teamUsers = await _db.Users
                .Where(u => u.ReportingTo == reviewerId)
                .Select(u => u.UserId)
                .ToListAsync(ct);

            var pendingId = await GetStatusIdByCodeAsync(AttendanceConstants.Pending, ct);

            return await _db.CompOffMasters
                .AsNoTracking()
                .Include(c => c.User)
                .Include(c => c.Status)
                .Where(c => teamUsers.Contains(c.UserId) && c.StatusId == pendingId && c.IsActive)
                .OrderBy(c => c.WorkDate)
                .Select(c => new CompOffDetailsDto(
                    c.CompOffId,
                    c.UserId,
                    c.User.EmployeeCode ?? "N/A",
                    c.User.UserName,
                    c.WorkDate,
                    c.WorkedHours,
                    c.RequiredHours,
                    c.Status.StatusId,
                    c.Status.StatusName,
                    c.Remarks,
                    c.ApprovedBy,
                    c.ApprovedAt,
                    c.ExpiryDate,
                    c.IsActive
                ))
                .ToListAsync(ct);
        }
        #endregion

        #region Approve / Reject
        public async Task ApproveAsync(long id, string reason, int approvedBy, CancellationToken ct = default)
        {
            var approvedId = await GetStatusIdByCodeAsync(AttendanceConstants.Approved, ct);

            using var tx = await _db.Database.BeginTransactionAsync(ct);
            var e = await _db.CompOffMasters
                .FirstOrDefaultAsync(x => x.CompOffId == id, ct)
                ?? throw new InvalidOperationException("Comp-Off not found.");

            var old = new { e.StatusId, e.ApprovedAt };

            e.StatusId = approvedId;
            e.ApprovedBy = approvedBy;
            e.ApprovedAt = DateTime.UtcNow;
            e.EditedBy = approvedBy;
            e.EditedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);
            await _audit.AddAsync("CompOffMaster", id.ToString(), old, e, reason, approvedBy, ct);
            await tx.CommitAsync(ct);
        }

        public async Task RejectAsync(long id, string reason, int rejectedBy, CancellationToken ct = default)
        {
            var rejectedId = await GetStatusIdByCodeAsync(AttendanceConstants.Rejected, ct);

            using var tx = await _db.Database.BeginTransactionAsync(ct);
            var e = await _db.CompOffMasters
                .FirstOrDefaultAsync(x => x.CompOffId == id, ct)
                ?? throw new InvalidOperationException("Comp-Off not found.");

            var old = new { e.StatusId };

            e.StatusId = rejectedId;
            e.ApprovedBy = rejectedBy;
            e.ApprovedAt = DateTime.UtcNow;
            e.EditedBy = rejectedBy;
            e.EditedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);
            await _audit.AddAsync("CompOffMaster", id.ToString(), old, e, reason, rejectedBy, ct);
            await tx.CommitAsync(ct);
        }
        #endregion

        #region Get Shift For Date
        public async Task<Shift?> GetShiftForDateAsync(int userId, DateOnly date, CancellationToken ct = default)
        {
            var assign = await _db.AssignShifts
                .Include(a => a.Shift)
                .Where(a => a.UserId == userId && a.IsActive
                            && (a.ShiftDate == date))
                .OrderByDescending(a => a.ShiftDate)
                .FirstOrDefaultAsync(ct);

            return assign?.Shift;
        }
        #endregion

        #region Get By User + Date
        public async Task<CompOffMaster?> GetByUserAndDateAsync(int userId, DateOnly workDate, CancellationToken ct = default)
        {
            return await _db.CompOffMasters
                .FirstOrDefaultAsync(c => c.UserId == userId && c.WorkDate == workDate && c.IsActive, ct);
        }
        #endregion

        #region Utility
        public async Task<int> GetStatusIdByCodeAsync(string statusCode, CancellationToken ct = default)
        {
            return await _db.AttendanceStatusMasters
                .Where(s => s.StatusCode == statusCode)
                .Select(s => s.StatusId)
                .FirstOrDefaultAsync(ct);
        }
        #endregion
    }
}
