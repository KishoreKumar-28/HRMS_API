using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Infrastructure.Interfaces.UserManagement
{
    public interface IMedicalData
    {
        Task<IEnumerable<MedicalDatum>> GetListAsync(int? userId = null, int? medicalId = null, bool? isActive = null, CancellationToken ct = default);
        Task<MedicalDatum?> GetByIdAsync(int medicalId, CancellationToken ct = default);
        Task AddAsync(MedicalDatum entity, CancellationToken ct = default);
        Task UpdateAsync(MedicalDatum entity, CancellationToken ct = default);
        IQueryable<MedicalDatum> GetMedicalDataQueryable(
    string? searchText,
    int? userId,
    int? medicalId,
    bool? isActive);
        Task<IEnumerable<MedicalDatum>> GetByUserIdAsync(int userId, CancellationToken ct = default);
        Task<bool> MedicalDuplicateExistsAsync(int userId, CancellationToken ct = default);
    }

}
