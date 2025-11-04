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

namespace HRMS_Infrastructure.Repository.TalentAcquistion
{
    public class PanelMemberRepo : IPanelMemberRepo
    {
        private readonly HRMSDbContext _context;

        public PanelMemberRepo(HRMSDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<PanelMember>> GetPanelMembersAsync(bool includeInactive = false, CancellationToken ct = default)
        {
            var query = _context.PanelMembers.AsQueryable();
            if (!includeInactive)
                query = query.Where(p => p.IsActive);

            return await query.ToListAsync(ct);
        }
        public async Task<PanelMember?> GetActivePanelMemberAsync(CancellationToken ct = default)
        {
            return await _context.PanelMembers.FirstOrDefaultAsync(p => p.IsActive, ct);
        }

        public async Task<PanelMember?> GetByIdAsync(int id, CancellationToken ct = default)
        {
            return await _context.PanelMembers.FindAsync(new object[] { id }, ct);
        }

        public async Task<PanelMember> AddAsync(PanelMember panelMember, CancellationToken ct = default)
        {
            await _context.PanelMembers.AddAsync(panelMember, ct);
            await _context.SaveChangesAsync(ct);
            return panelMember;
        }

        public async Task UpdateAsync(PanelMember panelMember, CancellationToken ct = default)
        {
            _context.PanelMembers.Update(panelMember);
            await _context.SaveChangesAsync(ct);
        }
        public async Task<(IEnumerable<object> Users, int TotalCount)> GetPanelUsersByRoleAsync(
      bool isPrimary,
      bool isSecondary,
      Guid companyId,
      string? searchText = null,
      int? pageNo = null,
      int? pageSize = null,
      CancellationToken ct = default)
        {
            Console.WriteLine($"[DEBUG] Start GetPanelUsersByRoleAsync - CompanyId={companyId}, IsPrimary={isPrimary}, IsSecondary={isSecondary}, Search={searchText}");

            // 🟡 TEMP: Fetch all panels (active/inactive) for debugging
            var allPanels = await _context.PanelMembers
                .Where(p => p.CompanyId == companyId)
                .OrderByDescending(p => p.CreatedAt)
                .ToListAsync(ct);

            Console.WriteLine($"[DEBUG] Total Panels Found for Company: {allPanels.Count}");

            foreach (var p in allPanels)
            {
                Console.WriteLine($"[DEBUG] Panel Id={p.Id}, IsActive={p.IsActive}, CreatedAt={p.CreatedAt}, " +
                                  $"PrimaryMembers={(p.PrimaryMembers != null ? string.Join(',', p.PrimaryMembers) : "null")}, " +
                                  $"SecondaryMembers={(p.SecondaryMembers != null ? string.Join(',', p.SecondaryMembers) : "null")}");
            }

           
            var latestPanel = allPanels.FirstOrDefault(p => p.IsActive);

            if (latestPanel == null)
            {
                Console.WriteLine("[DEBUG] ❌ No active PanelMember found for given company. Check IsActive flag or CompanyId mismatch.");
                return (Enumerable.Empty<object>(), 0);
            }
            var roleIds = new List<short>();
            if (isPrimary)
            {
                roleIds = latestPanel.PrimaryMembers ?? new List<short>();
                Console.WriteLine($"[DEBUG] Primary RoleIds: {(roleIds.Any() ? string.Join(',', roleIds) : "None")}");
            }
            else if (isSecondary)
            {
                roleIds = latestPanel.SecondaryMembers ?? new List<short>();
                Console.WriteLine($"[DEBUG] Secondary RoleIds: {(roleIds.Any() ? string.Join(',', roleIds) : "None")}");
            }

            if (!roleIds.Any())
            {
                Console.WriteLine("[DEBUG] ❌ No role IDs found in PanelMember (Primary/Secondary list is empty).");
                return (Enumerable.Empty<object>(), 0);
            }

            
            var query = _context.Users
                .Where(u => u.CompanyId == companyId &&
                            u.RoleId.HasValue &&
                            roleIds.Contains(u.RoleId.Value))
                .AsQueryable();

            Console.WriteLine($"[DEBUG] Users matching roleIds before filter: {await query.CountAsync(ct)}");

            if (!string.IsNullOrWhiteSpace(searchText))
            {
                var lowerSearch = searchText.Trim().ToLower();
                query = query.Where(u => u.UserName.ToLower().Contains(lowerSearch));
                Console.WriteLine($"[DEBUG] Search applied: '{searchText}'");
            }

            var totalCount = await query.CountAsync(ct);
            Console.WriteLine($"[DEBUG] Total Users after filters: {totalCount}");

          
            if (pageNo.HasValue && pageSize.HasValue && pageNo > 0 && pageSize > 0)
            {
                int skip = (pageNo.Value - 1) * pageSize.Value;
                query = query.OrderBy(u => u.UserName).Skip(skip).Take(pageSize.Value);
                Console.WriteLine($"[DEBUG] Pagination -> Skip={skip}, Take={pageSize}");
            }

            var users = await query
                .Select(u => new
                {
                    u.UserId,
                    u.UserName,
                    u.RoleId
                })
                .ToListAsync(ct);

            Console.WriteLine($"[DEBUG] ✅ Users fetched: {users.Count}");
            Console.WriteLine("[DEBUG] End GetPanelUsersByRoleAsync");

            return (users, totalCount);
        }

    }
}

