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
    public class NotificationConfigurationRepository : INotificationConfigurationRepository
    {
        private readonly HRMSDbContext _db;

        public NotificationConfigurationRepository(HRMSDbContext db)
        {
            _db = db;
        }

        public async Task<long> SaveAsync(NotificationConfiguration entity, CancellationToken cancellationToken = default)
        {
            if (entity.NotificationConfigId == 0)
                await _db.NotificationConfigurations.AddAsync(entity, cancellationToken);
            else
                _db.NotificationConfigurations.Update(entity);

            await _db.SaveChangesAsync(cancellationToken);
            return entity.NotificationConfigId;
        }


        public async Task<IEnumerable<NotificationConfiguration>> GetAsync(long? id = null, CancellationToken cancellationToken = default)
        {
            var query = _db.NotificationConfigurations
                .Where(x => x.IsActive == true) 
                .AsQueryable();

            if (id.HasValue && id.Value > 0)
                query = query.Where(x => x.NotificationConfigId == id.Value);

            return await query
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync(cancellationToken);
        }

        public async Task<IEnumerable<NotificationConfiguration>> GetByCompanyBranchOrIdAsync(
            Guid companyId,
            int? branchId,
            long? notificationConfigId,
            CancellationToken cancellationToken = default)
        {
            var query = _db.NotificationConfigurations
                .Where(x => x.CompanyId == companyId && x.IsActive == true)
                .AsQueryable();

            if (notificationConfigId.HasValue && notificationConfigId.Value > 0)
            {                
                query = query.Where(x => x.NotificationConfigId == notificationConfigId.Value);
            }
            else if (branchId.HasValue)
            {                
                query = query.Where(x => x.BranchId == branchId.Value || x.BranchId == null);
            }

            return await query
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync(cancellationToken);
        }


        public async Task<IEnumerable<NotificationConfiguration>> GetByCompanyModuleAsync(
            Guid companyId,
            int? branchId,
            string moduleName,
            string? subModuleName,
            CancellationToken cancellationToken = default)
        {
            var query = _db.NotificationConfigurations
                .Where(x => x.CompanyId == companyId && x.ModuleName == moduleName && x.IsActive == true)
                .AsQueryable();

            if (!string.IsNullOrWhiteSpace(subModuleName))
                query = query.Where(x => x.SubModuleName == subModuleName);

            if (branchId.HasValue)
                query = query.Where(x => x.BranchId == branchId.Value || x.BranchId == null);

            return await query
                .OrderByDescending(x => x.CreatedAt)
                .ToListAsync(cancellationToken);
        }


        public async Task<bool> SoftDeleteAsync(
            Guid companyId,
            int? branchId,
            long notificationConfigId,
            int userId,
            CancellationToken cancellationToken = default)
        {
            var entity = await _db.NotificationConfigurations
                .FirstOrDefaultAsync(x =>
                    x.CompanyId == companyId &&
                    x.NotificationConfigId == notificationConfigId &&
                    x.IsActive == true &&
                    (!branchId.HasValue || x.BranchId == branchId.Value || x.BranchId == null),
                    cancellationToken);

            if (entity == null)
                return false;

            entity.IsActive = false;
            entity.EditedBy = userId;
            entity.EditedAt = DateTime.UtcNow;

            _db.NotificationConfigurations.Update(entity);
            await _db.SaveChangesAsync(cancellationToken);
            return true;
        }

    }
}
