using HRMS_Domain.Models.Entity;

namespace HRMS_Infrastructure.Interfaces.UserOnboarding
{
    public interface IPreofferEmployeeDocument
    {
        Task<long> AddAsync(PreofferEmployeeDocument entity, CancellationToken ct = default);
        Task<bool> ExistsAsync(long preofferCompanyDocId, int userId, CancellationToken ct = default);
        Task<PreofferEmployeeDocument?> GetByIdAsync(long preofferEmpDocId, CancellationToken ct = default);
        Task<IEnumerable<PreofferEmployeeDocument>> GetByUserIdAsync(int userId, CancellationToken ct = default);
        Task<IEnumerable<PreofferEmployeeDocument>> GetByUserWithDocumentsAsync(int userId, int docMasterId, CancellationToken ct = default);
        Task<IEnumerable<PreofferEmployeeDocument>> GetPreofferEmployeeDocumentsListAsync(int? userId = null, long? preofferEmpDocId = null, long? preofferCompanyDocId = null, bool? isActive = null, CancellationToken ct = default);
        IQueryable<PreofferEmployeeDocument> GetPreofferEmployeeDocumentsQueryable(string? searchText, int? userId, long? preofferCompanyDocId, bool? isActive);
        Task<Status?> GetStatusByAction(string action, CancellationToken cancellationToken);
        Task<int> SaveChangesAsync(CancellationToken ct = default);
        Task UpdateAsync(PreofferEmployeeDocument entity, CancellationToken ct = default);
    }
}