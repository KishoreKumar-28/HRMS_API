using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Infrastructure.Interfaces.UserManagement;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Services.UserManagement
{
    public class EmployeeQualificationService : IEmployeeQualificationService
    {
        private readonly IEmployeeQualificationData _employeeQualificationRepo;

        public EmployeeQualificationService(IEmployeeQualificationData employeeQualificationRepo)
        {
            _employeeQualificationRepo = employeeQualificationRepo;
        }

        public async Task<IEnumerable<EmployeeQualificationDto>> GetEmployeeQualificationsAsync(
            int? userId = null,
            bool? isActive = null,
            CancellationToken ct = default)
        {
            return await _employeeQualificationRepo.GetEmployeeQualificationsAsync(userId, isActive, ct);
        }

        public async Task<bool> CreateEmployeeQualificationAsync(EmployeeQualificationInDto dto, int userIdFromToken, CancellationToken ct = default)
        {
            return await _employeeQualificationRepo.CreateEmployeeQualificationAsync(dto, userIdFromToken, ct);
        }

        public async Task<bool> UpdateEmployeeQualificationAsync(EmployeeQualificationUpdateDto dto, int userIdFromToken, CancellationToken ct = default)
        {
            return await _employeeQualificationRepo.UpdateEmployeeQualificationAsync(dto, userIdFromToken, ct);
        }

        public async Task<bool> DeleteEmployeeQualificationAsync(int qualificationId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            return await _employeeQualificationRepo.DeleteEmployeeQualificationAsync(qualificationId, deletedBy, reasonText, ct);
        }
    }
}
