using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.DTOs.LeaveManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Audit;
using Microsoft.EntityFrameworkCore;
using System.Text.Json;
using System.Text.Json.Serialization;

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
        public async Task<List<CompOffDetailsDto>> GetByUserAsync(int userId, CancellationToken ct = default)
        {
            return await _db.CompOffMasters
                .AsNoTracking()
                .Include(c => c.User)
                .ThenInclude(c => c.Shift)
                .Include(c => c.Status)
                .Where(c => c.UserId == userId && c.IsActive)
                .OrderByDescending(c => c.WorkDate)
                .Select(c => new CompOffDetailsDto(
                    c.CompOffId,
                    c.UserId,
                    c.User.EmployeeCode ?? "N/A",
                    c.User.UserName,
                    c.WorkDate,
                    c.User.Shift != null ? c.User.Shift.ShiftName : "N/A", 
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

        public async Task<PagedResult<CompOffDetailsDto>> GetMyCompOffsPagedAsync(int userId, CompOffFilterDto filter, CancellationToken ct = default)
        {
            var query = _db.CompOffMasters
                .AsNoTracking()
                .Include(c => c.User)
                .ThenInclude(u => u.Shift)
                .Include(c => c.Status)
                .Where(c => c.UserId == userId && c.IsActive);

            // 🔹 Optional Status Filter
            if (!string.IsNullOrWhiteSpace(filter.Status))
            {
                var statusCode = filter.Status.Trim().ToLower();
                var statusId = await _db.AttendanceStatusMasters
                    .Where(s => s.StatusCode.ToLower() == statusCode)
                    .Select(s => s.StatusId)
                    .FirstOrDefaultAsync(ct);

                if (statusId > 0)
                    query = query.Where(c => c.StatusId == statusId);
            }

            // 🔹 Optional Search Filter (EmployeeCode or Name)
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var keyword = filter.Search.Trim().ToLower();
                query = query.Where(c =>
                    c.User.EmployeeCode.ToLower().Contains(keyword) ||
                    c.User.UserName.ToLower().Contains(keyword));
            }

            var totalCount = await query.CountAsync(ct);

            var data = await query
                .OrderByDescending(c => c.WorkDate)
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(c => new CompOffDetailsDto(
                    c.CompOffId,
                    c.UserId,
                    c.User.EmployeeCode ?? "N/A",
                    c.User.UserName,
                    c.WorkDate,
                    c.User.Shift != null ? c.User.Shift.ShiftName : "N/A",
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

            return new PagedResult<CompOffDetailsDto>
            (
                filter.Page,
                filter.PageSize,
                totalCount,
                data
            );
        }
        public async Task<PagedResult<CompOffDetailsDto>> GetPendingForReviewerPagedAsync(int reviewerId, CompOffFilterDto filter, CancellationToken ct = default)
        {
            var teamUserIds = await _db.Users
                .Where(u => u.ReportingTo == reviewerId)
                .Select(u => u.UserId)
                .ToListAsync(ct);

            var query = _db.CompOffMasters
                .AsNoTracking()
                .Include(c => c.User)
                .ThenInclude(u => u.Shift)
                .Include(c => c.Status)
                .Where(c => teamUserIds.Contains(c.UserId) && c.IsActive);

            // 🔹 Optional Status Filter
            if (!string.IsNullOrWhiteSpace(filter.Status))
            {
                var statusCode = filter.Status.Trim().ToLower();
                var statusId = await _db.AttendanceStatusMasters
                    .Where(s => s.StatusCode.ToLower() == statusCode)
                    .Select(s => s.StatusId)
                    .FirstOrDefaultAsync(ct);

                if (statusId > 0)
                    query = query.Where(c => c.StatusId == statusId);
            }

            // 🔹 Optional Search Filter
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                var keyword = filter.Search.Trim().ToLower();
                query = query.Where(c =>
                    c.User.EmployeeCode.ToLower().Contains(keyword) ||
                    c.User.UserName.ToLower().Contains(keyword));
            }

            var totalCount = await query.CountAsync(ct);

            var data = await query
                .OrderByDescending(c => c.WorkDate)
                .Skip((filter.Page - 1) * filter.PageSize)
                .Take(filter.PageSize)
                .Select(c => new CompOffDetailsDto(
                    c.CompOffId,
                    c.UserId,
                    c.User.EmployeeCode ?? "N/A",
                    c.User.UserName,
                    c.WorkDate,
                    c.User.Shift != null ? c.User.Shift.ShiftName : "N/A",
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

            return new PagedResult<CompOffDetailsDto>
            (
                filter.Page,
                filter.PageSize,
                totalCount,
                data
                
            );
        }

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


            // Prepare audit log with old and new values
            var options = new JsonSerializerOptions
            {
                ReferenceHandler = ReferenceHandler.IgnoreCycles // Use IgnoreCycles to avoid serialization issues
            };
            var oldValue = JsonSerializer.Serialize(old, options);
            var newValue = JsonSerializer.Serialize(e, options);

            await _audit.AddAsync("CompOffMaster", id.ToString(), oldValue, newValue, reason, approvedBy, ct);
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
        #region Get CompOff List (Search + Filter + Pagination)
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
        public async Task<CompOffMaster?> GetByIdWithUserAsync(long id, CancellationToken ct = default)
        {
            return await _db.CompOffMasters
                .AsNoTracking()
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.CompOffId == id && c.IsActive, ct);
        }

    }
}
