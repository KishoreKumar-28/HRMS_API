using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Infrastructure.Interfaces.UserManagement;

namespace HRMS_Application.Services.UserManagement
{
    public class PassportDataServices : IPassportDataService
    {
        private readonly IPassportData _passportData;

        public PassportDataServices(IPassportData passportData)
        {
            _passportData = passportData;
        }

        public async Task<IEnumerable<PassportDataDto>> GetPassportDataListAsync(
            int? userId = null, int? passportId = null, bool? isActive = null, CancellationToken ct = default)
        {
            return await _passportData.GetPassportDataListAsync(userId, passportId, isActive, ct);
        }

        public async Task<bool> CreatePassportDataAsync(PassportDatumInDto dto, CancellationToken ct = default)
        {
            return await _passportData.CreatePassportDataAsync(dto, ct);
        }

        public async Task<bool> UpdatePassportDataAsync(PassportDatumInDto dto, CancellationToken ct = default)
        {
            return await _passportData.UpdatePassportDataAsync(dto, ct);
        }

        public async Task<bool> DeletePassportDataAsync(int passportId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            return await _passportData.DeletePassportDataAsync(passportId, deletedBy, reasonText, ct);
        }
    }
}
