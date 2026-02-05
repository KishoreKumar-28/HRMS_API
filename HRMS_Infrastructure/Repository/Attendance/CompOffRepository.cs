using HRMS_Domain.Constants;
using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Audit;
using Microsoft.EntityFrameworkCore;
using NLog.Filters;
using Microsoft.EntityFrameworkCore.Storage;
using SendGrid.Helpers.Errors.Model;

namespace HRMS_Infrastructure.Repository.Attendance
{
    public sealed class CompOffRepository : ICompOffRepository
    {
        private readonly HRMSDbContext _db;
        private readonly IAuditRepository _audit;
        private readonly CurrentUserAccessor _me;
        private IDbContextTransaction? _currentTransaction;

        public CompOffRepository(HRMSDbContext db, IAuditRepository audit, CurrentUserAccessor me)
        {
            _db = db;
            _audit = audit;
            _me = me;
        }

        /// <inheritdoc/>
        public async Task<CompOffMaster> CreateAsync(
            CompOffMaster entity,
            string reason,
            int createdBy,
            CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);

            _db.CompOffMasters.Add(entity);
            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync("CompOffMaster", entity.CompOffId.ToString(), null, new
            {
                entity.CompOffId,
                entity.UserId,
                entity.WorkDate,
                entity.WorkedHours,
                entity.RequiredHours,
                entity.StatusId,
                entity.CreatedBy,
                entity.CreatedAt,
                entity.IsActive
            }, reason, createdBy, ct);

            await tx.CommitAsync(ct);
            return entity;
        }

        /// <inheritdoc/>
        public async Task<PagedResult<CompOffDetailsDto>> GetMyCompOffsPagedAsync(
            int userId,
            CompOffFilterDto filter,
            long? id,
            CancellationToken ct = default)
        {
            var query = _db.CompOffMasters
                .AsNoTracking()
                .Include(c => c.User)
                .ThenInclude(u => u.Shift)
                .Include(c => c.Status)
                .Where(c => c.UserId == userId && c.IsActive);

            // Optional: filter by Id
            if (id.HasValue)
                query = query.Where(c => c.CompOffId == id.Value);

            // Status filter
            if (!string.IsNullOrWhiteSpace(filter.Status))
            {
                var statusId = await _db.AttendanceStatusMasters
                    .Where(s => EF.Functions.ILike(s.StatusCode, filter.Status))
                    .Select(s => s.StatusId)
                    .FirstOrDefaultAsync(ct);

                if (statusId > 0)
                    query = query.Where(c => c.StatusId == statusId);
            }

            // Search filter
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                query = query.Where(c =>
                    EF.Functions.ILike(c.User.EmployeeCode, $"%{filter.Search}%") ||
                    EF.Functions.ILike(c.User.UserName, $"%{filter.Search}%"));
            }

            if (filter.FromDate.HasValue && filter.ToDate.HasValue)
            {
                query = query.Where(c =>
                c.WorkDate >= DateOnly.FromDateTime(filter.FromDate.Value) &&
                c.WorkDate <= DateOnly.FromDateTime(filter.ToDate.Value));
            }

