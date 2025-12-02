using HRMS_Domain.Models.DTOs.HierarchyChart;
using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.HierarchyChart
{
    public interface IUserHierarchyService
    {
        Task<UserHierarchyDto?> GetUserHierarchyAsync(int userId, CancellationToken ct = default);
        Task<ManagerTeamResponseDto?> GetManagerAndTeamsAsync(int userId, CancellationToken ct = default);
        Task<List<UserCardDto>> GetAllUsersAsync(Guid? companyId=null, int? branchId = null, int? departmentId = null, CancellationToken ct = default);
        Task<PagedResult<UserHierarchyDto>> GetHierarchyAsync(
     int userId,
     string? searchText = null,
     int? pageNo = null,
     int? pageSize = null,
     CancellationToken ct = default);
        Task<PagedResult<UserHierarchyDto>> GetHierarchyAllAsync(int userId, Guid companyId, int branchId, string? searchText = null, int? pageNo = null, int? pageSize = null, CancellationToken ct = default); 
    }
}
