using HRMS_Domain.Models.DTOs.UserManagement;

public interface IPassportData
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
