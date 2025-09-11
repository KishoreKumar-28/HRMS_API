using HRMS_Domain.Models.DTOs.UserManagement;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.UserManagement
{
    public interface IEmployeeQualificationData
    {
        Task<IEnumerable<EmployeeQualificationDto>> GetEmployeeQualificationsAsync(
            int? userId = null,
            bool? isActive = null,
            CancellationToken ct = default);

        Task<bool> CreateEmployeeQualificationAsync(EmployeeQualificationInDto dto, int userId, CancellationToken ct = default);

        Task<bool> UpdateEmployeeQualificationAsync(EmployeeQualificationUpdateDto dto, int userId, CancellationToken ct = default);

        Task<bool> DeleteEmployeeQualificationAsync(int qualificationId, int deletedBy, string reasonText, CancellationToken ct = default);
    }
}
