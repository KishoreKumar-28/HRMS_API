using HRMS_Application.Interfaces.Notifications;
using HRMS_Domain.Models.DTOs.Notifications;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.Notifications;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Notifications
{
    public class NotificationConfigurationService : INotificationConfigurationService
    {
        private readonly INotificationConfigurationRepository _repo;

        public NotificationConfigurationService(INotificationConfigurationRepository repo)
        {
            _repo = repo;
        }

        public async Task<long> CreateAsync(NotificationConfigurationDTO dto, int userId, CancellationToken cancellationToken = default)
        {
            var entity = new NotificationConfiguration
            {
                CompanyId = dto.CompanyId,
                BranchId = dto.BranchId,
                ModuleName = dto.ModuleName,
                SubModuleName = dto.SubModuleName,
                Title = dto.Title,
                Description = dto.Description,
                Action = dto.Action,
                CreatedAt = DateTime.UtcNow,
                CreatedBy = userId,
                IsActive = true
            };

            var id = await _repo.SaveAsync(entity, cancellationToken);
            return id;
        }

        public async Task<long> UpdateAsync(NotificationConfigurationUpdateDTO dto, int userId, CancellationToken cancellationToken = default)
        {
            var existing = await _repo.GetAsync(dto.NotificationConfigId, cancellationToken);
            var entity = existing.FirstOrDefault();

            if (entity == null)
                throw new KeyNotFoundException($"NotificationConfiguration with ID {dto.NotificationConfigId} not found.");
            
            entity.Title = dto.Title;
            entity.Description = dto.Description;
            entity.Action = dto.Action;
            entity.BranchId = dto.BranchId;
            entity.EditedAt = DateTime.UtcNow;
            entity.EditedBy = userId;
            entity.IsActive = true;

            var id = await _repo.SaveAsync(entity, cancellationToken);
            return id;
        }

        public async Task<IEnumerable<NotificationConfigurationGetDTO>> GetByCompanyBranchOrIdAsync(
            Guid companyId,
            int? branchId,
            long? notificationConfigId,            
            CancellationToken cancellationToken = default)
        {
            var data = await _repo.GetByCompanyBranchOrIdAsync(companyId, branchId, notificationConfigId, cancellationToken);

            return data.Select(x => new NotificationConfigurationGetDTO
            {
                NotificationConfigId = x.NotificationConfigId,
                CompanyId = x.CompanyId,
                BranchId = x.BranchId,
                ModuleName = x.ModuleName,
                SubModuleName = x.SubModuleName,
                Title = x.Title,
                Description = x.Description,
                Action = x.Action,
                IsActive = x.IsActive,
                CreatedBy = x.CreatedBy,
                CreatedAt = x.CreatedAt,
                EditedBy = x.EditedBy,
                EditedAt = x.EditedAt
            });
        }

        public async Task<IEnumerable<NotificationConfigurationGetDTO>> GetByCompanyModuleAsync(
            Guid companyId,
            int? branchId,
            string moduleName,
            string? subModuleName,
            CancellationToken cancellationToken = default)
        {
            var data = await _repo.GetByCompanyModuleAsync(companyId, branchId, moduleName, subModuleName, cancellationToken);

            return data.Select(x => new NotificationConfigurationGetDTO
            {
                NotificationConfigId = x.NotificationConfigId,
                CompanyId = x.CompanyId,
                BranchId = x.BranchId,
                ModuleName = x.ModuleName,
                SubModuleName = x.SubModuleName,
                Title = x.Title,
                Description = x.Description,
                Action = x.Action,
                IsActive = x.IsActive,
                CreatedBy = x.CreatedBy,
                CreatedAt = x.CreatedAt,
                EditedBy = x.EditedBy,
                EditedAt = x.EditedAt
            });
        }


        public async Task<bool> SoftDeleteAsync(
            Guid companyId,
            int? branchId,
            long notificationConfigId,
            int userId,
            CancellationToken cancellationToken = default)
        {

            if (companyId == Guid.Empty)
                throw new ArgumentException("Company ID is required.", nameof(companyId));

            if (notificationConfigId <= 0)
                throw new ArgumentException("Valid NotificationConfigId is required.", nameof(notificationConfigId));

            if (userId <= 0)
                throw new ArgumentException("Valid user ID is required for audit purposes.", nameof(userId));
            
            var result = await _repo.SoftDeleteAsync(companyId, branchId, notificationConfigId, userId, cancellationToken);

            if (!result)
                throw new KeyNotFoundException($"Notification configuration (ID: {notificationConfigId}) not found or already inactive.");

            return true;

        }

    }
}
