using HRMS_Domain.Models.DTOs.UserOnboarding;
using HRMS_Domain.Utilities.Pagination;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.UserOnboarding
{
    public interface IDocumentTypeMasterServices
    {
        Task<bool> CreateDocumentTypeMasterAsync(DocumentTypeMasterCreateDto dto, CancellationToken ct);
        Task<bool> DeleteDocumentTypeMasterAsync(int id, int deletedBy, string reasonText, CancellationToken ct);
        Task<List<DocumentTypeMasterGetDto>> GetDocumentTypeMasterListAllAsync(int? id = null,string? type=null, CancellationToken ct = default);
        Task<IEnumerable<DocumentTypeMasterLoadDto>> GetDocumentTypeMasterListAsync(string? searchText, string? type, bool? isActive, string? sortOrder = "asc", CancellationToken ct = default);
        Task<PagedResult<DocumentTypeMasterLoadDto>> GetDocumentTypeMasterListPagedAsync(string? searchText, string? type, bool? isActive, int? pageNo = null, int? pageSize = null, string? sortOrder = "asc", CancellationToken ct = default);
        Task<bool> UpdateDocumentTypeMasterAsync(DocumentTypeMasterUpdateDto dto, CancellationToken ct);
    }
}
