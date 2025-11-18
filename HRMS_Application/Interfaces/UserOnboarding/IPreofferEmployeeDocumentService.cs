using HRMS_Domain.Models.DTOs.UserOnboarding;

namespace HRMS_Application.Interfaces.UserOnboarding
{
    public interface IPreofferEmployeeDocumentService
    {
        Task<bool> CreatePreofferEmployeeDocumentAsync(PreofferEmployeeDocumentCreateDto dto, CancellationToken ct);
        Task<bool> DeactivatePreofferEmployeeDocumentAsync(long id, string reason, CancellationToken ct);
        Task<PreofferEmployeeDocumentDataDto> GetPreofferEmployeeDocumentByIdAsync(long id, CancellationToken ct);
        Task<IEnumerable<PreofferEmployeeDocumentDataDto>> GetPreofferEmployeeDocumentsByUserIdAsync(int userId, CancellationToken ct);
        Task<IEnumerable<PreofferEmployeeDocGetDto>> GetPreofferEmployeeDocumentsWithMasterAsync(int userId, CancellationToken ct);
        Task<bool> UpdatePreofferEmployeeDocumentAsync(PreofferEmployeeDocumentUpdateDto dto, CancellationToken ct);
    }
}