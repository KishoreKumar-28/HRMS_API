using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.TalentAcquisition
{
    public interface IPanelMemberRepo
    {
        Task<IEnumerable<PanelMember>> GetPanelMembersAsync(
                bool includeInactive,
                Guid companyId,
                CancellationToken ct = default);
        Task<PanelMember?> GetActivePanelMemberAsync(CancellationToken ct = default);
        Task<PanelMember?> GetByIdAsync(int id, CancellationToken ct = default);
        Task<PanelMember> AddAsync(PanelMember panelMember, CancellationToken ct = default);
        Task UpdateAsync(PanelMember panelMember, CancellationToken ct = default);
        Task<(IEnumerable<object> Users, int TotalCount)> GetPanelUsersByRoleAsync(
            bool isPrimary,
            bool isSecondary,
            Guid companyId,
             short? branchId = null,
            string? searchText = null,
            int? pageNo = null,
            int? pageSize = null,
            int? userId = null,
            CancellationToken ct = default);

    }
}
