using HRMS_Application.Interfaces.UserManagement;
using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Infrastructure.Interfaces.UserManagement;

namespace HRMS_Application.Services.UserManagement
{
    public class LanguageDataServices : ILanguageDataService
    {
        private readonly ILanguageData _languageData;

        public LanguageDataServices(ILanguageData languageData)
        {
            _languageData = languageData;
        }

        public async Task<IEnumerable<LanguageDataDto>> GetLanguageDataListAsync(
            int? userId = null, int? languageDataId = null, bool? isActive = null, CancellationToken ct = default)
        {
            return await _languageData.GetLanguageDataListAsync(userId, languageDataId, isActive, ct);
        }

        public async Task<bool> CreateLanguageDataAsync(LanguageDatumInDto dto, CancellationToken ct = default)
        {
            return await _languageData.CreateLanguageDataAsync(dto, ct);
        }

        public async Task<bool> UpdateLanguageDataAsync(LanguageDatumInDto dto, CancellationToken ct = default)
        {
            return await _languageData.UpdateLanguageDataAsync(dto, ct);
        }

        public async Task<bool> DeleteLanguageDataAsync(int languageDataId, int deletedBy, string reasonText, CancellationToken ct = default)
        {
            return await _languageData.DeleteLanguageDataAsync(languageDataId, deletedBy, reasonText, ct);
        }
    }
}
