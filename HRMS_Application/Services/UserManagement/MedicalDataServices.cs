using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Infrastructure.Interfaces.UserManagement;

namespace HRMS_Application.Services.UserManagement
{
    public class MedicalDataServices : IMedicalDataService
    {
        private readonly IMedicalData _medicalData;

        public MedicalDataServices(IMedicalData medicalData)
        {
            _medicalData = medicalData;
        }

        public async Task<IEnumerable<MedicalDataDto>> GetMedicalDataListAsync(
            int? userId = null,
            int? medicalId = null,
            bool? isActive = null,
            CancellationToken ct = default)
        {
            return await _medicalData.GetMedicalDataListAsync(userId, medicalId, isActive, ct);
        }

        public async Task<bool> CreateMedicalDataAsync(MedicalDatumInDto dto, CancellationToken ct = default)
        {
            return await _medicalData.CreateMedicalDataAsync(dto, ct);
        }

        public async Task<bool> UpdateMedicalDataAsync(MedicalDatumInDto dto, CancellationToken ct = default)
        {
            return await _medicalData.UpdateMedicalDataAsync(dto, ct);
        }

        public async Task<bool> DeleteMedicalDataAsync(int medicalId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            return await _medicalData.DeleteMedicalDataAsync(medicalId, deletedBy, reasonText, ct);
        }
    }
}
