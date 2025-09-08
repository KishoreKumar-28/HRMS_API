using HRMS_Domain.Models.DTOs.EmployeeReference;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.EmployeeReferenceRepository
{
    public interface IEmployeeReferenceRepository
    {
        Task AddEmployeeReference(EmployeeReferenceDto dto, int userId, CancellationToken cancellationToken = default);
        Task UpdateEmployeeReference(EmployeeReferenceDto dto, int userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<HRMS_Domain.Models.Entity.EmployeeReference>> GetEmployeeReferences(int userId, int? referenceId = null, CancellationToken cancellationToken = default);
        Task DeleteEmployeeReference(int referenceId, int userId, CancellationToken cancellationToken = default);
        Task UpdateEmployeeReferenceStatus(int referenceId, int statusId, int userId, CancellationToken cancellationToken = default);
        Task<IEnumerable<HRMS_Domain.Models.Entity.EmployeeReference>> GetEmployeeReferenceByStatus(int? referenceId, int statusId, int userId, CancellationToken cancellationToken = default);
    }
}
