using HRMS_Domain.Models.DTOs.UserManagement;

namespace HRMS_Application.Interfaces.UserManagement
{
    public interface IPassportDataService
    {
        Task<IEnumerable<PassportDataDto>> GetPassportDataListAsync(
            int? userId = null,
            int? passportId = null,
            bool? isActive = null,
            CancellationToken ct = default);

        Task<bool> CreatePassportDataAsync(PassportDatumInDto dto, CancellationToken ct = default);

        Task<bool> UpdatePassportDataAsync(PassportDatumInDto dto, CancellationToken ct = default);

        Task<bool> DeletePassportDataAsync(int passportId, int deletedBy, string reasonText, CancellationToken ct = default);
    }
}
