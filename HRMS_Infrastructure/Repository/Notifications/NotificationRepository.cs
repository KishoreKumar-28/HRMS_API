using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Notifications;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Repository.Notifications
{
    public sealed class NotificationRepository : INotificationRepository
    {
        private readonly HRMSDbContext _db;
        public NotificationRepository(HRMSDbContext db) => _db = db;

        public async Task<Notification> AddAsync(Notification entity, CancellationToken ct)
        {
            _db.Notifications.Add(entity);
            await _db.SaveChangesAsync(ct);
            return entity;
        }

        public Task<List<Notification>> GetUserNotificationsAsync(int userId, Guid companyId, short branchId, bool? isRead, CancellationToken ct)
        {
            var qry = _db.Notifications
                .AsNoTracking()
                .Where(n => n.UserId == userId && n.CompanyId == companyId && n.BranchId == branchId)
                .OrderByDescending(n => n.CreatedAt);

            if (isRead.HasValue)
                qry = (IOrderedQueryable<Notification>)qry.Where(n => n.IsRead == isRead.Value);

            return qry.ToListAsync(ct);
        }

        public async Task MarkAsReadAsync(int notificationId, int userId, CancellationToken ct)
        {
            var n = await _db.Notifications.FirstOrDefaultAsync(x => x.NotificationId == notificationId && x.UserId == userId, ct);
            if (n is null) return;
            n.IsRead = true;
            await _db.SaveChangesAsync(ct);
        }
    }
}
