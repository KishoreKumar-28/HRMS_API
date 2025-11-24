using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Utilities.Pagination;

namespace HRMS_Application.Interfaces.UserOnboarding
{
    public interface IDocumentTypeServices
    {
        Task<bool> CreateDocumentTypeAsync(DocumentTypeCreateDto dto, CancellationToken ct);
        Task<bool> DeleteDocumentTypeAsync(int id, int deletedBy, string reasonText, CancellationToken ct);
        Task<IEnumerable<DocumentTypeLoadDto>> GetDocumentTypeListAsync(string? searchText, string? type, int? documentTypeMasterId, bool? isActive, string? sortOrder = "asc", CancellationToken ct = default);
        Task<PagedResult<DocumentTypeLoadDto>> GetDocumentTypeListPagedAsync(string? searchText,string? type, int? documentTypeMasterId, bool? isActive, int? pageNo = null, int? pageSize = null, string? sortOrder = "asc", CancellationToken ct = default);
        Task<bool> UpdateDocumentTypeAsync(DocumentTypeUpdateDto dto, CancellationToken ct);
    }
}