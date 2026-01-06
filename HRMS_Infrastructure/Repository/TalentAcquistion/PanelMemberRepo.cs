using Google;
using HRMS_Domain.Context;
using HRMS_Domain.Models.Entity;
using HRMS_Infrastructure.Interfaces.TalentAcquisition;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using HRMS_Domain.Utilities.Logging;   

namespace HRMS_Infrastructure.Repository.TalentAcquistion
{
    public class PanelMemberRepo : IPanelMemberRepo
    {
        private readonly HRMSDbContext _context;
       
        public PanelMemberRepo(HRMSDbContext context)
        {
            _context = context;
          
        }

        public async Task<IEnumerable<PanelMember>> GetPanelMembersAsync(
            bool includeInactive,
            Guid companyId,
            CancellationToken ct = default)
        {
            AppLogger.Info($"[Repo] GetPanelMembersAsync(includeInactive={includeInactive}, companyId={companyId})");

            var query = _context.PanelMembers
                .Where(p => p.CompanyId == companyId)
                .AsQueryable();

            if (!includeInactive)
                query = query.Where(p => p.IsActive);

            return await query.ToListAsync(ct);
        }


        public async Task<PanelMember?> GetActivePanelMemberAsync(CancellationToken ct = default)
        {
            AppLogger.Info("[Repo] GetActivePanelMemberAsync");

            return await _context.PanelMembers.FirstOrDefaultAsync(p => p.IsActive, ct);
        }

        public async Task<PanelMember?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            AppLogger.Info($"[Repo] GetByIdAsync(Id={id})");
            return await _context.PanelMembers.FindAsync(new object[] { id }, ct);
        }

        public async Task<PanelMember> AddAsync(PanelMember panelMember, CancellationToken ct = default)
        {
            AppLogger.Info("[Repo] Adding new PanelMember");

            await _context.PanelMembers.AddAsync(panelMember, ct);
            await _context.SaveChangesAsync(ct);

            AppLogger.Info($"[Repo] PanelMember created. Id={panelMember.Id}");
            return panelMember;
        }

        public async Task UpdateAsync(PanelMember panelMember, CancellationToken ct = default)
        {
            AppLogger.Info($"[Repo] Updating PanelMember Id={panelMember.Id}");

            _context.PanelMembers.Update(panelMember);
            await _context.SaveChangesAsync(ct);

            AppLogger.Info($"[Repo] PanelMember updated. Id={panelMember.Id}");
        }

        public async Task<(IEnumerable<object> Users, int TotalCount)> GetPanelUsersByRoleAsync(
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
            AppLogger.Info($"[Repo] Starting GetPanelUsersByRoleAsync | CompanyId={companyId}, Primary={isPrimary}, Secondary={isSecondary}, userId={userId}, searchText={searchText}");

            var allPanels = await _context.PanelMembers
                .Where(p => p.CompanyId == companyId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync(ct);

            AppLogger.Debug($"[Repo] Total panels found: {allPanels.Count}");

            var latestPanel = allPanels.FirstOrDefault(p => p.IsActive);
            if (latestPanel == null)
            {
                AppLogger.Warn("[Repo] NoActive PanelMember found for this company.");
                return (Enumerable.Empty<object>(), 0);
            }

            // Role Selection
            var roleIds = new List<short>();
            if (isPrimary)
                roleIds = latestPanel.PrimaryMembers ?? new List<short>();
            else if (isSecondary)
                roleIds = latestPanel.SecondaryMembers ?? new List<short>();

            AppLogger.Debug($"[Repo] RoleIds extracted: {(roleIds.Any() ? string.Join(',', roleIds) : "None")}");

            if (!roleIds.Any())
            {
                AppLogger.Warn("[Repo] No roleIds found for primary/secondary configuration.");
                return (Enumerable.Empty<object>(), 0);
            }

            var query = _context.Users
                .Where(u => u.CompanyId == companyId &&
                            u.RoleId.HasValue &&
                            roleIds.Contains(u.RoleId.Value))
                .AsQueryable();

            AppLogger.Debug($"[Repo] User count before filters: {await query.CountAsync(ct)}");
           
            if(branchId.HasValue)
            {
                query = query.Where(u => u.BranchId == branchId.Value);
                AppLogger.Debug($"[Repo] Filtering for BranchId={branchId.Value}");
            }

            if (userId.HasValue)
            {
                query = query.Where(u => u.UserId == userId.Value);
                AppLogger.Debug($"[Repo] Filtering for UserId={userId.Value}");
            }

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var lower = searchText.ToLower();
                query = query.Where(u => u.UserName.ToLower().Contains(lower));
                AppLogger.Debug($"[Repo] Applied search filter: {searchText}");
            }

            var totalCount = await query.CountAsync(ct);
            AppLogger.Debug($"[Repo] Total users after filters: {totalCount}");

            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {
                int skip = (pageNo.Value - 1) * pageSize.Value;
                query = query.OrderBy(u => u.UserName).Skip(skip).Take(pageSize.Value);

                AppLogger.Debug($"[Repo] Pagination: Skip={skip}, Take={pageSize.Value}");
            }

            var users = await query
                .Select(u => new
                {
                    u.UserId,
                    u.UserName,
                    u.RoleId
                })
                .ToListAsync(ct);

            AppLogger.Info($"[Repo] Completed GetPanelUsersByRoleAsync | UsersFetched={users.Count}");

            return (users, totalCount);
        }
    }
}
