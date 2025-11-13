using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.TalentAcquisition
{
    public interface IPanelMembersService
    {
        Task<IEnumerable<object>> GetPanelMembersAsync(
    bool includeInactive,
    bool isPrimary,
    bool isSecondary,
    CancellationToken ct = default);
        Task AddPanelMemberAsync(
        List<short> primaryMembers,
        List<short> secondaryMembers,
        int userId,
        Guid companyId,
        CancellationToken ct = default);
       Task<bool> UpdatePanelMemberAsync(int id, List<short> primaryMembers, List<short> secondaryMembers, int userId, CancellationToken ct = default);
        Task<bool> DeletePanelMemberAsync(int id, int userId, CancellationToken ct = default);
        Task<PagedResult<object>> GetPanelUsersByRoleAsync(
            bool isPrimary,
            bool isSecondary,
            Guid companyId,
            string? searchText = null,
            int? pageNo = null,
            int? pageSize = null,
            int? userId = null,
            CancellationToken ct = default);


    }
}
