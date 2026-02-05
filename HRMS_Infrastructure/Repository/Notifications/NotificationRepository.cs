using HRMS_Domain.Context;
using HRMS_Domain.Models.DTOs.Attendance;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.JWT;
using HRMS_Domain.Utilities.Logging;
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
                createdBy,  
                ct);

            await tx.CommitAsync(ct);
            return entity;
        }
        #endregion

        #region Get Notifications (Paged)
        public async Task<PagedResult<Notification>> GetUserNotificationsPagedAsync(
            int userId,
            Guid companyId,
            short branchId,
            bool? isRead,
            int page,
            int pageSize,
            CancellationToken ct = default)
        {
            var query = _db.Notifications
                .AsNoTracking()
                .Where(n => n.UserId == userId && n.CompanyId == companyId && n.BranchId == branchId && n.IsActive == true)
                .OrderByDescending(n => n.CreatedAt);

            if (isRead.HasValue)
                query = query.Where(n => n.IsRead == isRead.Value).OrderByDescending(n => n.CreatedAt);

            var totalCount = await query.CountAsync(ct);

            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToListAsync(ct);

            return new PagedResult<Notification>(page, pageSize, totalCount, items);
        }
        #endregion

        #region Mark As Read
        public async Task MarkAsReadAsync(
            IReadOnlyCollection<int> ids,
            int userId,
            string reason,
            int editedBy,
            CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);

            var entities = await _db.Notifications
                .Where(n =>
                    ids.Contains(n.NotificationId) &&
                    n.UserId == userId &&
                    n.IsActive)
                .ToListAsync(ct);

            if (!entities.Any())
                throw new InvalidOperationException("No matching notifications found.");

            foreach (var entity in entities)
            {
                var old = new { entity.IsRead };
                entity.IsRead = true;

                await _auditRepo.AddAsync(
                    "Notification",
                    entity.NotificationId.ToString(),
                    old,
                    entity,
                    reason,
                    editedBy,
                    ct);
            }

            await _db.SaveChangesAsync(ct);
            await tx.CommitAsync(ct);
        }
        #endregion

        #region Mark All As Read
        public async Task MarkAllAsReadAsync(int userId, string reason, int editedBy, CancellationToken ct = default)
        {
            using var tx = await _db.Database.BeginTransactionAsync(ct);

            var unreadNotifications = await _db.Notifications
                .Where(n => n.UserId == userId && !n.IsRead && n.IsActive == true)
                .ToListAsync(ct);

            if (unreadNotifications.Count == 0)
            {
                AppLogger.Info($"No unread notifications found for user {userId}");
                return;
            }

            foreach (var entity in unreadNotifications)
            {
                entity.IsRead = true;
                //entity.EditedAt = DateTime.UtcNow;
            }

            await _db.SaveChangesAsync(ct);

            await _auditRepo.AddAsync(
                "Notification",
                $"User_{userId}_BulkRead",
                null,
                new { Count = unreadNotifications.Count },
                reason,
                editedBy,
                ct);

            await tx.CommitAsync(ct);
        }
        #endregion

        #region Soft Delete Notification
        public async Task SoftDeleteAsync(int notificationId, int userId, Guid companyId, short branchId, CancellationToken ct = default)
        {
            var entity = await _db.Notifications
                .FirstOrDefaultAsync(n =>
                    n.NotificationId == notificationId &&
                    n.UserId == userId &&
                    n.CompanyId == companyId &&
                    n.BranchId == branchId && 
                    n.IsActive == true,
                    ct);

            if (entity == null)
                throw new InvalidOperationException("Notification not found");

            entity.IsActive = false;

            await _db.SaveChangesAsync(ct);
        }

        #endregion

        #region Query
        /// <summary>
        /// Returns a queryable for notifications to enable custom filtering
        /// </summary>
        public IQueryable<Notification> Query()
        {
            return _db.Notifications.AsQueryable();
        }
        #endregion

        #region Update Many
        /// <summary>
        /// Updates multiple notification entities in a single operation
        /// </summary>
        public async Task UpdateManyAsync(IEnumerable<Notification> notifications, CancellationToken ct = default)
        {
            var notificationList = notifications.ToList();
            if (!notificationList.Any())
                return;

            _db.Notifications.UpdateRange(notificationList);
            await _db.SaveChangesAsync(ct);

            AppLogger.Info($"Updated {notificationList.Count} notification(s)");
        }
        #endregion

    }
}
