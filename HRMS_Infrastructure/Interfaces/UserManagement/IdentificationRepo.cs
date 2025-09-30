using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.UserManagement.IdentificationDetail
{
    public interface IdentificationRepo
    {
        Task AddIdentificationDetail(HRMS_Domain.Models.Entity.IdentificationDetail detail, int userId, CancellationToken cancellationToken = default);
        Task UpdateIdentificationDetail(HRMS_Domain.Models.Entity.IdentificationDetail detail, int userId, CancellationToken cancellationToken = default);
        
        Task DeleteIdentificationDetail(HRMS_Domain.Models.Entity.IdentificationDetail detail, int userId, CancellationToken cancellationToken = default);

        Task<HRMS_Domain.Models.Entity.IdentificationDetail?> GetIdentificationDetailById(int id, CancellationToken cancellationToken = default);
        Task<IEnumerable<HRMS_Domain.Models.Entity.IdentificationDetail>> GetIdentificationDetailsAsync(int callerUserId, int? identificationId, int? targetUserId, CancellationToken cancellationToken = default);
    }
}
