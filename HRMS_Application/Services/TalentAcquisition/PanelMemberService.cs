using HRMS_Application.Interfaces.TalentAcquisition;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using HRMS_Infrastructure.Interfaces.TalentAcquisition;
using Microsoft.Win32.SafeHandles;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Services.TalentAcquisition
{
    public class PanelMemberService : IPanelMembersService
    {
        private readonly IPanelMemberRepo _repository;

        public PanelMemberService(IPanelMemberRepo repository)
        {
            _repository = repository;
        }

        public async Task<IEnumerable<object>> GetPanelMembersAsync(
            bool includeInactive,
            bool isPrimary,
            bool isSecondary,
            Guid companyId,
            CancellationToken ct = default)
        {
            var members = await _repository.GetPanelMembersAsync(includeInactive, companyId, ct);

            return members.Select(m => new
            {
                m.Id,
                PrimaryMembers = isPrimary || (!isPrimary && !isSecondary) ? m.PrimaryMembers : null,
                SecondaryMembers = isSecondary || (!isPrimary && !isSecondary) ? m.SecondaryMembers : null,
                m.IsActive,
                m.CreatedBy,
                m.CreatedAt,
                m.EditedBy,
                m.EditedAt
            });
        }

        public async Task AddPanelMemberAsync(
        List<short> primaryMembers,
        List<short> secondaryMembers,
        int userId,
        Guid companyId,
        CancellationToken ct = default)
        {
            // Deactivate old active record if it exists
            var existing = await _repository.GetActivePanelMemberAsync(ct);
            if (existing != null)
            {
                existing.IsActive = false;
                existing.EditedBy = userId;
                existing.EditedAt = DateTime.UtcNow;
                await _repository.UpdateAsync(existing, ct);
            }

            // Create new record
            var newPanel = new PanelMember
            {
                PrimaryMembers = primaryMembers?.ToList() ?? new List<short>(),
                SecondaryMembers = secondaryMembers?.ToList() ?? new List<short>(),
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow,
                CompanyId = companyId 
            };

            await _repository.AddAsync(newPanel, ct);
        }


        public async Task<bool> UpdatePanelMemberAsync(int id, List<short> primaryMembers, List<short> secondaryMembers, int userId, CancellationToken ct = default)
        {
            var existing = await _repository.GetByIdAsync(id, ct);
            if (existing == null)
                return false;

            // Deactivate old record
            existing.IsActive = false;
            existing.EditedBy = userId;
            existing.EditedAt = DateTime.UtcNow;
            await _repository.UpdateAsync(existing, ct);

            // Add new (updated) record
            var newPanel = new PanelMember
            {
                PrimaryMembers = primaryMembers?.ToList() ?? new List<short>(),
                SecondaryMembers = secondaryMembers?.ToList() ?? new List<short>(),
                IsActive = true,
                CreatedBy = userId,
                CreatedAt = DateTime.UtcNow
            };

            await _repository.AddAsync(newPanel, ct);
            return true;
        }

        public async Task<bool> DeletePanelMemberAsync(int id, int userId, CancellationToken ct = default)
        {
            var existing = await _repository.GetByIdAsync(id, ct);
            if (existing == null)
                return false;

            existing.IsActive = false;
            existing.EditedBy = userId;
            existing.EditedAt = DateTime.UtcNow;
            await _repository.UpdateAsync(existing, ct);
            return true;
        }
        // Service implementation (updated)
        public async Task<PagedResult<object>> GetPanelUsersByRoleAsync(
            bool isPrimary,
            bool isSecondary,
            Guid companyId,
            short? branchId = null,
            string? searchText = null,
            int? pageNo = null,
            int? pageSize = null,
            int? userId = null,
            CancellationToken ct = default)
        {
            // Fetch data from repository (note passing userId)
            var (users, totalCount) = await _repository.GetPanelUsersByRoleAsync(
                isPrimary,
                isSecondary,
                companyId,
                branchId,
                searchText,
                pageNo,
                pageSize,
                userId,
                ct
            );

            return new PagedResult<object>
            {
                Items = users,
                TotalCount = totalCount,
                PageNo = pageNo ?? 1,
                PageSize = pageSize ?? (totalCount == 0 ? 0 : totalCount)
            };
        }


    }
}
