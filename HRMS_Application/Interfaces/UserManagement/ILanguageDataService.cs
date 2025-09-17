using HRMS_Domain.Models.DTOs.UserManagement;

namespace HRMS_Application.Interfaces.UserManagement
{
    public interface ILanguageDataService
    {
        Task<IEnumerable<LanguageDataDto>> GetLanguageDataListAsync(
             int? userId = null,
             int? languageDataId = null,
             bool? isActive = null,
             CancellationToken ct = default);

        Task<bool> CreateLanguageDataAsync(LanguageDatumInDto dto, int loggedInUserId, CancellationToken ct = default);

        Task<bool> UpdateLanguageDataAsync(LanguageDatumInDto dto, int loggedInUserId, CancellationToken ct = default);

        Task<bool> DeleteLanguageDataAsync(int languageDataId, int loggedInUserId, string reasonText, CancellationToken ct = default);
    }
}
