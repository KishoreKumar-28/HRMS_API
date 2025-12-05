using HRMS_Domain.Models.DTOs.UserOnboarding;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HRMS_Application.Interfaces.UserOnboarding
{
    public interface IPostofferEmployeeDocumentService
    {
        Task<bool> CreatePostofferEmployeeDocumentAsync(PostofferEmployeeDocumentCreateDto dto, CancellationToken ct);
        Task<bool> CreatePostofferEmployeeDocumentBulkAsync(IEnumerable<PostofferEmployeeDocumentCreateDto> dtos, CancellationToken ct);
        Task<bool> DeactivatePostofferEmployeeDocumentAsync(long id, string reason, CancellationToken ct);
        Task<PostofferEmployeeDocumentDataDto> GetPostofferEmployeeDocumentByIdAsync(long id, CancellationToken ct);
        Task<IEnumerable<PostofferEmployeeDocumentDataDto>> GetPostofferEmployeeDocumentsByUserIdAsync(int userId, CancellationToken ct);
        Task<IEnumerable<PostofferEmployeeDocGetDto>> GetPostofferEmployeeDocumentsWithMasterAsync(int userId, string? type, CancellationToken ct);
        Task<bool> UpadatePostofferEmployeeDocumentBulkAsync(IEnumerable<PostofferEmployeeDocumentUpdateDto> dtos, CancellationToken ct);
        Task<bool> UpdatePostofferEmployeeDocumentAsync(PostofferEmployeeDocumentUpdateDto dto, CancellationToken ct);
    }
}
