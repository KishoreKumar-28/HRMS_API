using HRMS_Domain.Models.DTOs.UserManagement;

namespace HRMS_Application.Interfaces.UserManagement
{
    public interface IMedicalDataService
    {
        Task<IEnumerable<MedicalDataDto>> GetMedicalDataListAsync(
            int? userId = null,
            int? medicalId = null,
            bool? isActive = null,
            CancellationToken ct = default);

        Task<bool> CreateMedicalDataAsync(MedicalDatumInDto dto, int userId, CancellationToken ct = default);

        Task<bool> UpdateMedicalDataAsync(MedicalDatumInDto dto, int userId, CancellationToken ct = default);

        Task<bool> DeleteMedicalDataAsync(int medicalId, int deletedBy, CancellationToken ct = default);
    }
}
