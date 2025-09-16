using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.UserManagement
{
    public interface IEmployeeQualificationData
    {
        Task<IEnumerable<EmployeeQualification>> GetAsync(int? userId = null, bool? isActive = null, CancellationToken ct = default);
        Task<EmployeeQualification?> GetByIdAsync(int qualificationId, CancellationToken ct = default);
        Task AddAsync(EmployeeQualification entity, CancellationToken ct = default);
        Task UpdateAsync(EmployeeQualification entity, CancellationToken ct = default);
        Task DeleteAsync(EmployeeQualification entity, CancellationToken ct = default); // <-- Delete method
    }
}
