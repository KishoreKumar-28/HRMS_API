using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.UserManagement
{
    public interface IEmployeeFamilyData
    {
        Task<EmployeeFamily> AddAsync(EmployeeFamily entity, CancellationToken ct = default);
        Task UpdateAsync(EmployeeFamily entity, CancellationToken ct = default);
        Task DeleteAsync(EmployeeFamily entity, CancellationToken ct = default);
        Task<EmployeeFamily?> GetByIdAsync(int familyId, CancellationToken ct = default);
    }
}
