using HRMS_Domain.Models.DTOs.IdentificationDetail;
using HRMS_Domain.Utilities.Pagination;

namespace HRMS_Application.Interfaces.UserManagement.IdentificationDetail
{
    public interface IdentificationDetailsService
    {
        Task AddIdentificationDetail(IdentificationDetailDto dto, int userId, CancellationToken cancellationToken = default);
        Task<bool> UpdateIdentificationDetailAsync(UpdateIdentificationDetailDto dto, int userId, CancellationToken ct = default);
        Task<bool> DeleteIdentificationDetailAsync(int identificationId, int deletedBy, string reasonText, CancellationToken ct = default);
        Task<IEnumerable<IdentificationDetailGetDto>> GetIdentificationDetailsAsync(
       int callerUserId,
       int? identificationId,
       int? targetUserId,
       string? searchText,
       int? pageNo = 1,
       int? pageSize = 10,
       CancellationToken cancellationToken = default);
    }
}