            else if (filter.FromDate.HasValue)
            {
                query = query.Where(c =>
                c.WorkDate >= DateOnly.FromDateTime(filter.FromDate.Value));
            }
            else if (filter.ToDate.HasValue)
            {
                query = query.Where(c =>
                c.WorkDate <= DateOnly.FromDateTime(filter.ToDate.Value));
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
                   c.IsActive,
                   c.IsRead))
               .ToListAsync(ct);

            return new PagedResult<CompOffDetailsDto>(filter.Page, filter.PageSize, totalCount, data);
        }

        /// <inheritdoc/>
        public async Task<PagedResult<CompOffDetailsDto>> GetPendingForReviewerPagedAsync(
            int reviewerId,
            CompOffFilterDto filter,
            long? id,
            CancellationToken ct = default)
        {
            var teamIds = await _db.Users
                .Where(u => u.ReportingTo == reviewerId)
                .Select(u => u.UserId)
                .ToListAsync(ct);

            var query = _db.CompOffMasters
                .AsNoTracking()
                .Include(c => c.User)
                .ThenInclude(u => u.Shift)
                .Include(c => c.Status)
                .Where(c => teamIds.Contains(c.UserId) && c.IsActive);

            // Optional ID filter
            if (id.HasValue)
                query = query.Where(c => c.CompOffId == id.Value);

            // Status filter
            if (!string.IsNullOrWhiteSpace(filter.Status))
            {
                var statusId = await _db.AttendanceStatusMasters
                    .Where(s => EF.Functions.ILike(s.StatusCode, filter.Status))
                    .Select(s => s.StatusId)
                    .FirstOrDefaultAsync(ct);

                if (statusId > 0)
                    query = query.Where(c => c.StatusId == statusId);
            }

            // Search filter
            if (!string.IsNullOrWhiteSpace(filter.Search))
            {
                query = query.Where(c =>
                    EF.Functions.ILike(c.User.EmployeeCode, $"%{filter.Search}%") ||
                    EF.Functions.ILike(c.User.UserName, $"%{filter.Search}%"));
            }

            if (filter.FromDate.HasValue && filter.ToDate.HasValue)
            {
                var f = DateOnly.FromDateTime(filter.FromDate.Value);
                var t = DateOnly.FromDateTime(filter.ToDate.Value);

                query = query.Where(c =>
                    c.WorkDate >= f &&
                    c.WorkDate <= t);
            }
            else if (filter.FromDate.HasValue)
            {
                var f = DateOnly.FromDateTime(filter.FromDate.Value);

                query = query.Where(c =>
                    c.WorkDate >= f);
            }
            else if (filter.ToDate.HasValue)
            {
                var t = DateOnly.FromDateTime(filter.ToDate.Value);

                query = query.Where(c =>
                    c.WorkDate <= t);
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
                   c.IsActive,
                   c.IsRead))
               .ToListAsync(ct);

            return new PagedResult<CompOffDetailsDto>(filter.Page, filter.PageSize, totalCount, data);
        }

        /// <inheritdoc/>
        public async Task<CompOffDetailsDto> ApproveAsync(long id, string reason, int approvedBy, CancellationToken ct = default)
        {
            // Start a new transaction if none exists for this repository
            using var tx = _currentTransaction ?? await _db.Database.BeginTransactionAsync(ct);

            var pendingId = await GetStatusIdByCodeAsync(AttendanceConstants.Pending, ct);
            var approvedId = await GetStatusIdByCodeAsync(AttendanceConstants.Approved, ct);

            var e = await _db.CompOffMasters
                .FirstOrDefaultAsync(x => x.CompOffId == id, ct)
                    ?? throw new InvalidOperationException("Comp-Off not found.");

            if (e.StatusId != pendingId)
                throw new InvalidOperationException("Only pending Comp-Off records can be approved.");

            e.StatusId = approvedId;
            e.Remarks = reason;
            e.ApprovedBy = approvedBy;
            e.ApprovedAt = DateTime.UtcNow;
            e.EditedBy = approvedBy;
            e.EditedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync(
                "CompOffMaster",
                id.ToString(),
                null,
                new
                {
                    e.StatusId,
                    e.ApprovedBy,
                    e.ApprovedAt,
                    e.EditedBy,
                    e.EditedAt
                },
                reason,
                approvedBy,
                ct
            );

            // Commit only if we started the transaction locally
            if (_currentTransaction == null)
                await tx.CommitAsync(ct);

            // Return the Comp-Off details
            return await GetById((int)e.CompOffId, ct);
        }

        /// <inheritdoc/>
        public async Task RejectAsync(long id, string reason, int rejectedBy, CancellationToken ct = default)
        {
            using var tx = _currentTransaction ?? await _db.Database.BeginTransactionAsync(ct);

            var pendingId = await GetStatusIdByCodeAsync(AttendanceConstants.Pending, ct);
            var rejectedId = await GetStatusIdByCodeAsync(AttendanceConstants.Rejected, ct);

            var e = await _db.CompOffMasters
                .FirstOrDefaultAsync(x => x.CompOffId == id, ct)
                    ?? throw new InvalidOperationException("Comp-Off not found.");

            if (e.StatusId != pendingId)
                throw new InvalidOperationException("Only pending Comp-Off records can be rejected.");

            e.StatusId = rejectedId;
            e.Remarks = reason;
            e.ApprovedBy = rejectedBy;
            e.ApprovedAt = DateTime.UtcNow;
            e.EditedBy = rejectedBy;
            e.EditedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync(
                "CompOffMaster",
                id.ToString(),
                null,
                new
                {
                    e.StatusId,
                    e.ApprovedBy,
                    e.ApprovedAt,
                    e.EditedBy,
                    e.EditedAt
                },
                reason,
                rejectedBy,
                ct
            );

            if (_currentTransaction == null)
                await tx.CommitAsync(ct);
        }

        /// <inheritdoc/>
        public async Task BulkApproveAsync(IEnumerable<long> ids, string remarks, int reviewerId, CancellationToken ct)
        {
            foreach (var id in ids)
            {
                try
                {
                    await ApproveAsync(id, remarks, reviewerId, ct);
                }
                catch (Exception ex)
                {
                    AppLogger.Warn($"[CompOff][BulkApprove] Skipped Id={id} | Reason={ex.Message}");
                }
            }
        }

        public async Task BulkRejectAsync(IEnumerable<long> ids, string remarks, int reviewerId, CancellationToken ct)
        {
            foreach (var id in ids)
            {
                try
                {
                    await RejectAsync(id, remarks, reviewerId, ct);
                }
                catch (Exception ex)
                {
                    AppLogger.Warn($"[CompOff][BulkReject] Skipped Id={id} | Reason={ex.Message}");
                }
            }
        }


        /// <inheritdoc/>
        public async Task<CompOffMaster?> GetByUserAndDateAsync(int userId, DateOnly workDate, CancellationToken ct)
        {
            return await _db.CompOffMasters
                .FirstOrDefaultAsync(c => c.UserId == userId && c.WorkDate == workDate && c.IsActive, ct);
        }

        /// <inheritdoc/>
        public async Task<Shift?> GetShiftForDateAsync(int userId, DateOnly date, CancellationToken ct)
        {
            return await _db.AssignShifts
                .Include(a => a.Shift)
                .Where(a => a.UserId == userId && a.ShiftDate == date && a.IsActive)
                .Select(a => a.Shift)
                .FirstOrDefaultAsync(ct);
        }

        /// <inheritdoc/>
        public async Task<int> GetStatusIdByCodeAsync(string statusCode, CancellationToken ct = default)
        {
            return await _db.AttendanceStatusMasters
                .Where(s => s.StatusCode == statusCode)
                .Select(s => s.StatusId)
                .FirstOrDefaultAsync(ct);
        }

        /// <inheritdoc/>
        public async Task<CompOffMaster?> GetByIdWithUserAsync(long id, CancellationToken ct = default)
        {
            return await _db.CompOffMasters
                .Include(c => c.User)
                .FirstOrDefaultAsync(c => c.CompOffId == id && c.IsActive, ct);
        }

        /// <inheritdoc/>
        public async Task BeginTransactionAsync(CancellationToken ct = default)
        {
            if (_currentTransaction != null)
                return;

            _currentTransaction = await _db.Database.BeginTransactionAsync(ct);
        }

        /// <inheritdoc/>
        public async Task CommitTransactionAsync(CancellationToken ct = default)
        {
            if (_currentTransaction == null)
                return;

            await _currentTransaction.CommitAsync(ct);
            await _currentTransaction.DisposeAsync();
            _currentTransaction = null;
        }

        /// <inheritdoc/>
        public async Task RollbackTransactionAsync(CancellationToken ct = default)
        {
            if (_currentTransaction == null)
                return;

            await _currentTransaction.RollbackAsync(ct);
            await _currentTransaction.DisposeAsync();
            _currentTransaction = null;
        }

        /// <inheritdoc/>
        public async Task<CompOffDetailsDto> ApproveInTransactionAsync(long id, string reason, int approvedBy, CancellationToken ct = default)
        {
            var pendingId = await GetStatusIdByCodeAsync(AttendanceConstants.Pending, ct);
            var approvedId = await GetStatusIdByCodeAsync(AttendanceConstants.Approved, ct);

            var e = await _db.CompOffMasters
                .FirstOrDefaultAsync(x => x.CompOffId == id, ct)
                    ?? throw new InvalidOperationException("Comp-Off not found.");

            if (e.StatusId != pendingId)
                throw new InvalidOperationException("Only pending Comp-Off records can be approved.");

            e.StatusId = approvedId;
            e.Remarks = reason;
            e.ApprovedBy = approvedBy;
            e.ApprovedAt = DateTime.UtcNow;
            e.EditedBy = approvedBy;
            e.EditedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);

            await _audit.AddAsync(
                "CompOffMaster",
                id.ToString(),
                null,
                new
                {
                    e.StatusId,
                    e.ApprovedBy,
                    e.ApprovedAt,
                    e.EditedBy,
                    e.EditedAt
                },
                reason,
                approvedBy,
                ct
            );

            return await GetById((int)e.CompOffId, ct);
        }
        /// <inheritdoc/>
        public async Task<CompOffDetailsDto> GetById(int id, CancellationToken ct)
        {
            var query = _db.CompOffMasters
               .AsNoTracking()
               .Include(c => c.User)
               .ThenInclude(u => u.Shift)
               .Include(c => c.Status)
               .Where(c => c.CompOffId == id && c.IsActive);

            var data = await query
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
                   c.IsActive,
                   c.IsRead)).FirstOrDefaultAsync(ct);

            return data ?? throw new KeyNotFoundException("No CompOff record found for this Id");
        }
        public async Task MarkAsReadAsync(IEnumerable<long> compOffIds, int reviewerId, CancellationToken ct)
        {
            if (compOffIds == null || !compOffIds.Any())
                return;

            var items = await _db.CompOffMasters
                .Where(c => compOffIds.Contains(c.CompOffId) && c.IsActive)
                .ToListAsync(ct);

            foreach (var item in items)
            {
                item.IsRead = true;
                item.EditedBy = reviewerId;
                item.EditedAt = DateTime.UtcNow;
            }

            _db.CompOffMasters.UpdateRange(items);
            await _db.SaveChangesAsync(ct);
        }

    }
}
