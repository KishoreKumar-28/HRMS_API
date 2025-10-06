using HRMS_Domain.Models.DTOs.UserManagement;
using HRMS_Domain.Utilities.Pagination;
namespace HRMS_Application.Interfaces.UserManagement
{
    public interface ILanguageDataService
    {
        Task<PagedResult<LanguageDataDto>> GetLanguageDataListAsync(
      int loggedInUserId,
      int? userId = null,
      int? languageDataId = null,
      bool? isActive = null,
      string? searchText = null,
      int pageNo = 1,
      int pageSize = 10,
      CancellationToken ct = default);

        Task<bool> CreateLanguageDataAsync(LanguageDatumInDto dto, int loggedInUserId, CancellationToken ct = default);

        Task<bool> UpdateLanguageDataAsync(LanguageDatumInDto dto, int loggedInUserId, CancellationToken ct = default);

        Task<bool> DeleteLanguageDataAsync(int languageDataId, int loggedInUserId, string reasonText, CancellationToken ct = default);
        Task<PagedResult<LanguageDataDto>> GetLanguageDataListPagedAsync(string? searchText, int? userId, int? languageDataId, bool? isActive, int? pageNo = null, int? pageSize = null, CancellationToken ct = default);
        Task<bool> UpdateLanguageDataStatus(
    int languageDataId,
    int statusId,
    int userId,
    CancellationToken ct = default);
        Task<List<PendingApprovalDto>> GetPendingLanguageDataAsync(CancellationToken ct = default);
    }
}
