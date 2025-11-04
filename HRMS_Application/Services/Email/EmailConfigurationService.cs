using HRMS_Application.Interfaces.Email;
using HRMS_Domain.Models.DTOs.Email;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Logging;
using HRMS_Infrastructure.Interfaces.Email;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Services.Email
{
    public sealed class EmailConfigurationService : IEmailConfigurationService
    {
        private readonly IEmailConfigurationRepository _repo;

        public EmailConfigurationService(IEmailConfigurationRepository repo)
        {
            _repo = repo;
        }

        public async Task<EmailConfigurationDto> SaveAsync(EmailConfigurationDto dto, int userId, CancellationToken ct)
        {
            AppLogger.Info($"[Service] Saving EmailConfiguration for Module: {dto.ModuleName}");

            var entity = new EmailConfiguration
            {
                CompanyId = dto.CompanyId,
                BranchId = dto.BranchId,
                ModuleName = dto.ModuleName,
                SubModuleName = dto.SubModuleName,
                Subject = dto.Subject,
                FromAddress = dto.FromAddress,
                ToAddress = dto.ToAddress,
                CcAddress = dto.CcAddress,
                BccAddress = dto.BccAddress,
                Body = dto.Body,
                IsActive = dto.IsActive,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            var saved = await _repo.SaveAsync(entity, ct);
            AppLogger.Info($"[Service] Saved EmailConfigurationId={saved.EmailConfigId}");

            return Map(saved);
        }

        public async Task<IEnumerable<EmailConfigurationDto>> GetAsync(long? id, Guid companyId, short? branchId, CancellationToken ct)
        {
            var list = await _repo.GetAsync(id, companyId, branchId, ct);
            AppLogger.Info($"[Service] Retrieved {list.Count()} email configurations");
            return list.Select(Map);
        }

        public async Task<EmailConfigurationDto> UpdateAsync(long id, EmailConfigurationDto dto, int userId, CancellationToken ct)
        {
            AppLogger.Info($"[Service] Updating EmailConfigurationId={id}");

            var updated = await _repo.UpdateAsync(id, dto, userId, ct);
            AppLogger.Info($"[Service] Updated EmailConfigurationId={id}");

            return Map(updated);
        }

        public async Task<bool> SoftDeleteAsync(long id, int userId, CancellationToken ct)
        {
            AppLogger.Info($"[Service] Soft deleting EmailConfigurationId={id}");
            var result = await _repo.SoftDeleteAsync(id, userId, ct);
            AppLogger.Info($"[Service] Soft delete result: {result}");
            return result;
        }

        private static EmailConfigurationDto Map(EmailConfiguration e) => new()
        {
            EmailConfigId = e.EmailConfigId,
            CompanyId = e.CompanyId,
            BranchId = e.BranchId,
            ModuleName = e.ModuleName,
            SubModuleName = e.SubModuleName,
            Subject = e.Subject,
            FromAddress = e.FromAddress,
            ToAddress = e.ToAddress,
            CcAddress = e.CcAddress,
            BccAddress = e.BccAddress,
            Body = e.Body,
            IsActive = e.IsActive
        };
    }
}
