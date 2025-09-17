using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;

public interface ILanguageData
{
    Task<IEnumerable<LanguageDataDto>> GetLanguageDataListAsync(
             int? userId = null,
             int? languageDataId = null,
             bool? isActive = null,
             CancellationToken ct = default);

    Task<LanguageDatum?> GetByIdAsync(int languageDataId, CancellationToken ct = default);

    Task SaveAsync(LanguageDatum entity, CancellationToken ct = default);

    Task UpdateAsync(LanguageDatum entity, CancellationToken ct = default);

    Task DeleteAsync(LanguageDatum entity, CancellationToken ct = default);
}
