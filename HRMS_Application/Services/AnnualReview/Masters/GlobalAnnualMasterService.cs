using HRMS_Application.Interfaces.AnnualReview.Masters;
using HRMS_Domain.Models.DTOs.AnnualReview.Masters;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.AnnualReview;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Services.AnnualReview.Masters
{
    public class GlobalAnnualMasterService : IGlobalAnnualMasterService
    {
        private readonly IGlobalAnnualMasterRepository _repo;

        public GlobalAnnualMasterService(IGlobalAnnualMasterRepository repo)
        {
            _repo = repo;
        }

        public async Task<List<GlobalAnnualMasterDto>> GetTabsAsync(Guid companyId, int? id, CancellationToken ct)
        {
            var tabs = await _repo.GetTabsAsync(companyId, id, ct);
            return tabs.Select(t => new GlobalAnnualMasterDto
            {
                GlobalAnnualId = t.GlobalAnnualId,
                CompanyId = t.CompanyId,
                TabKey = t.TabKey,
                TabName = t.TabName,
                DisplayOrder = t.DisplayOrder,
                IsActive = t.IsActive ?? true
            }).ToList();
        }

        public async Task<int> CreateTabAsync(GlobalAnnualMasterCreateDto dto, int userId, CancellationToken ct)
        {
            var tab = new GlobalAnnualMaster
            {
                CompanyId = dto.CompanyId,
                TabKey = dto.TabKey,
                TabName = dto.TabName,
                DisplayOrder = dto.DisplayOrder,
                CreatedBy = userId,
                IsActive = true,
                CreatedAt = DateTime.UtcNow
            };

            await _repo.AddTabAsync(tab, ct);
            return tab.GlobalAnnualId;
        }

        public async Task UpdateTabAsync(GlobalAnnualMasterUpdateDto dto, int userId, CancellationToken ct)
        {
            var tabs = await _repo.GetTabsAsync(dto.CompanyId, dto.GlobalAnnualId, ct);
            var tab = tabs.FirstOrDefault() ?? throw new KeyNotFoundException("Tab not found");

            if (!string.IsNullOrEmpty(dto.TabKey)) tab.TabKey = dto.TabKey;
            if (!string.IsNullOrEmpty(dto.TabName)) tab.TabName = dto.TabName;
            if (dto.DisplayOrder.HasValue) tab.DisplayOrder = dto.DisplayOrder.Value;
            if (dto.IsActive.HasValue) tab.IsActive = dto.IsActive.Value;
            tab.EditedBy = userId;
            tab.EditedAt = DateTime.UtcNow;

            await _repo.UpdateTabAsync(tab, dto.CompanyId, ct);
        }

        public async Task DeleteTabAsync(int id, Guid companyId, int userId, CancellationToken ct)
        {
            await _repo.DeleteTabAsync(id, companyId, userId, ct);
        }
    }
}
