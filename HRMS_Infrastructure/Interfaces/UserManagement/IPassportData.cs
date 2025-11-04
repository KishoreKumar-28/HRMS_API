using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;

public interface IPassportData
{
    //Task<IEnumerable<PassportDataDto>> GetPassportDataListAsync(
    //    int? userId = null,
    //    int? passportId = null,
    //    bool? isActive = null,
    //    CancellationToken ct = default);

    //Task<bool> CreatePassportDataAsync(PassportDatumInDto dto, CancellationToken ct = default);

    //Task<bool> UpdatePassportDataAsync(PassportDatumInDto dto, CancellationToken ct = default);

    //Task<bool> DeletePassportDataAsync(int passportId, int deletedBy, string reasonText, CancellationToken ct = default);

    Task<IEnumerable<PassportDatum>> GetPassportDataListAsync(
           int? userId = null,
           int? passportId = null,
           bool? isActive = null,
           CancellationToken ct = default);

    Task<PassportDatum?> GetByIdAsync(int passportId, CancellationToken ct = default);

    Task<bool> ExistsAsync(string passportNumber, int userId, CancellationToken ct = default);

    Task<int> AddAsync(PassportDatum entity, CancellationToken ct = default);

    Task UpdateAsync(PassportDatum entity, CancellationToken ct = default);
    IQueryable<PassportDatum> GetPassportDataQueryable(
    string? searchText,
    int? userId,
    int? passportId,
    bool? isActive);

    Task<IEnumerable<PassportDatum>> GetByUserIdAsync(int userId, CancellationToken ct = default);
    Task<int> SaveChangesAsync(CancellationToken ct = default);
    Task<bool> ExcludeExistAsync(string passportNumber, int? excludeUserId = null, CancellationToken ct = default);
}
