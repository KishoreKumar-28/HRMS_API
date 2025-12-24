using HRMS_Domain.Models.DTOs.HierarchyChart;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.HierarchyChart
{
    public interface IUserHierarchy
    {
     
      
        Task<List<UserCardDto>> GetAllUsersAsync(Guid? companyId=null, int? branchId = null, int? departmentId = null, CancellationToken ct = default);
        Task<User?> GetByIdAsync(int userId, CancellationToken ct = default);
        Task<List<User>> GetDirectReportsAllAsync(Guid companyId, int branchId, CancellationToken ct = default);
        Task<List<User>> GetDirectReportsAllByUserAsync(Guid companyId, int branchId, int userId, CancellationToken ct = default);
        Task<List<User>> GetDirectReportsAsync(int managerId, CancellationToken ct = default);
    }
}
