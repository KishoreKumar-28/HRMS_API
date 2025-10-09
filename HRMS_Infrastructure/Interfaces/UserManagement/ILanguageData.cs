using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Models.Entity;
using HRMS_Domain.Utilities.Pagination;
public interface ILanguageData
{
    Task<(IEnumerable<LanguageDatum> LanguageData, int TotalCount)> GetLanguageDataListAsync(
      int? userId = null,
      int? languageDataId = null,
      bool? isActive = null,
      int pageNo = 1,
      int pageSize = 10,
      CancellationToken ct = default);

    Task<LanguageDatum?> GetByIdAsync(int languageDataId, CancellationToken ct = default);

    Task SaveAsync(LanguageDatum entity, CancellationToken ct = default);

    Task UpdateAsync(LanguageDatum entity, CancellationToken ct = default);

    Task DeleteAsync(LanguageDatum entity, CancellationToken ct = default);
    IQueryable<LanguageDatum> GetLanguageDataQueryable(
   string? searchText,
   int? userId,
   int? languageDataId,
   bool? isActive);
    Task<bool> ExistsAsync(int UserId, int LanguageId, CancellationToken ct);
    
}
