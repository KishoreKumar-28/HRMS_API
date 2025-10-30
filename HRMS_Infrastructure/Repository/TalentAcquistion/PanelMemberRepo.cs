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
        public async Task<IEnumerable<object>> GetPanelUsersByRoleAsync(bool isPrimary, bool isSecondary, CancellationToken ct = default)
        {
            // get latest active record
            var latestPanel = await _context.PanelMembers
                .Where(p => p.IsActive)
                .OrderByDescending(p => p.CreatedAt)
                .FirstOrDefaultAsync(ct);

            if (latestPanel == null)
                return Enumerable.Empty<object>();

            var roleIds = new List<short>();
            if (isPrimary)
                roleIds = latestPanel.PrimaryMembers ?? new List<short>();
            else if (isSecondary)
                roleIds = latestPanel.SecondaryMembers ?? new List<short>();

            if (!roleIds.Any())
                return Enumerable.Empty<object>();

            // fetch users based on roleIds
            var users = await _context.Users
                .Where(u => roleIds.Contains((short)u.RoleId))
                .Select(u => new
                {
                    u.UserId,
                    u.UserName,
                    u.RoleId
                })
                .ToListAsync(ct);

            return users;
        }
    }
}

