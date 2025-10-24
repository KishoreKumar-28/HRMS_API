using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.Attendance;
using HRMS_Infrastructure.Interfaces.Audit;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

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

        public async Task<CompOffMaster> CreateAsync(CompOffMaster entity, string reason, int createdBy, CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);
            _db.CompOffMasters.Add(entity);
            await _db.SaveChangesAsync(ct);
            await _audit.AddAsync("CompOffMaster", entity.CompOffId.ToString(), null, entity, reason, createdBy, ct);
            await tx.CommitAsync(ct);
            return entity;
        }

        public async Task<List<CompOffMaster>> GetByUserAsync(int userId, CancellationToken ct = default)
        {
            return await _db.CompOffMasters
                .AsNoTracking()
                .Where(c => c.UserId == userId && c.IsActive)
                .OrderByDescending(c => c.WorkDate)
                .ToListAsync(ct);
        }

        public async Task<List<CompOffMaster>> GetPendingForReviewerAsync(int reviewerId, CancellationToken ct = default)
        {
            var teamUsers = await _db.Users
                .Where(u => u.ReportingTo == reviewerId)
                .Select(u => u.UserId)
                .ToListAsync(ct);

            return await _db.CompOffMasters
                .AsNoTracking()
                .Where(c => teamUsers.Contains(c.UserId) && c.StatusId == 1 && c.IsActive)
                .OrderBy(c => c.WorkDate)
                .ToListAsync(ct);
        }

        public Task<CompOffMaster?> GetByIdAsync(long id, CancellationToken ct = default)
        {
            return _db.CompOffMasters.FirstOrDefaultAsync(c => c.CompOffId == id, ct);
        }

        public async Task ApproveAsync(long id, string reason, int approvedBy, CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);
            var e = await _db.CompOffMasters.FirstOrDefaultAsync(x => x.CompOffId == id, ct)
                ?? throw new InvalidOperationException("Comp-Off not found.");

            var old = new { e.StatusId, e.ApprovedAt };

            e.StatusId = 2; // Approved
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
            using var tx = await _db.Database.BeginTransactionAsync(ct);
            var e = await _db.CompOffMasters.FirstOrDefaultAsync(x => x.CompOffId == id, ct)
                ?? throw new InvalidOperationException("Comp-Off not found.");

            var old = new { e.StatusId };

            e.StatusId = 3; // Rejected
            e.ApprovedBy = rejectedBy;
            e.ApprovedAt = DateTime.UtcNow;
            e.EditedBy = rejectedBy;
            e.EditedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);
            await _audit.AddAsync("CompOffMaster", id.ToString(), old, e, reason, rejectedBy, ct);
            await tx.CommitAsync(ct);
        }

        public async Task<CompOffMaster?> GetByUserAndDateAsync(int userId, DateOnly workDate, CancellationToken ct = default)
        {
            return await _db.CompOffMasters.FirstOrDefaultAsync(c => c.UserId == userId && c.WorkDate == workDate && c.IsActive, ct);
        }
    }
}
