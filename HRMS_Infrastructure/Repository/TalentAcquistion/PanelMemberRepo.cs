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
        public async Task<IEnumerable<object>> GetUsersByRoleIdsAsync(List<short?> roleIds, CancellationToken ct = default)
        {
            if (roleIds == null || roleIds.Count == 0)
                return Enumerable.Empty<object>();

            var users = await _context.Users
                .Where(u => roleIds.Contains(u.RoleId) && u.IsActive==true)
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
