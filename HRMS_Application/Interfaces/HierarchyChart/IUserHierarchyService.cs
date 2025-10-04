using HRMS_Domain.Models.DTOs.HierarchyChart;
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
        Task<List<UserCardDto>> GetAllUsersAsync(int? departmentId = null, CancellationToken ct = default);
        Task<UserHierarchyDto?> GetHierarchyAsync(int userId, CancellationToken ct = default);
    }
}
