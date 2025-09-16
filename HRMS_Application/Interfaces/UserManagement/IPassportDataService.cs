using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;

namespace HRMS_Application.Interfaces.UserManagement
{
    public interface IPassportDataService
    {
        Task<IEnumerable<PassportDataDto>> GetPassportDataListAsync(
            int? userId,
            int? passportId,
            bool? isActive,
            CancellationToken ct);

        Task<bool> CreatePassportDataAsync(PassportDatumInDto dto, CancellationToken ct);

        Task<bool> UpdatePassportDataAsync(PassportDatumInDto dto, CancellationToken ct);

        Task<bool> DeletePassportDataAsync(int passportId, int deletedBy, string reasonText, CancellationToken ct);


    }
}
