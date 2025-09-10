using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Infrastructure.Interfaces.UserManagement;
using System.Collections.Generic;
using System.Threading;
using System.Threading.Tasks;

namespace HRMS_Application.Services.UserManagement
{
    public class EmployeeFamilyService: IEmployeeFamilyService
    {
        private readonly IEmployeeFamilyData _employeeFamilyRepo;

        public EmployeeFamilyService(IEmployeeFamilyData employeeFamilyRepo)
        {
            _employeeFamilyRepo = employeeFamilyRepo;
        }

        public async Task<IEnumerable<EmployeeFamilyDto>> GetEmployeeFamiliesAsync(
            int? userId = null,
            bool? isActive = null,
            CancellationToken ct = default)
        {
            return await _employeeFamilyRepo.GetEmployeeFamiliesAsync(userId, isActive, ct);
        }

        public async Task<bool> CreateEmployeeFamilyAsync(EmployeeFamilyInDto dto, int userIdFromToken, CancellationToken ct = default)
        {
            return await _employeeFamilyRepo.CreateEmployeeFamilyAsync(dto, userIdFromToken, ct);
        }

        public async Task<bool> UpdateEmployeeFamilyAsync(EmployeeFamilyUpdateDto dto, int userIdFromToken, CancellationToken ct = default)
        {
            return await _employeeFamilyRepo.UpdateEmployeeFamilyAsync(dto, userIdFromToken, ct);
        }

        public async Task<bool> DeleteEmployeeFamilyAsync(int familyId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            return await _employeeFamilyRepo.DeleteEmployeeFamilyAsync(familyId, deletedBy, reasonText, ct);
        }
    }
}
