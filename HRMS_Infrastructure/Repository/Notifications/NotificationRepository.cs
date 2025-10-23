using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Infrastructure.Interfaces.Audit;
using HRMS_Infrastructure.Interfaces.Notifications;
using Microsoft.EntityFrameworkCore;

namespace HRMS_Infrastructure.Repository.Notifications
{
    /// <summary>
    /// Repository for notification persistence and audit logging.
    /// </summary>
    public sealed class NotificationRepository : INotificationRepository
    {
        private readonly HRMSDbContext _db;
        private readonly IAuditRepository _auditRepo;
        private readonly CurrentUserAccessor _me;

        public NotificationRepository(HRMSDbContext db, IAuditRepository auditRepo, CurrentUserAccessor me)
        {
            _db = db;
            _auditRepo = auditRepo;
            _me = me;
        }

        #region Create Notification
        public async Task<Notification> CreateAsync(Notification entity, string reason, int createdBy, CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);
            _db.Notifications.Add(entity);
            await _db.SaveChangesAsync(ct);

            await _auditRepo.AddAsync(
                "Notification",
                entity.NotificationId.ToString(),
                null,
                entity,
                reason,
                _me.UserIdInt(),  
                ct);

            await tx.CommitAsync(ct);
            return entity;
        }
        #endregion

        #region Get Notifications
        public async Task<List<Notification>> GetUserNotificationsAsync(
            int userId,
            Guid companyId,
            short branchId,
            bool? isRead,
            CancellationToken ct = default)
        {
            var query = _db.Notifications
                .AsNoTracking()
                .Where(n => n.UserId == userId && n.CompanyId == companyId && n.BranchId == branchId)
                .OrderByDescending(n => n.CreatedAt);

            if (isRead.HasValue)
                query = query.Where(n => n.IsRead == isRead.Value).OrderByDescending(n => n.CreatedAt);

            return await query.ToListAsync(ct);
        }
        #endregion

        #region Mark As Read
        public async Task MarkAsReadAsync(int id, int userId, string reason, int editedBy, CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);

            var entity = await _db.Notifications
                .FirstOrDefaultAsync(n => n.NotificationId == id && n.UserId == userId, ct);

            if (entity is null)
                throw new InvalidOperationException("Notification not found.");

            var old = new { entity.IsRead };
            entity.IsRead = true;
            //entity.EditedAt = DateTime.UtcNow;

            await _db.SaveChangesAsync(ct);

            await _auditRepo.AddAsync(
                "Notification",
                entity.NotificationId.ToString(),
                old,
                entity,
                reason,
                _me.UserIdInt(),  
                ct);

            await tx.CommitAsync(ct);
        }
        #endregion
    }
}
